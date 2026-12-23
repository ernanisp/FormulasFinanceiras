using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Indicadores de análise de balanços: liquidez, endividamento, rentabilidade e atividade,
/// além de capital de giro, ponto de equilíbrio, análise vertical/horizontal e alavancagem.
/// </summary>
/// <remarks>
/// Valores monetários são <see cref="decimal"/> na mesma moeda; razões e margens são devolvidas
/// em fração (0,25 = 25%) ou em "vezes". Só o divisor é validado: indicadores com ativo,
/// passivo, patrimônio ou lucro negativos são legítimos e produzem resultados negativos.
/// Indicadores que usam saldos de balanço (estoque, contas a receber) devem receber, por
/// convenção, o saldo médio do período; ver a descrição de cada método.
/// </remarks>
public static class IndicadoresFinanceiros
{
    private static decimal Razao(decimal numerador, decimal denominador, string parametroDenominador)
    {
        Validar.DiferenteDeZero(denominador, parametroDenominador);
        return numerador / denominador;
    }

    #region Liquidez

    /// <summary>Calcula o índice de liquidez corrente.</summary>
    /// <remarks>
    /// Liquidez corrente = ativo circulante / passivo circulante.
    /// Quanto maior, maior a folga para pagar as obrigações de curto prazo; abaixo de 1 o ativo
    /// circulante não cobre o passivo circulante.
    /// </remarks>
    /// <param name="ativoCirculante">Ativo circulante, em moeda.</param>
    /// <param name="passivoCirculante">Passivo circulante, em moeda.</param>
    /// <returns>Índice em vezes (2 = o ativo circulante cobre duas vezes o passivo circulante).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="passivoCirculante"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var liquidez = IndicadoresFinanceiros.IndiceLiquidezCorrente(300m, 150m); // 2
    /// </code>
    /// </example>
    public static decimal IndiceLiquidezCorrente(decimal ativoCirculante, decimal passivoCirculante) =>
        Razao(ativoCirculante, passivoCirculante, nameof(passivoCirculante));

    /// <summary>Calcula o índice de liquidez seca, que desconsidera os estoques.</summary>
    /// <remarks>
    /// Liquidez seca = (ativo circulante − estoques) / passivo circulante.
    /// Quanto maior, melhor; mede a capacidade de pagamento sem depender da venda dos estoques.
    /// </remarks>
    /// <param name="ativoCirculante">Ativo circulante, em moeda.</param>
    /// <param name="estoques">Estoques, em moeda.</param>
    /// <param name="passivoCirculante">Passivo circulante, em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="passivoCirculante"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var liquidez = IndicadoresFinanceiros.IndiceLiquidezSeca(300m, 100m, 100m); // 2
    /// </code>
    /// </example>
    public static decimal IndiceLiquidezSeca(decimal ativoCirculante, decimal estoques, decimal passivoCirculante) =>
        Razao(ativoCirculante - estoques, passivoCirculante, nameof(passivoCirculante));

    /// <summary>Calcula o índice de liquidez imediata, considerando só o dinheiro e as aplicações de curto prazo.</summary>
    /// <remarks>
    /// Liquidez imediata = (disponibilidades + aplicações de curto prazo) / passivo circulante.
    /// Quanto maior, melhor; é o critério mais conservador de liquidez.
    /// </remarks>
    /// <param name="disponibilidades">Caixa e equivalentes de caixa, em moeda.</param>
    /// <param name="aplicacoesCurtoPrazo">Aplicações financeiras de curto prazo, em moeda.</param>
    /// <param name="passivoCirculante">Passivo circulante, em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="passivoCirculante"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var liquidez = IndicadoresFinanceiros.IndiceLiquidezImediata(50m, 50m, 100m); // 1
    /// </code>
    /// </example>
    public static decimal IndiceLiquidezImediata(decimal disponibilidades, decimal aplicacoesCurtoPrazo, decimal passivoCirculante) =>
        Razao(disponibilidades + aplicacoesCurtoPrazo, passivoCirculante, nameof(passivoCirculante));

    /// <summary>Calcula o capital circulante líquido (capital de giro líquido contábil).</summary>
    /// <remarks>
    /// Capital circulante líquido = ativo circulante − passivo circulante.
    /// Positivo indica que o ativo circulante financia todo o passivo circulante; negativo, o contrário.
    /// </remarks>
    /// <param name="ativoCirculante">Ativo circulante, em moeda.</param>
    /// <param name="passivoCirculante">Passivo circulante, em moeda.</param>
    /// <returns>Valor em moeda, que pode ser negativo.</returns>
    /// <example>
    /// <code>
    /// var ccl = IndicadoresFinanceiros.CapitalCirculanteLiquido(300m, 200m); // 100
    /// </code>
    /// </example>
    public static decimal CapitalCirculanteLiquido(decimal ativoCirculante, decimal passivoCirculante) =>
        ativoCirculante - passivoCirculante;

    /// <summary>Calcula o fluxo de caixa operacional sobre a dívida total.</summary>
    /// <remarks>
    /// Fluxo de caixa operacional sobre dívida = fluxo de caixa operacional / dívida total.
    /// Quanto maior, mais rápido a geração de caixa da operação consegue quitar a dívida
    /// (0,25 = quitaria 25% da dívida por período).
    /// </remarks>
    /// <param name="fluxoCaixaOperacional">Fluxo de caixa operacional do período, em moeda.</param>
    /// <param name="dividaTotal">Dívida total, em moeda.</param>
    /// <returns>Índice em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="dividaTotal"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var indice = IndicadoresFinanceiros.FluxoCaixaOperacionalSobreDivida(50m, 200m); // 0,25
    /// </code>
    /// </example>
    public static decimal FluxoCaixaOperacionalSobreDivida(decimal fluxoCaixaOperacional, decimal dividaTotal) =>
        Razao(fluxoCaixaOperacional, dividaTotal, nameof(dividaTotal));

    #endregion

    #region Endividamento

    /// <summary>Calcula o endividamento geral: parcela do ativo total financiada por passivo.</summary>
    /// <remarks>
    /// Endividamento geral = passivo total / ativo total.
    /// Quanto menor, menor a dependência de capital de terceiros.
    /// </remarks>
    /// <param name="passivoTotal">Passivo exigível total (circulante + não circulante), em moeda.</param>
    /// <param name="ativoTotal">Ativo total, em moeda.</param>
    /// <returns>Índice em fração (0,4 = 40% do ativo é financiado por terceiros).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="ativoTotal"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var endividamento = IndicadoresFinanceiros.EndividamentoGeral(400m, 1000m); // 0,4
    /// </code>
    /// </example>
    public static decimal EndividamentoGeral(decimal passivoTotal, decimal ativoTotal) =>
        Razao(passivoTotal, ativoTotal, nameof(ativoTotal));

    /// <summary>Calcula a participação de capital de terceiros em relação ao patrimônio líquido.</summary>
    /// <remarks>
    /// Participação de capital de terceiros = capital de terceiros / patrimônio líquido.
    /// Quanto menor, menor a dependência de recursos de terceiros frente aos próprios.
    /// </remarks>
    /// <param name="capitalTerceiros">Capital de terceiros (passivo exigível), em moeda.</param>
    /// <param name="patrimonioLiquido">Patrimônio líquido, em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="patrimonioLiquido"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var indice = IndicadoresFinanceiros.ParticipacaoCapitalTerceiros(600m, 400m); // 1,5
    /// </code>
    /// </example>
    public static decimal ParticipacaoCapitalTerceiros(decimal capitalTerceiros, decimal patrimonioLiquido) =>
        Razao(capitalTerceiros, patrimonioLiquido, nameof(patrimonioLiquido));

    /// <summary>Calcula o endividamento de longo prazo sobre o patrimônio líquido.</summary>
    /// <remarks>
    /// Endividamento de longo prazo sobre PL = passivo não circulante / patrimônio líquido.
    /// Quanto menor, menor o peso das dívidas de longo prazo frente ao capital próprio.
    /// </remarks>
    /// <param name="passivoNaoCirculante">Passivo não circulante, em moeda.</param>
    /// <param name="patrimonioLiquido">Patrimônio líquido, em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="patrimonioLiquido"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var indice = IndicadoresFinanceiros.EndividamentoLongoPrazoSobrePL(300m, 600m); // 0,5
    /// </code>
    /// </example>
    public static decimal EndividamentoLongoPrazoSobrePL(decimal passivoNaoCirculante, decimal patrimonioLiquido) =>
        Razao(passivoNaoCirculante, patrimonioLiquido, nameof(patrimonioLiquido));

    /// <summary>Calcula o multiplicador de alavancagem (quantas vezes o ativo é maior que o patrimônio líquido).</summary>
    /// <remarks>
    /// Multiplicador de alavancagem = ativo total / patrimônio líquido.
    /// Quanto maior, mais alavancada a empresa; é o fator de alavancagem da decomposição DuPont do ROE.
    /// </remarks>
    /// <param name="ativoTotal">Ativo total, em moeda.</param>
    /// <param name="patrimonioLiquido">Patrimônio líquido, em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="patrimonioLiquido"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var multiplicador = IndicadoresFinanceiros.MultiplicadorAlavancagem(1000m, 250m); // 4
    /// </code>
    /// </example>
    public static decimal MultiplicadorAlavancagem(decimal ativoTotal, decimal patrimonioLiquido) =>
        Razao(ativoTotal, patrimonioLiquido, nameof(patrimonioLiquido));

    /// <summary>Calcula a cobertura de juros: quantas vezes o resultado operacional paga as despesas de juros.</summary>
    /// <remarks>
    /// Cobertura de juros = EBIT / despesa de juros.
    /// Quanto maior, mais folgada a capacidade de pagar juros; abaixo de 1 o EBIT não cobre os juros.
    /// </remarks>
    /// <param name="ebit">Resultado operacional antes de juros e impostos (EBIT), em moeda.</param>
    /// <param name="despesaJuros">Despesa de juros do período, em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="despesaJuros"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var cobertura = IndicadoresFinanceiros.CoberturaDeJuros(600m, 200m); // 3
    /// </code>
    /// </example>
    public static decimal CoberturaDeJuros(decimal ebit, decimal despesaJuros) =>
        Razao(ebit, despesaJuros, nameof(despesaJuros));

    /// <summary>Calcula o índice de cobertura do serviço da dívida.</summary>
    /// <remarks>
    /// Cobertura do serviço da dívida = resultado operacional líquido / serviço da dívida.
    /// O serviço da dívida é a soma de juros e amortizações do período. Quanto maior, melhor;
    /// abaixo de 1 a operação não gera o suficiente para pagar a dívida do período.
    /// </remarks>
    /// <param name="resultadoOperacionalLiquido">Resultado operacional líquido do período, em moeda.</param>
    /// <param name="servicoDivida">Serviço da dívida do período (juros + amortizações), em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="servicoDivida"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var indice = IndicadoresFinanceiros.IndiceCoberturaServicoDivida(900m, 300m); // 3
    /// </code>
    /// </example>
    public static decimal IndiceCoberturaServicoDivida(decimal resultadoOperacionalLiquido, decimal servicoDivida) =>
        Razao(resultadoOperacionalLiquido, servicoDivida, nameof(servicoDivida));

    /// <summary>Calcula a dívida líquida.</summary>
    /// <remarks>
    /// Dívida líquida = dívida bruta − caixa e equivalentes. Negativa quando o caixa supera a dívida
    /// (caixa líquido). Quais dívidas e aplicações entram é definição de quem chama. Não valida os
    /// argumentos.
    /// </remarks>
    /// <param name="dividaBruta">Dívida bruta (empréstimos, financiamentos e debêntures), em moeda.</param>
    /// <param name="caixaEEquivalentes">Caixa, equivalentes de caixa e aplicações financeiras líquidas, em moeda.</param>
    /// <returns>A dívida líquida, em moeda.</returns>
    /// <example>
    /// <code>
    /// var dividaLiquida = IndicadoresFinanceiros.DividaLiquida(400m, 100m); // 300
    /// </code>
    /// </example>
    public static decimal DividaLiquida(decimal dividaBruta, decimal caixaEEquivalentes) =>
        dividaBruta - caixaEEquivalentes;

    /// <summary>Calcula a alavancagem pela razão dívida líquida / EBITDA.</summary>
    /// <remarks>
    /// Dívida líquida / EBITDA: quantos anos de geração operacional de caixa pagariam a dívida.
    /// Aparece em cláusulas de dívida (covenants), com a definição de cada contrato. O EBITDA vem de
    /// <see cref="Contabil.EBITDA"/>, em geral dos últimos 12 meses.
    /// </remarks>
    /// <param name="dividaLiquida">Dívida líquida, em moeda (ver <see cref="DividaLiquida"/>).</param>
    /// <param name="ebitda">EBITDA do período, em moeda.</param>
    /// <returns>A razão, em vezes (2,5 = dívida líquida de 2,5 EBITDAs).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="ebitda"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var alavancagem = IndicadoresFinanceiros.DividaLiquidaSobreEBITDA(300m, 120m); // 2,5
    /// </code>
    /// </example>
    public static decimal DividaLiquidaSobreEBITDA(decimal dividaLiquida, decimal ebitda) =>
        Razao(dividaLiquida, ebitda, nameof(ebitda));

    #endregion

    #region Rentabilidade

    /// <summary>Calcula a margem bruta.</summary>
    /// <remarks>
    /// Margem bruta = lucro bruto / receita líquida.
    /// Quanto maior, mais sobra de cada real vendido depois do custo das mercadorias ou serviços.
    /// </remarks>
    /// <param name="lucroBruto">Lucro bruto do período, em moeda.</param>
    /// <param name="receitaLiquida">Receita líquida do período, em moeda.</param>
    /// <returns>Margem em fração (0,4 = 40%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="receitaLiquida"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var margem = IndicadoresFinanceiros.MargemBruta(400m, 1000m); // 0,4
    /// </code>
    /// </example>
    public static decimal MargemBruta(decimal lucroBruto, decimal receitaLiquida) =>
        Razao(lucroBruto, receitaLiquida, nameof(receitaLiquida));

    /// <summary>Calcula a margem operacional.</summary>
    /// <remarks>
    /// Margem operacional = lucro operacional / receita líquida.
    /// Quanto maior, melhor a eficiência da operação antes de resultado financeiro e impostos.
    /// </remarks>
    /// <param name="lucroOperacional">Lucro operacional do período, em moeda.</param>
    /// <param name="receitaLiquida">Receita líquida do período, em moeda.</param>
    /// <returns>Margem em fração (0,2 = 20%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="receitaLiquida"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var margem = IndicadoresFinanceiros.MargemOperacional(200m, 1000m); // 0,2
    /// </code>
    /// </example>
    public static decimal MargemOperacional(decimal lucroOperacional, decimal receitaLiquida) =>
        Razao(lucroOperacional, receitaLiquida, nameof(receitaLiquida));

    /// <summary>Calcula a margem líquida.</summary>
    /// <remarks>
    /// Margem líquida = lucro líquido / receita líquida.
    /// Quanto maior, mais do faturamento vira lucro; prejuízo gera margem negativa.
    /// </remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="receitaLiquida">Receita líquida do período, em moeda.</param>
    /// <returns>Margem em fração (0,1 = 10%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="receitaLiquida"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var margem = IndicadoresFinanceiros.MargemLiquida(100m, 1000m); // 0,1
    /// </code>
    /// </example>
    public static decimal MargemLiquida(decimal lucroLiquido, decimal receitaLiquida) =>
        Razao(lucroLiquido, receitaLiquida, nameof(receitaLiquida));

    /// <summary>Calcula o retorno sobre o ativo total (ROA).</summary>
    /// <remarks>
    /// ROA = lucro líquido / ativo total.
    /// Quanto maior, melhor o aproveitamento dos ativos. Por convenção, use o ativo total médio
    /// do período quando o lucro for de um período inteiro.
    /// </remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="ativoTotal">Ativo total (de preferência médio), em moeda.</param>
    /// <returns>Retorno em fração do período (0,1 = 10%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="ativoTotal"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var roa = IndicadoresFinanceiros.ROA(100m, 1000m); // 0,1
    /// </code>
    /// </example>
    public static decimal ROA(decimal lucroLiquido, decimal ativoTotal) =>
        Razao(lucroLiquido, ativoTotal, nameof(ativoTotal));

    /// <summary>Calcula o retorno sobre o patrimônio líquido (ROE).</summary>
    /// <remarks>
    /// ROE = lucro líquido / patrimônio líquido.
    /// Quanto maior, melhor a remuneração do capital dos sócios. Por convenção, use o patrimônio
    /// líquido médio do período. Patrimônio líquido negativo produz um ROE sem sentido econômico.
    /// </remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="patrimonioLiquido">Patrimônio líquido (de preferência médio), em moeda.</param>
    /// <returns>Retorno em fração do período (0,2 = 20%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="patrimonioLiquido"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var roe = IndicadoresFinanceiros.ROE(100m, 500m); // 0,2
    /// </code>
    /// </example>
    public static decimal ROE(decimal lucroLiquido, decimal patrimonioLiquido) =>
        Razao(lucroLiquido, patrimonioLiquido, nameof(patrimonioLiquido));

    /// <summary>Calcula o retorno sobre o investimento (ROI).</summary>
    /// <remarks>
    /// ROI = (valor obtido − custo do investimento) / custo do investimento.
    /// Quanto maior, melhor; negativo indica perda. Não considera o prazo do investimento.
    /// </remarks>
    /// <param name="valorObtido">Valor total obtido com o investimento (ganho bruto), em moeda.</param>
    /// <param name="custoInvestimento">Custo do investimento, em moeda.</param>
    /// <returns>Retorno em fração (0,2 = 20%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="custoInvestimento"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var roi = IndicadoresFinanceiros.ROI(1200m, 1000m); // 0,2
    /// </code>
    /// </example>
    public static decimal ROI(decimal valorObtido, decimal custoInvestimento) =>
        Razao(valorObtido - custoInvestimento, custoInvestimento, nameof(custoInvestimento));

    /// <summary>Calcula o retorno sobre o capital investido (ROIC).</summary>
    /// <remarks>
    /// ROIC = EBIT × (1 − alíquota de imposto) / capital investido.
    /// O numerador é o resultado operacional após impostos (NOPAT). Quanto maior, melhor; compare
    /// com o custo de capital. A alíquota não é validada.
    /// </remarks>
    /// <param name="ebit">Resultado operacional antes de juros e impostos (EBIT), em moeda.</param>
    /// <param name="aliquotaImposto">Alíquota de imposto sobre o resultado, em fração (0,34 = 34%).</param>
    /// <param name="capitalInvestido">Capital investido, em moeda. A definição (por exemplo, quais dívidas entram) é do chamador.</param>
    /// <returns>Retorno em fração do período (0,33 = 33%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="capitalInvestido"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var roic = IndicadoresFinanceiros.ROIC(1000m, 0.34m, 2000m); // 0,33
    /// </code>
    /// </example>
    public static decimal ROIC(decimal ebit, decimal aliquotaImposto, decimal capitalInvestido) =>
        Razao(ebit * (1 - aliquotaImposto), capitalInvestido, nameof(capitalInvestido));

    /// <summary>Calcula o retorno sobre o ativo líquido (ativo fixo mais capital de giro).</summary>
    /// <remarks>
    /// Retorno sobre ativo líquido = lucro líquido / (ativo fixo + capital de giro).
    /// Quanto maior, melhor o retorno sobre os recursos efetivamente empregados na operação.
    /// </remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="ativoFixo">Ativo fixo, em moeda.</param>
    /// <param name="capitalGiro">Capital de giro, em moeda.</param>
    /// <returns>Retorno em fração do período (0,2 = 20%).</returns>
    /// <exception cref="System.ArgumentException">Quando a soma de <paramref name="ativoFixo"/> e <paramref name="capitalGiro"/> é zero (o nome do parâmetro informado é <c>capitalGiro</c>).</exception>
    /// <example>
    /// <code>
    /// var retorno = IndicadoresFinanceiros.RetornoSobreAtivoLiquido(150m, 500m, 250m); // 0,2
    /// </code>
    /// </example>
    public static decimal RetornoSobreAtivoLiquido(decimal lucroLiquido, decimal ativoFixo, decimal capitalGiro)
    {
        Validar.Argumento(ativoFixo + capitalGiro != 0, nameof(capitalGiro),
            $"A soma '{nameof(ativoFixo)}' + '{nameof(capitalGiro)}' não pode ser zero.");
        return lucroLiquido / (ativoFixo + capitalGiro);
    }

    /// <summary>Calcula o valor econômico agregado no período (lucro econômico).</summary>
    /// <remarks>
    /// Valor econômico agregado = NOPAT − custo de capital × capital investido, com
    /// NOPAT = EBIT × (1 − alíquota). Positivo quando o negócio rende acima do custo do capital que
    /// usa, isto é, quando o <see cref="ROIC"/> supera o custo de capital. É a conta conhecida pelo
    /// nome comercial EVA. O custo de capital pode vir de
    /// <see cref="AnaliseInvestimentos.WACC"/>. A alíquota não é validada.
    /// </remarks>
    /// <param name="ebit">Resultado operacional antes de juros e impostos (EBIT), em moeda.</param>
    /// <param name="aliquotaImposto">Alíquota de imposto sobre o resultado, em fração (0,34 = 34%).</param>
    /// <param name="capitalInvestido">Capital investido, em moeda. A definição é do chamador, a mesma do <see cref="ROIC"/>.</param>
    /// <param name="custoCapital">Custo de capital do período, em fração (0,12 = 12%).</param>
    /// <returns>O valor econômico agregado, em moeda.</returns>
    /// <example>
    /// <code>
    /// // 1000 × (1 − 34%) − 12% × 2000
    /// var valor = IndicadoresFinanceiros.ValorEconomicoAgregado(1000m, 0.34m, 2000m, 0.12m); // 420
    /// </code>
    /// </example>
    public static decimal ValorEconomicoAgregado(decimal ebit, decimal aliquotaImposto, decimal capitalInvestido, decimal custoCapital) =>
        ebit * (1 - aliquotaImposto) - custoCapital * capitalInvestido;

    #endregion

    #region Atividade

    /// <summary>Calcula o giro do ativo.</summary>
    /// <remarks>
    /// Giro do ativo = receita líquida / ativo total.
    /// Quanto maior, mais receita cada real de ativo gera. Por convenção, use o ativo total médio.
    /// </remarks>
    /// <param name="receitaLiquida">Receita líquida do período, em moeda.</param>
    /// <param name="ativoTotal">Ativo total (de preferência médio), em moeda.</param>
    /// <returns>Giro em vezes por período.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="ativoTotal"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var giro = IndicadoresFinanceiros.GiroAtivo(2000m, 1000m); // 2
    /// </code>
    /// </example>
    public static decimal GiroAtivo(decimal receitaLiquida, decimal ativoTotal) =>
        Razao(receitaLiquida, ativoTotal, nameof(ativoTotal));

    /// <summary>Calcula a relação entre o ativo total e a receita líquida (inverso do giro do ativo).</summary>
    /// <remarks>
    /// Ativo sobre receita = ativo total / receita líquida.
    /// Quanto menor, menos ativo é necessário para gerar cada real de receita.
    /// </remarks>
    /// <param name="ativoTotal">Ativo total, em moeda.</param>
    /// <param name="receitaLiquida">Receita líquida do período, em moeda.</param>
    /// <returns>Índice em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="receitaLiquida"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var indice = IndicadoresFinanceiros.AtivoSobreReceita(1000m, 2000m); // 0,5
    /// </code>
    /// </example>
    public static decimal AtivoSobreReceita(decimal ativoTotal, decimal receitaLiquida) =>
        Razao(ativoTotal, receitaLiquida, nameof(receitaLiquida));

    /// <summary>Calcula o giro do estoque.</summary>
    /// <remarks>
    /// Giro do estoque = CMV (ou receita) / estoque médio.
    /// Quanto maior, mais rápido o estoque é renovado. Por convenção, o numerador é o custo das
    /// mercadorias vendidas (CMV) e o denominador, o estoque médio do período; usar a receita no
    /// lugar do CMV é uma aproximação aceita, mas os resultados não são comparáveis entre si.
    /// </remarks>
    /// <param name="cmvOuReceita">CMV (preferencial) ou receita do período, em moeda.</param>
    /// <param name="estoqueMedio">Estoque médio do período, em moeda.</param>
    /// <returns>Giro em vezes por período.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="estoqueMedio"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var giro = IndicadoresFinanceiros.GiroEstoque(600m, 200m); // 3
    /// </code>
    /// </example>
    public static decimal GiroEstoque(decimal cmvOuReceita, decimal estoqueMedio) =>
        Razao(cmvOuReceita, estoqueMedio, nameof(estoqueMedio));

    /// <summary>Calcula o giro das contas a receber.</summary>
    /// <remarks>
    /// Giro das contas a receber = receita de vendas a prazo / contas a receber médio.
    /// Quanto maior, mais rápido os clientes pagam.
    /// </remarks>
    /// <param name="receitaVendasPrazo">Receita de vendas a prazo do período, em moeda.</param>
    /// <param name="contasReceberMedio">Saldo médio de contas a receber do período, em moeda.</param>
    /// <returns>Giro em vezes por período.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="contasReceberMedio"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var giro = IndicadoresFinanceiros.GiroContasReceber(1200m, 300m); // 4
    /// </code>
    /// </example>
    public static decimal GiroContasReceber(decimal receitaVendasPrazo, decimal contasReceberMedio) =>
        Razao(receitaVendasPrazo, contasReceberMedio, nameof(contasReceberMedio));

    /// <summary>Calcula o prazo médio de recebimento a partir das contas a receber e da receita.</summary>
    /// <remarks>
    /// Prazo médio de recebimento = contas a receber × dias do ano / receita de vendas.
    /// Quanto menor, mais rápido a empresa recebe. A multiplicação ocorre antes da divisão para
    /// haver um só arredondamento (ver Precisao/UnificacaoDuplicadosTests). O período da receita
    /// deve ser anual para a conversão em dias ser coerente com <paramref name="baseDias"/>.
    /// </remarks>
    /// <param name="contasReceber">Saldo de contas a receber (de preferência médio), em moeda.</param>
    /// <param name="receitaVendas">Receita de vendas do período anual, em moeda.</param>
    /// <param name="baseDias">Base de dias do ano (360, 365 ou 252) usada para converter a razão em dias; padrão 365 corridos.</param>
    /// <returns>Prazo em dias.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="baseDias"/> não é um valor definido de <see cref="BaseDias"/> ou quando <paramref name="receitaVendas"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var prazo = IndicadoresFinanceiros.PrazoMedioRecebimento(250m, 1000m, BaseDias.Corridos360); // 90
    /// </code>
    /// </example>
    // Multiplica antes de dividir: um só arredondamento (ver Precisao/UnificacaoDuplicadosTests).
    public static decimal PrazoMedioRecebimento(decimal contasReceber, decimal receitaVendas, BaseDias baseDias = BaseDias.Corridos365) =>
        Razao(contasReceber * baseDias.DiasPorAno(), receitaVendas, nameof(receitaVendas));

    /// <summary>Calcula o prazo médio de recebimento a partir do giro das contas a receber.</summary>
    /// <remarks>
    /// Prazo médio de recebimento = dias do ano / giro das contas a receber.
    /// Quanto menor, mais rápido a empresa recebe. O giro deve ser anual para ser coerente com
    /// <paramref name="baseDias"/>.
    /// </remarks>
    /// <param name="giroContasReceber">Giro anual das contas a receber, em vezes (ver <see cref="GiroContasReceber"/>).</param>
    /// <param name="baseDias">Base de dias do ano (360, 365 ou 252); padrão 365 corridos.</param>
    /// <returns>Prazo em dias.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="baseDias"/> não é um valor definido de <see cref="BaseDias"/> ou quando <paramref name="giroContasReceber"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var prazo = IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro(4m, BaseDias.Corridos360); // 90
    /// </code>
    /// </example>
    public static decimal PrazoMedioRecebimentoPorGiro(decimal giroContasReceber, BaseDias baseDias = BaseDias.Corridos365) =>
        Razao(baseDias.DiasPorAno(), giroContasReceber, nameof(giroContasReceber));

    /// <summary>Calcula o prazo médio de estocagem a partir do giro do estoque.</summary>
    /// <remarks>
    /// Prazo médio de estocagem = dias do ano / giro do estoque.
    /// Quanto menor, menos tempo o estoque fica parado. O giro deve ser anual para ser coerente
    /// com <paramref name="baseDias"/>.
    /// </remarks>
    /// <param name="giroEstoque">Giro anual do estoque, em vezes (ver <see cref="GiroEstoque"/>).</param>
    /// <param name="baseDias">Base de dias do ano (360, 365 ou 252); padrão 365 corridos.</param>
    /// <returns>Prazo em dias.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="baseDias"/> não é um valor definido de <see cref="BaseDias"/> ou quando <paramref name="giroEstoque"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var prazo = IndicadoresFinanceiros.PrazoMedioEstocagemPorGiro(6m, BaseDias.Corridos360); // 60
    /// </code>
    /// </example>
    public static decimal PrazoMedioEstocagemPorGiro(decimal giroEstoque, BaseDias baseDias = BaseDias.Corridos365) =>
        Razao(baseDias.DiasPorAno(), giroEstoque, nameof(giroEstoque));

    /// <summary>Calcula o prazo médio de pagamento aos fornecedores.</summary>
    /// <remarks>
    /// Prazo médio de pagamento = fornecedores / compras × dias do ano.
    /// Quanto maior, mais prazo a empresa obtém dos fornecedores. As compras devem ser anuais
    /// para a conversão em dias ser coerente com <paramref name="baseDias"/>.
    /// </remarks>
    /// <param name="fornecedores">Saldo de fornecedores (de preferência médio), em moeda.</param>
    /// <param name="compras">Compras do período anual, em moeda.</param>
    /// <param name="baseDias">Base de dias do ano (360, 365 ou 252); padrão 365 corridos.</param>
    /// <returns>Prazo em dias.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="compras"/> é zero ou quando <paramref name="baseDias"/> não é um valor definido de <see cref="BaseDias"/>.</exception>
    /// <example>
    /// <code>
    /// var prazo = IndicadoresFinanceiros.PrazoMedioPagamento(300m, 1200m, BaseDias.Corridos360); // 90
    /// </code>
    /// </example>
    public static decimal PrazoMedioPagamento(decimal fornecedores, decimal compras, BaseDias baseDias = BaseDias.Corridos365) =>
        Razao(fornecedores, compras, nameof(compras)) * baseDias.DiasPorAno();

    /// <summary>Calcula o ciclo financeiro (tempo entre pagar fornecedores e receber dos clientes).</summary>
    /// <remarks>
    /// Ciclo financeiro = prazo médio de estocagem + prazo médio de recebimento − prazo médio de pagamento.
    /// Quanto menor, menor a necessidade de financiar o giro; negativo indica que os fornecedores
    /// financiam toda a operação. Os três prazos devem estar na mesma unidade.
    /// </remarks>
    /// <param name="prazoMedioEstocagem">Prazo médio de estocagem, em dias.</param>
    /// <param name="prazoMedioRecebimento">Prazo médio de recebimento, em dias.</param>
    /// <param name="prazoMedioPagamento">Prazo médio de pagamento, em dias.</param>
    /// <returns>Ciclo financeiro em dias, que pode ser negativo.</returns>
    /// <example>
    /// <code>
    /// var ciclo = IndicadoresFinanceiros.CicloFinanceiro(60m, 90m, 45m); // 105
    /// </code>
    /// </example>
    public static decimal CicloFinanceiro(decimal prazoMedioEstocagem, decimal prazoMedioRecebimento, decimal prazoMedioPagamento) =>
        prazoMedioEstocagem + prazoMedioRecebimento - prazoMedioPagamento;

    #endregion

    #region Capital de giro

    /// <summary>Necessidade de capital de giro: ativo cíclico (operacional) menos passivo cíclico.</summary>
    /// <remarks>
    /// Necessidade de capital de giro = ativo cíclico − passivo cíclico.
    /// Positiva indica que a operação consome recursos; negativa, que gera recursos.
    /// Convenção de Assaf Neto (modelo Fleuriet); não há norma que a defina.
    /// </remarks>
    /// <param name="ativoCiclico">Ativo cíclico (operacional), em moeda.</param>
    /// <param name="passivoCiclico">Passivo cíclico (operacional), em moeda.</param>
    /// <returns>Valor em moeda, que pode ser negativo.</returns>
    /// <example>
    /// <code>
    /// var ncg = IndicadoresFinanceiros.NecessidadeCapitalDeGiro(80000m, 50000m); // 30000
    /// </code>
    /// </example>
    public static decimal NecessidadeCapitalDeGiro(decimal ativoCiclico, decimal passivoCiclico) =>
        ativoCiclico - passivoCiclico;

    #endregion

    #region Ponto de equilíbrio
    // Convenção de contabilidade gerencial (Assaf Neto, Martins); sem regra legal.

    /// <summary>Ponto de equilíbrio contábil em unidades: custos fixos / margem de contribuição unitária.</summary>
    /// <remarks>
    /// Ponto de equilíbrio contábil = custos fixos / (preço de venda unitário − custo variável unitário).
    /// É a quantidade em que o resultado contábil é zero.
    /// </remarks>
    /// <param name="custosFixos">Custos fixos do período, em moeda.</param>
    /// <param name="precoVendaUnitario">Preço de venda por unidade, em moeda.</param>
    /// <param name="custoVariavelUnitario">Custo variável por unidade, em moeda.</param>
    /// <returns>Quantidade em unidades.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando a margem de contribuição unitária (<paramref name="precoVendaUnitario"/> − <paramref name="custoVariavelUnitario"/>) é zero; o nome do parâmetro informado é <c>margemContribuicaoUnitaria</c>.</exception>
    /// <example>
    /// <code>
    /// var unidades = IndicadoresFinanceiros.PontoEquilibrioContabil(10000m, 50m, 30m); // 500
    /// </code>
    /// </example>
    public static decimal PontoEquilibrioContabil(decimal custosFixos, decimal precoVendaUnitario, decimal custoVariavelUnitario) =>
        Razao(custosFixos, Contabil.MargemContribuicaoUnitaria(precoVendaUnitario, custoVariavelUnitario), "margemContribuicaoUnitaria");

    /// <summary>Ponto de equilíbrio econômico em unidades: (custos fixos + lucro desejado) / margem de contribuição unitária.</summary>
    /// <remarks>
    /// Ponto de equilíbrio econômico = (custos fixos + lucro desejado) / (preço de venda unitário − custo variável unitário).
    /// É a quantidade necessária para atingir o lucro desejado.
    /// </remarks>
    /// <param name="custosFixos">Custos fixos do período, em moeda.</param>
    /// <param name="lucroDesejado">Lucro desejado no período, em moeda.</param>
    /// <param name="precoVendaUnitario">Preço de venda por unidade, em moeda.</param>
    /// <param name="custoVariavelUnitario">Custo variável por unidade, em moeda.</param>
    /// <returns>Quantidade em unidades.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando a margem de contribuição unitária (<paramref name="precoVendaUnitario"/> − <paramref name="custoVariavelUnitario"/>) é zero; o nome do parâmetro informado é <c>margemContribuicaoUnitaria</c>.</exception>
    /// <example>
    /// <code>
    /// var unidades = IndicadoresFinanceiros.PontoEquilibrioEconomico(10000m, 4000m, 50m, 30m); // 700
    /// </code>
    /// </example>
    public static decimal PontoEquilibrioEconomico(decimal custosFixos, decimal lucroDesejado, decimal precoVendaUnitario, decimal custoVariavelUnitario) =>
        Razao(custosFixos + lucroDesejado, Contabil.MargemContribuicaoUnitaria(precoVendaUnitario, custoVariavelUnitario), "margemContribuicaoUnitaria");

    /// <summary>Ponto de equilíbrio financeiro em unidades: (custos fixos − custos não desembolsáveis) / margem de contribuição unitária.</summary>
    /// <remarks>
    /// Ponto de equilíbrio financeiro = (custos fixos − custos não desembolsáveis) / (preço de venda unitário − custo variável unitário).
    /// Custos não desembolsáveis são custos fixos que não saem do caixa, como a depreciação.
    /// É a quantidade em que o caixa operacional é zero.
    /// </remarks>
    /// <param name="custosFixos">Custos fixos do período, em moeda.</param>
    /// <param name="custosNaoDesembolsaveis">Parcela dos custos fixos que não sai do caixa (por exemplo, depreciação), em moeda.</param>
    /// <param name="precoVendaUnitario">Preço de venda por unidade, em moeda.</param>
    /// <param name="custoVariavelUnitario">Custo variável por unidade, em moeda.</param>
    /// <returns>Quantidade em unidades.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando a margem de contribuição unitária (<paramref name="precoVendaUnitario"/> − <paramref name="custoVariavelUnitario"/>) é zero; o nome do parâmetro informado é <c>margemContribuicaoUnitaria</c>.</exception>
    /// <example>
    /// <code>
    /// var unidades = IndicadoresFinanceiros.PontoEquilibrioFinanceiro(10000m, 2000m, 50m, 30m); // 400
    /// </code>
    /// </example>
    public static decimal PontoEquilibrioFinanceiro(decimal custosFixos, decimal custosNaoDesembolsaveis, decimal precoVendaUnitario, decimal custoVariavelUnitario) =>
        Razao(custosFixos - custosNaoDesembolsaveis, Contabil.MargemContribuicaoUnitaria(precoVendaUnitario, custoVariavelUnitario), "margemContribuicaoUnitaria");

    /// <summary>Ponto de equilíbrio contábil em receita: custos fixos / índice da margem de contribuição.</summary>
    /// <remarks>
    /// Índice da margem de contribuição = (preço de venda unitário − custo variável unitário) / preço de venda unitário.
    /// Ponto de equilíbrio em receita = custos fixos / índice da margem de contribuição.
    /// É a receita em que o resultado contábil é zero.
    /// </remarks>
    /// <param name="custosFixos">Custos fixos do período, em moeda.</param>
    /// <param name="precoVendaUnitario">Preço de venda por unidade, em moeda.</param>
    /// <param name="custoVariavelUnitario">Custo variável por unidade, em moeda.</param>
    /// <returns>Receita em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="precoVendaUnitario"/> é zero ou quando o índice da margem de contribuição é zero (<paramref name="precoVendaUnitario"/> igual a <paramref name="custoVariavelUnitario"/>); neste caso o nome do parâmetro informado é <c>indiceMargemContribuicao</c>.</exception>
    /// <example>
    /// <code>
    /// var receita = IndicadoresFinanceiros.PontoEquilibrioEmReceita(10000m, 50m, 30m); // 25000
    /// </code>
    /// </example>
    public static decimal PontoEquilibrioEmReceita(decimal custosFixos, decimal precoVendaUnitario, decimal custoVariavelUnitario)
    {
        Validar.DiferenteDeZero(precoVendaUnitario, nameof(precoVendaUnitario));
        var indice = Contabil.MargemContribuicaoUnitaria(precoVendaUnitario, custoVariavelUnitario) / precoVendaUnitario;
        return Razao(custosFixos, indice, "indiceMargemContribuicao");
    }

    /// <summary>Margem de segurança: (vendas − ponto de equilíbrio) / vendas.</summary>
    /// <remarks>
    /// Margem de segurança = (vendas − ponto de equilíbrio) / vendas.
    /// Quanto maior, mais as vendas podem cair antes de o resultado ficar negativo; negativa
    /// indica vendas abaixo do ponto de equilíbrio. Vendas e ponto de equilíbrio devem estar na
    /// mesma unidade (ambos em unidades ou ambos em moeda).
    /// </remarks>
    /// <param name="vendas">Vendas do período, na mesma unidade de <paramref name="pontoEquilibrio"/>.</param>
    /// <param name="pontoEquilibrio">Ponto de equilíbrio do período, na mesma unidade de <paramref name="vendas"/>.</param>
    /// <returns>Margem em fração (0,375 = 37,5%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="vendas"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var margem = IndicadoresFinanceiros.MargemDeSeguranca(800m, 500m); // 0,375
    /// </code>
    /// </example>
    public static decimal MargemDeSeguranca(decimal vendas, decimal pontoEquilibrio) =>
        Razao(vendas - pontoEquilibrio, vendas, nameof(vendas));

    #endregion

    #region Análise vertical e horizontal

    /// <summary>Análise vertical: participação do item na base (ex.: ativo total ou receita líquida).</summary>
    /// <remarks>
    /// Análise vertical = item / base de comparação.
    /// Use o ativo total como base para itens do balanço patrimonial e a receita líquida como base
    /// para itens da demonstração do resultado.
    /// </remarks>
    /// <param name="item">Valor do item analisado, em moeda.</param>
    /// <param name="baseDeComparacao">Valor da base de comparação, em moeda.</param>
    /// <returns>Participação em fração (0,25 = 25%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="baseDeComparacao"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var participacao = IndicadoresFinanceiros.AnaliseVertical(250m, 1000m); // 0,25
    /// </code>
    /// </example>
    public static decimal AnaliseVertical(decimal item, decimal baseDeComparacao) =>
        Razao(item, baseDeComparacao, nameof(baseDeComparacao));

    /// <summary>Número-índice da análise horizontal: valor do período / valor do período-base (1 = sem variação).</summary>
    /// <remarks>
    /// Número-índice = valor do período / valor do período-base.
    /// Acima de 1 houve crescimento; abaixo de 1, redução.
    /// </remarks>
    /// <param name="valorPeriodo">Valor do período analisado, em moeda.</param>
    /// <param name="valorPeriodoBase">Valor do período-base, em moeda.</param>
    /// <returns>Número-índice (1,2 = 20% acima da base).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="valorPeriodoBase"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var indice = IndicadoresFinanceiros.AnaliseHorizontalIndice(120m, 100m); // 1,2
    /// </code>
    /// </example>
    public static decimal AnaliseHorizontalIndice(decimal valorPeriodo, decimal valorPeriodoBase) =>
        Razao(valorPeriodo, valorPeriodoBase, nameof(valorPeriodoBase));

    /// <summary>Variação da análise horizontal: valor do período / valor do período-base − 1.</summary>
    /// <remarks>
    /// Variação = valor do período / valor do período-base − 1.
    /// Positiva indica crescimento; negativa, redução.
    /// </remarks>
    /// <param name="valorPeriodo">Valor do período analisado, em moeda.</param>
    /// <param name="valorPeriodoBase">Valor do período-base, em moeda.</param>
    /// <returns>Variação em fração (0,2 = +20%; −0,5 = −50%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="valorPeriodoBase"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var variacao = IndicadoresFinanceiros.AnaliseHorizontalVariacao(120m, 100m); // 0,2
    /// </code>
    /// </example>
    public static decimal AnaliseHorizontalVariacao(decimal valorPeriodo, decimal valorPeriodoBase) =>
        AnaliseHorizontalIndice(valorPeriodo, valorPeriodoBase) - 1;

    #endregion

    #region Alavancagem

    /// <summary>Grau de alavancagem operacional: margem de contribuição total / EBIT (variação % do EBIT por 1% de variação nas vendas).</summary>
    /// <remarks>
    /// GAO = margem de contribuição total / EBIT.
    /// Quanto maior, mais sensível o EBIT a variações nas vendas (e maior o risco operacional).
    /// </remarks>
    /// <param name="margemContribuicaoTotal">Margem de contribuição total do período, em moeda.</param>
    /// <param name="ebit">Resultado operacional antes de juros e impostos (EBIT), em moeda.</param>
    /// <returns>Grau em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="ebit"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var gao = IndicadoresFinanceiros.GrauAlavancagemOperacional(16000m, 8000m); // 2
    /// </code>
    /// </example>
    public static decimal GrauAlavancagemOperacional(decimal margemContribuicaoTotal, decimal ebit) =>
        Razao(margemContribuicaoTotal, ebit, nameof(ebit));

    /// <summary>Grau de alavancagem operacional a partir de quantidade, preço, custo variável unitário e custos fixos.</summary>
    /// <remarks>
    /// Margem de contribuição total = quantidade × (preço de venda unitário − custo variável unitário).
    /// EBIT = margem de contribuição total − custos fixos.
    /// GAO = margem de contribuição total / EBIT.
    /// </remarks>
    /// <param name="quantidade">Quantidade vendida, em unidades.</param>
    /// <param name="precoVendaUnitario">Preço de venda por unidade, em moeda.</param>
    /// <param name="custoVariavelUnitario">Custo variável por unidade, em moeda.</param>
    /// <param name="custosFixos">Custos fixos do período, em moeda.</param>
    /// <returns>Grau em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando o EBIT calculado (margem de contribuição total − <paramref name="custosFixos"/>) é zero, isto é, a quantidade está exatamente no ponto de equilíbrio.</exception>
    /// <example>
    /// <code>
    /// var gao = IndicadoresFinanceiros.GrauAlavancagemOperacional(800m, 50m, 30m, 8000m); // 2
    /// </code>
    /// </example>
    public static decimal GrauAlavancagemOperacional(decimal quantidade, decimal precoVendaUnitario, decimal custoVariavelUnitario, decimal custosFixos)
    {
        var margemTotal = quantidade * Contabil.MargemContribuicaoUnitaria(precoVendaUnitario, custoVariavelUnitario);
        var ebit = margemTotal - custosFixos;
        if (ebit == 0)
            throw new System.ArgumentOutOfRangeException(nameof(custosFixos), custosFixos,
                $"O resultado operacional (margem de contribuição total − '{nameof(custosFixos)}') não pode ser zero.");
        return GrauAlavancagemOperacional(margemTotal, ebit);
    }

    /// <summary>Grau de alavancagem financeira: EBIT / (EBIT − despesas financeiras).</summary>
    /// <remarks>
    /// GAF = EBIT / (EBIT − despesas financeiras), em que o denominador é o lucro antes do imposto.
    /// Quanto maior, mais o lucro por ação reage a variações no EBIT; igual a 1 quando não há despesa financeira.
    /// </remarks>
    /// <param name="ebit">Resultado operacional antes de juros e impostos (EBIT), em moeda.</param>
    /// <param name="despesasFinanceiras">Despesas financeiras do período, em moeda.</param>
    /// <returns>Grau em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando o lucro antes do imposto (<paramref name="ebit"/> − <paramref name="despesasFinanceiras"/>) é zero; o nome do parâmetro informado é <c>lucroAntesDoImposto</c>.</exception>
    /// <example>
    /// <code>
    /// var gaf = IndicadoresFinanceiros.GrauAlavancagemFinanceira(6000m, 2000m); // 1,5
    /// </code>
    /// </example>
    public static decimal GrauAlavancagemFinanceira(decimal ebit, decimal despesasFinanceiras) =>
        Razao(ebit, ebit - despesasFinanceiras, "lucroAntesDoImposto");

    /// <summary>Grau de alavancagem total: GAO × GAF.</summary>
    /// <remarks>
    /// GAT = GAO × GAF.
    /// Mede quanto o lucro após o resultado financeiro reage a variações nas vendas.
    /// Os graus são recebidos prontos (ver <see cref="GrauAlavancagemOperacional(decimal, decimal)"/> e
    /// <see cref="GrauAlavancagemFinanceira"/>) e não são validados.
    /// </remarks>
    /// <param name="grauAlavancagemOperacional">Grau de alavancagem operacional, em vezes.</param>
    /// <param name="grauAlavancagemFinanceira">Grau de alavancagem financeira, em vezes.</param>
    /// <returns>Grau em vezes.</returns>
    /// <example>
    /// <code>
    /// var gat = IndicadoresFinanceiros.GrauAlavancagemTotal(2.5m, 1.6m); // 4
    /// </code>
    /// </example>
    public static decimal GrauAlavancagemTotal(decimal grauAlavancagemOperacional, decimal grauAlavancagemFinanceira) =>
        grauAlavancagemOperacional * grauAlavancagemFinanceira;

    #endregion
}
