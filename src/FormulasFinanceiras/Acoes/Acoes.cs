using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Indicadores e modelos de avaliação de ações: LPA, múltiplos (inclusive EV/EBITDA), dividendos,
/// beta, CAPM e Gordon.
/// </summary>
/// <remarks>
/// Taxas e razões são sempre frações (0,04 = 4%), valores monetários na mesma moeda e quantidades
/// em unidades de ações. Os métodos que dividem lançam <see cref="System.ArgumentOutOfRangeException"/>
/// quando o divisor é zero.
/// </remarks>
public static class Acoes
{
    private static decimal Razao(decimal numerador, decimal denominador, string parametroDenominador)
    {
        Validar.DiferenteDeZero(denominador, parametroDenominador);
        return numerador / denominador;
    }

    #region Lucro e patrimônio por ação

    /// <summary>Calcula o lucro por ação (LPA) básico.</summary>
    /// <remarks>
    /// LPA = (lucro líquido − dividendos preferenciais) / média ponderada de ações.
    /// Convenção do CPC 41: o lucro atribuível aos acionistas ordinários é dividido pela média
    /// ponderada das ações em circulação no período.
    /// </remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="mediaPonderadaAcoes">Média ponderada de ações em circulação no período, em unidades.</param>
    /// <param name="dividendosPreferenciais">Dividendos das ações preferenciais a deduzir do lucro, em moeda. Padrão 0.</param>
    /// <returns>Lucro por ação, em moeda por ação.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mediaPonderadaAcoes"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var lpa = Acoes.LPA(1000m, 100m, dividendosPreferenciais: 100m); // 9
    /// </code>
    /// </example>
    public static decimal LPA(decimal lucroLiquido, decimal mediaPonderadaAcoes, decimal dividendosPreferenciais = 0) =>
        Razao(lucroLiquido - dividendosPreferenciais, mediaPonderadaAcoes, nameof(mediaPonderadaAcoes));

    /// <summary>Calcula o lucro por ação (LPA) diluído, somando as ações potenciais ao denominador.</summary>
    /// <remarks>
    /// LPA diluído = (lucro líquido − dividendos preferenciais) / (média ponderada de ações + ações potenciais).
    /// As ações potenciais (opções, conversíveis etc.) são informadas já como quantidade equivalente
    /// de ações; o método não ajusta o numerador por efeitos de conversão.
    /// </remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="mediaPonderadaAcoes">Média ponderada de ações em circulação, em unidades.</param>
    /// <param name="acoesPotenciais">Ações adicionais que existiriam com a conversão dos instrumentos diluidores, em unidades.</param>
    /// <param name="dividendosPreferenciais">Dividendos das ações preferenciais a deduzir do lucro, em moeda. Padrão 0.</param>
    /// <returns>Lucro diluído por ação, em moeda por ação.</returns>
    /// <exception cref="System.ArgumentException">A soma de <paramref name="mediaPonderadaAcoes"/> e <paramref name="acoesPotenciais"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var lpaDiluido = Acoes.LPADiluido(1000m, 80m, 20m); // 10
    /// </code>
    /// </example>
    public static decimal LPADiluido(decimal lucroLiquido, decimal mediaPonderadaAcoes, decimal acoesPotenciais, decimal dividendosPreferenciais = 0)
    {
        Validar.Argumento(mediaPonderadaAcoes + acoesPotenciais != 0, nameof(acoesPotenciais),
            $"A soma '{nameof(mediaPonderadaAcoes)}' + '{nameof(acoesPotenciais)}' não pode ser zero.");
        return (lucroLiquido - dividendosPreferenciais) / (mediaPonderadaAcoes + acoesPotenciais);
    }

    /// <summary>Calcula o valor patrimonial por ação (VPA).</summary>
    /// <remarks>VPA = patrimônio líquido / número de ações. Quanto o patrimônio contábil atribui a cada ação.</remarks>
    /// <param name="patrimonioLiquido">Patrimônio líquido, em moeda.</param>
    /// <param name="numeroAcoes">Número de ações, em unidades.</param>
    /// <returns>Valor patrimonial por ação, em moeda por ação.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="numeroAcoes"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var vpa = Acoes.VPA(1000m, 100m); // 10
    /// </code>
    /// </example>
    public static decimal VPA(decimal patrimonioLiquido, decimal numeroAcoes) =>
        Razao(patrimonioLiquido, numeroAcoes, nameof(numeroAcoes));

    /// <summary>Calcula o lucro estimado a partir da receita e das despesas projetadas.</summary>
    /// <remarks>Lucro estimado = receita projetada − despesas projetadas. Não valida sinais; resultado negativo indica prejuízo projetado.</remarks>
    /// <param name="receitaProjetada">Receita projetada, em moeda.</param>
    /// <param name="despesasProjetadas">Despesas projetadas, em moeda.</param>
    /// <returns>Lucro estimado, em moeda.</returns>
    /// <example>
    /// <code>
    /// var lucro = Acoes.LucroEstimado(1000m, 800m); // 200
    /// </code>
    /// </example>
    public static decimal LucroEstimado(decimal receitaProjetada, decimal despesasProjetadas) =>
        receitaProjetada - despesasProjetadas;

    /// <summary>Calcula o lucro estimado a partir da receita projetada e da margem líquida projetada.</summary>
    /// <remarks>Lucro estimado = receita projetada × margem líquida projetada.</remarks>
    /// <param name="receitaProjetada">Receita projetada, em moeda.</param>
    /// <param name="margemLiquidaProjetada">Margem líquida projetada, em fração (0,10 = 10%).</param>
    /// <returns>Lucro estimado, em moeda.</returns>
    /// <example>
    /// <code>
    /// var lucro = Acoes.LucroEstimadoPorMargem(1000m, 0.10m); // 100
    /// </code>
    /// </example>
    public static decimal LucroEstimadoPorMargem(decimal receitaProjetada, decimal margemLiquidaProjetada) =>
        receitaProjetada * margemLiquidaProjetada;

    #endregion

    #region Múltiplos

    /// <summary>Calcula o múltiplo preço/lucro (P/L).</summary>
    /// <remarks>P/L = preço da ação / LPA. Indica quantos anos de lucro o preço atual representa, mantido o lucro constante.</remarks>
    /// <param name="preco">Preço da ação, em moeda.</param>
    /// <param name="lpa">Lucro por ação, em moeda por ação.</param>
    /// <returns>Múltiplo P/L, em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="lpa"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var pl = Acoes.PrecoSobreLucro(20m, 2m); // 10
    /// </code>
    /// </example>
    public static decimal PrecoSobreLucro(decimal preco, decimal lpa) => Razao(preco, lpa, nameof(lpa));

    /// <summary>Calcula o múltiplo preço/valor patrimonial (P/VP).</summary>
    /// <remarks>P/VP = preço da ação / VPA. Compara o preço de mercado com o valor contábil por ação.</remarks>
    /// <param name="preco">Preço da ação, em moeda.</param>
    /// <param name="vpa">Valor patrimonial por ação, em moeda por ação.</param>
    /// <returns>Múltiplo P/VP, em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="vpa"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var pvp = Acoes.PrecoSobreValorPatrimonial(30m, 10m); // 3
    /// </code>
    /// </example>
    public static decimal PrecoSobreValorPatrimonial(decimal preco, decimal vpa) => Razao(preco, vpa, nameof(vpa));

    /// <summary>Calcula o múltiplo preço/receita por ação (P/S).</summary>
    /// <remarks>P/S = preço da ação / receita por ação.</remarks>
    /// <param name="preco">Preço da ação, em moeda.</param>
    /// <param name="receitaPorAcao">Receita por ação, em moeda por ação.</param>
    /// <returns>Múltiplo preço/receita, em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="receitaPorAcao"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var ps = Acoes.PrecoSobreReceita(20m, 10m); // 2
    /// </code>
    /// </example>
    public static decimal PrecoSobreReceita(decimal preco, decimal receitaPorAcao) =>
        Razao(preco, receitaPorAcao, nameof(receitaPorAcao));

    /// <summary>Calcula o índice PEG (preço/lucro ajustado pelo crescimento do lucro).</summary>
    /// <remarks>
    /// PEG = P/L / (crescimento do LPA × 100). O crescimento é recebido em fração (0,10 = 10%); a
    /// convenção de mercado divide pelo crescimento em pontos percentuais, por isso o método multiplica por 100.
    /// </remarks>
    /// <param name="precoSobreLucro">Múltiplo P/L, em vezes.</param>
    /// <param name="crescimentoLpa">Crescimento esperado do LPA, em fração (0,10 = 10%).</param>
    /// <returns>Índice PEG, adimensional.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="crescimentoLpa"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var peg = Acoes.PEG(15m, 0.10m); // 1,5
    /// </code>
    /// </example>
    public static decimal PEG(decimal precoSobreLucro, decimal crescimentoLpa) =>
        Razao(precoSobreLucro, crescimentoLpa * 100, nameof(crescimentoLpa));

    /// <summary>Calcula o valor da firma (EV, enterprise value).</summary>
    /// <remarks>
    /// EV = valor de mercado das ações + dívida bruta − caixa e equivalentes. É o valor do negócio
    /// para todos os financiadores. Versão simples: participação de não controladores e ações
    /// preferenciais resgatáveis, quando relevantes, entram na dívida de quem chama. Não valida os
    /// argumentos.
    /// </remarks>
    /// <param name="valorDeMercado">Valor de mercado das ações (cotação × quantidade de ações), em moeda.</param>
    /// <param name="dividaBruta">Dívida bruta (empréstimos, financiamentos e debêntures), em moeda.</param>
    /// <param name="caixaEEquivalentes">Caixa, equivalentes de caixa e aplicações financeiras líquidas, em moeda.</param>
    /// <returns>O valor da firma, em moeda.</returns>
    /// <example>
    /// <code>
    /// var ev = Acoes.ValorDaFirma(1000m, 400m, 100m); // 1300
    /// </code>
    /// </example>
    public static decimal ValorDaFirma(decimal valorDeMercado, decimal dividaBruta, decimal caixaEEquivalentes) =>
        valorDeMercado + dividaBruta - caixaEEquivalentes;

    /// <summary>Calcula o múltiplo valor da firma sobre EBITDA (EV/EBITDA).</summary>
    /// <remarks>
    /// EV/EBITDA = valor da firma / EBITDA. Indica quantos anos de geração operacional de caixa o
    /// negócio vale; ao contrário do P/L, não depende da estrutura de capital. O valor da firma vem
    /// de <see cref="ValorDaFirma"/>, na data da análise, e o EBITDA, de <see cref="Contabil.EBITDA"/>,
    /// em geral dos últimos 12 meses.
    /// </remarks>
    /// <param name="valorDaFirma">Valor da firma (EV), em moeda.</param>
    /// <param name="ebitda">EBITDA do período, em moeda.</param>
    /// <returns>Múltiplo EV/EBITDA, em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="ebitda"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var multiplo = Acoes.ValorDaFirmaSobreEBITDA(1300m, 260m); // 5
    /// </code>
    /// </example>
    public static decimal ValorDaFirmaSobreEBITDA(decimal valorDaFirma, decimal ebitda) =>
        Razao(valorDaFirma, ebitda, nameof(ebitda));

    #endregion

    #region Dividendos

    /// <summary>Calcula o dividendo por ação.</summary>
    /// <remarks>Dividendo por ação = dividendos totais / número de ações.</remarks>
    /// <param name="dividendos">Dividendos totais distribuídos, em moeda.</param>
    /// <param name="numeroAcoes">Número de ações, em unidades.</param>
    /// <returns>Dividendo por ação, em moeda por ação.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="numeroAcoes"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var dpa = Acoes.DividendoPorAcao(500m, 100m); // 5
    /// </code>
    /// </example>
    public static decimal DividendoPorAcao(decimal dividendos, decimal numeroAcoes) =>
        Razao(dividendos, numeroAcoes, nameof(numeroAcoes));

    /// <summary>Calcula o dividend yield.</summary>
    /// <remarks>Dividend yield = dividendos por ação / preço da ação. Resultado em fração do preço (0,05 = 5%).</remarks>
    /// <param name="dividendosPorAcao">Dividendos por ação no período, em moeda por ação.</param>
    /// <param name="precoAcao">Preço da ação, em moeda.</param>
    /// <returns>Dividend yield, em fração (0,05 = 5%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="precoAcao"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var dy = Acoes.DividendYield(2m, 40m); // 0,05
    /// </code>
    /// </example>
    public static decimal DividendYield(decimal dividendosPorAcao, decimal precoAcao) =>
        Razao(dividendosPorAcao, precoAcao, nameof(precoAcao));

    /// <summary>Calcula o payout (parcela do lucro distribuída como dividendos).</summary>
    /// <remarks>Payout = dividendos / lucro líquido. Complementar ao índice de retenção.</remarks>
    /// <param name="dividendos">Dividendos distribuídos, em moeda.</param>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <returns>Payout, em fração do lucro (0,30 = 30%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="lucroLiquido"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var payout = Acoes.Payout(30m, 100m); // 0,30
    /// </code>
    /// </example>
    public static decimal Payout(decimal dividendos, decimal lucroLiquido) =>
        Razao(dividendos, lucroLiquido, nameof(lucroLiquido));

    /// <summary>Calcula o índice de retenção de lucros.</summary>
    /// <remarks>Índice de retenção = (lucro líquido − dividendos) / lucro líquido = 1 − payout.</remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="dividendos">Dividendos distribuídos, em moeda.</param>
    /// <returns>Índice de retenção, em fração do lucro (0,70 = 70%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="lucroLiquido"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var retencao = Acoes.IndiceRetencao(100m, 30m); // 0,70
    /// </code>
    /// </example>
    public static decimal IndiceRetencao(decimal lucroLiquido, decimal dividendos) =>
        Razao(lucroLiquido - dividendos, lucroLiquido, nameof(lucroLiquido));

    /// <summary>Calcula a cobertura de dividendos.</summary>
    /// <remarks>Cobertura = LPA / dividendo por ação (inverso do payout). Indica quantas vezes o lucro cobre o dividendo pago.</remarks>
    /// <param name="lpa">Lucro por ação, em moeda por ação.</param>
    /// <param name="dividendoPorAcao">Dividendo por ação, em moeda por ação.</param>
    /// <returns>Cobertura de dividendos, em vezes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="dividendoPorAcao"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var cobertura = Acoes.CoberturaDividendos(6m, 2m); // 3
    /// </code>
    /// </example>
    public static decimal CoberturaDividendos(decimal lpa, decimal dividendoPorAcao) =>
        Razao(lpa, dividendoPorAcao, nameof(dividendoPorAcao));

    #endregion

    #region Retornos

    /// <summary>Calcula o ganho de capital percentual de uma ação.</summary>
    /// <remarks>Ganho de capital = (preço final − preço inicial) / preço inicial. Não inclui dividendos.</remarks>
    /// <param name="precoInicial">Preço inicial, em moeda.</param>
    /// <param name="precoFinal">Preço final, em moeda.</param>
    /// <returns>Ganho de capital, em fração (0,10 = 10%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="precoInicial"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var ganho = Acoes.GanhoCapital(100m, 110m); // 0,10
    /// </code>
    /// </example>
    public static decimal GanhoCapital(decimal precoInicial, decimal precoFinal)
    {
        Validar.DiferenteDeZero(precoInicial);
        return MatematicaFinanceira.VariacaoPercentual(precoInicial, precoFinal);
    }

    /// <summary>Calcula o retorno do período sobre o investimento inicial.</summary>
    /// <remarks>Retorno = (rendimentos + valorização) / investimento inicial.</remarks>
    /// <param name="rendimentos">Rendimentos recebidos no período (dividendos, juros), em moeda.</param>
    /// <param name="valorizacao">Valorização do ativo no período, em moeda.</param>
    /// <param name="investimentoInicial">Valor investido no início, em moeda.</param>
    /// <returns>Retorno do período, em fração (0,15 = 15%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="investimentoInicial"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var retorno = Acoes.RetornoPeriodo(5m, 10m, 100m); // 0,15
    /// </code>
    /// </example>
    public static decimal RetornoPeriodo(decimal rendimentos, decimal valorizacao, decimal investimentoInicial) =>
        Razao(rendimentos + valorizacao, investimentoInicial, nameof(investimentoInicial));

    /// <summary>Calcula o retorno total percentual de uma ação, incluindo dividendos.</summary>
    /// <remarks>Retorno total = ((preço final − preço inicial) + dividendos) / preço inicial.</remarks>
    /// <param name="precoInicial">Preço inicial, em moeda.</param>
    /// <param name="precoFinal">Preço final, em moeda.</param>
    /// <param name="dividendos">Dividendos recebidos no período, em moeda por ação.</param>
    /// <returns>Retorno total, em fração (0,15 = 15%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="precoInicial"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var retorno = Acoes.RetornoTotal(100m, 110m, 5m); // 0,15
    /// </code>
    /// </example>
    public static decimal RetornoTotal(decimal precoInicial, decimal precoFinal, decimal dividendos) =>
        Razao((precoFinal - precoInicial) + dividendos, precoInicial, nameof(precoInicial));

    /// <summary>Calcula o retorno total de uma ação em valor monetário, incluindo dividendos.</summary>
    /// <remarks>Retorno total em valor = (preço final − preço inicial) + dividendos.</remarks>
    /// <param name="precoInicial">Preço inicial, em moeda.</param>
    /// <param name="precoFinal">Preço final, em moeda.</param>
    /// <param name="dividendos">Dividendos recebidos no período, em moeda por ação.</param>
    /// <returns>Retorno total, em moeda por ação.</returns>
    /// <example>
    /// <code>
    /// var retorno = Acoes.RetornoTotalEmValor(100m, 110m, 5m); // 15
    /// </code>
    /// </example>
    public static decimal RetornoTotalEmValor(decimal precoInicial, decimal precoFinal, decimal dividendos) =>
        (precoFinal - precoInicial) + dividendos;

    /// <summary>Calcula o retorno total somando seus componentes: dividend yield e ganho de capital.</summary>
    /// <remarks>Retorno total = dividend yield + ganho de capital (ambos sobre o preço inicial).</remarks>
    /// <param name="dividendYield">Dividend yield do período, em fração (0,05 = 5%).</param>
    /// <param name="ganhoCapital">Ganho de capital do período, em fração (0,10 = 10%).</param>
    /// <returns>Retorno total, em fração (0,15 = 15%).</returns>
    /// <example>
    /// <code>
    /// var retorno = Acoes.RetornoTotalPorComponentes(0.05m, 0.10m); // 0,15
    /// </code>
    /// </example>
    public static decimal RetornoTotalPorComponentes(decimal dividendYield, decimal ganhoCapital) => dividendYield + ganhoCapital;

    #endregion

    #region Modelos de avaliação

    /// <summary>Calcula a taxa de retorno exigida pelo CAPM (Capital Asset Pricing Model).</summary>
    /// <remarks>
    /// CAPM = taxa livre de risco + beta × (retorno de mercado − taxa livre de risco). O termo entre
    /// parênteses é o prêmio de risco de mercado. Não há validação: as três entradas aceitam qualquer valor.
    /// </remarks>
    /// <param name="taxaLivreRisco">Taxa livre de risco, em fração (0,04 = 4%).</param>
    /// <param name="beta">Beta do ativo, adimensional.</param>
    /// <param name="retornoMercado">Retorno esperado do mercado, em fração (0,10 = 10%).</param>
    /// <returns>Retorno exigido do ativo, em fração (0,10 = 10%).</returns>
    /// <example>
    /// <code>
    /// var retorno = Acoes.CAPM(0.04m, 1.5m, 0.08m); // 0,10
    /// </code>
    /// </example>
    public static decimal CAPM(decimal taxaLivreRisco, decimal beta, decimal retornoMercado) =>
        taxaLivreRisco + beta * (retornoMercado - taxaLivreRisco);

    /// <summary>Calcula o beta de um ativo a partir das séries de retornos do ativo e do mercado.</summary>
    /// <remarks>
    /// <c>β = cov(ativo, mercado) / var(mercado)</c>, com os retornos dos mesmos períodos. É a
    /// inclinação da regressão linear dos retornos do ativo sobre os do mercado, como a função
    /// INCLINAÇÃO do Excel. Os denominadores n − 1 da covariância e da variância se cancelam. O
    /// resultado alimenta o <see cref="CAPM"/>. No Brasil, o Ibovespa costuma ser o mercado de referência.
    /// </remarks>
    /// <param name="retornosAtivo">Retornos do ativo em cada período, em fração. Precisa ter pelo menos dois valores.</param>
    /// <param name="retornosMercado">Retornos do mercado nos mesmos períodos, em fração, com o mesmo tamanho de <paramref name="retornosAtivo"/>.</param>
    /// <returns>O beta do ativo, adimensional.</returns>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="retornosAtivo"/> tem menos de dois valores, as séries têm tamanhos diferentes,
    /// ou os retornos do mercado são todos iguais (variância zero; parâmetro <c>retornosMercado</c>).
    /// </exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // O ativo sobe e cai o dobro do mercado
    /// var beta = Acoes.Beta(new[] { 0.02m, -0.04m, 0.06m }, new[] { 0.01m, -0.02m, 0.03m }); // 2
    /// </code>
    /// </example>
    public static decimal Beta(ReadOnlySpan<decimal> retornosAtivo, ReadOnlySpan<decimal> retornosMercado)
    {
        try
        {
            var (covariancia, _, variancia) = MercadoFinanceiro.SomasDosDesvios(retornosAtivo, retornosMercado, nameof(retornosAtivo), nameof(retornosMercado));
            Validar.Argumento(variancia != 0, nameof(retornosMercado),
                $"Os '{nameof(retornosMercado)}' são todos iguais: sem variância, o beta não existe.");
            return covariancia / variancia;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula o preço justo de uma ação pelo modelo de crescimento constante de Gordon.</summary>
    /// <remarks>
    /// Preço = dividendo do próximo período / (taxa de retorno exigida − taxa de crescimento). É o valor
    /// presente de uma perpetuidade crescente: só converge se a taxa exigida superar o crescimento.
    /// </remarks>
    /// <param name="dividendoProximoPeriodo">Dividendo esperado no próximo período, em moeda por ação.</param>
    /// <param name="taxaRetornoExigida">Taxa de retorno exigida por período, em fração (0,10 = 10%).</param>
    /// <param name="taxaCrescimento">Taxa de crescimento perpétuo do dividendo por período, em fração (0,04 = 4%).</param>
    /// <returns>Preço justo da ação, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaCrescimento"/> é menor ou igual a −100% (−1), ou
    /// <paramref name="taxaRetornoExigida"/> é menor ou igual a <paramref name="taxaCrescimento"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// var preco = Acoes.ModeloGordon(6m, 0.10m, 0.04m); // 100
    /// </code>
    /// </example>
    public static decimal ModeloGordon(decimal dividendoProximoPeriodo, decimal taxaRetornoExigida, decimal taxaCrescimento)
    {
        Validar.TaxaComposta(taxaCrescimento);
        MatematicaFinanceira.ValidarConvergencia(taxaRetornoExigida, taxaCrescimento, nameof(taxaRetornoExigida));
        return MatematicaFinanceira.ValorPresentePerpetuidadeCrescente(dividendoProximoPeriodo, taxaRetornoExigida, taxaCrescimento);
    }

    /// <summary>Calcula a taxa de crescimento sustentável dos lucros.</summary>
    /// <remarks>Taxa de crescimento sustentável = índice de retenção × ROE (retorno sobre o patrimônio líquido).</remarks>
    /// <param name="indiceRetencao">Índice de retenção de lucros, em fração (0,60 = 60%).</param>
    /// <param name="roe">Retorno sobre o patrimônio líquido, em fração (0,20 = 20%).</param>
    /// <returns>Taxa de crescimento sustentável, em fração por período (0,12 = 12%).</returns>
    /// <example>
    /// <code>
    /// var g = Acoes.TaxaCrescimentoSustentavel(0.60m, 0.20m); // 0,12
    /// </code>
    /// </example>
    public static decimal TaxaCrescimentoSustentavel(decimal indiceRetencao, decimal roe) => indiceRetencao * roe;

    /// <summary>Calcula a taxa de retorno exigida a partir do dividend yield e do crescimento (inverso do modelo de Gordon).</summary>
    /// <remarks>Taxa de retorno exigida = dividend yield + taxa de crescimento.</remarks>
    /// <param name="dividendYield">Dividend yield esperado, em fração (0,06 = 6%).</param>
    /// <param name="taxaCrescimento">Taxa de crescimento dos dividendos, em fração (0,04 = 4%).</param>
    /// <returns>Taxa de retorno exigida, em fração (0,10 = 10%).</returns>
    /// <example>
    /// <code>
    /// var taxa = Acoes.TaxaRetornoExigida(0.06m, 0.04m); // 0,10
    /// </code>
    /// </example>
    public static decimal TaxaRetornoExigida(decimal dividendYield, decimal taxaCrescimento) => dividendYield + taxaCrescimento;

    #endregion
}
