using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Demonstração do resultado, equação patrimonial e depreciação.
/// </summary>
/// <remarks>
/// Valores em moeda (a mesma em todos os argumentos). As fórmulas da equação patrimonial e da
/// demonstração do resultado não validam o sinal: patrimônio, lucro e resultado negativos são
/// legítimos (prejuízo, passivo a descoberto).
/// </remarks>
public static partial class Contabil
{
    #region Equação patrimonial

    /// <summary>Calcula o ativo total pela equação patrimonial.</summary>
    /// <remarks>Ativo = passivo + patrimônio líquido.</remarks>
    /// <param name="passivo">Passivo total (exigível), em moeda.</param>
    /// <param name="patrimonioLiquido">Patrimônio líquido, em moeda.</param>
    /// <returns>Ativo total, em moeda.</returns>
    /// <example>
    /// <code>
    /// var ativo = Contabil.AtivoTotal(600m, 400m); // 1000
    /// </code>
    /// </example>
    public static decimal AtivoTotal(decimal passivo, decimal patrimonioLiquido) => passivo + patrimonioLiquido;

    /// <summary>Calcula o passivo total pela equação patrimonial.</summary>
    /// <remarks>Passivo = ativo − patrimônio líquido.</remarks>
    /// <param name="ativo">Ativo total, em moeda.</param>
    /// <param name="patrimonioLiquido">Patrimônio líquido, em moeda.</param>
    /// <returns>Passivo total, em moeda.</returns>
    /// <example>
    /// <code>
    /// var passivo = Contabil.PassivoTotal(1000m, 400m); // 600
    /// </code>
    /// </example>
    public static decimal PassivoTotal(decimal ativo, decimal patrimonioLiquido) => ativo - patrimonioLiquido;

    /// <summary>Calcula o patrimônio líquido pela equação patrimonial.</summary>
    /// <remarks>Patrimônio líquido = ativo − passivo. Resultado negativo indica passivo a descoberto.</remarks>
    /// <param name="ativo">Ativo total, em moeda.</param>
    /// <param name="passivo">Passivo total (exigível), em moeda.</param>
    /// <returns>Patrimônio líquido, em moeda.</returns>
    /// <example>
    /// <code>
    /// var pl = Contabil.PatrimonioLiquido(1000m, 600m); // 400
    /// </code>
    /// </example>
    public static decimal PatrimonioLiquido(decimal ativo, decimal passivo) => ativo - passivo;

    #endregion

    #region Demonstração do resultado

    /// <summary>Calcula a receita líquida de vendas.</summary>
    /// <remarks>
    /// Receita líquida = receita bruta − devoluções e abatimentos − tributos sobre vendas (Lei 6.404/1976,
    /// art. 187, I). Quais tributos entram fica com quem chama. Na reforma tributária (EC 132/2023 e
    /// LC 214/2025): em 2026, CBS e IBS de teste, compensáveis com PIS e Cofins; a partir de 2027, CBS e
    /// Imposto Seletivo no lugar de PIS e Cofins; ICMS e ISS reduzidos de 2029 a 2032 e extintos em 2033,
    /// com o IBS no lugar (ADCT, arts. 125 a 129). IBS e CBS não integram a própria base (LC 214, art. 12,
    /// § 2º, I), e o CPC 47, item 47, exclui do preço da transação as quantias cobradas em nome de
    /// terceiros: se a receita bruta já vier sem eles, não os deduza de novo.
    /// </remarks>
    /// <param name="receitaBruta">Receita bruta de vendas, em moeda.</param>
    /// <param name="devolucoesEAbatimentos">Devoluções e abatimentos, em moeda.</param>
    /// <param name="tributosSobreVendas">Tributos incidentes sobre as vendas, em moeda (por exemplo, ICMS, ISS, PIS, Cofins, CBS, IBS e Imposto Seletivo, conforme o ano). Padrão 0.</param>
    /// <returns>Receita líquida, em moeda.</returns>
    /// <example>
    /// <code>
    /// var receita = Contabil.ReceitaLiquida(1000m, 50m, tributosSobreVendas: 200m); // 750
    /// </code>
    /// </example>
    public static decimal ReceitaLiquida(decimal receitaBruta, decimal devolucoesEAbatimentos, decimal tributosSobreVendas = 0) =>
        receitaBruta - devolucoesEAbatimentos - tributosSobreVendas;

    /// <summary>Calcula o lucro bruto.</summary>
    /// <remarks>Lucro bruto = receita líquida − custo das mercadorias vendidas (CMV).</remarks>
    /// <param name="receitaLiquida">Receita líquida, em moeda.</param>
    /// <param name="custoMercadoriasVendidas">Custo das mercadorias vendidas (ou dos produtos/serviços), em moeda.</param>
    /// <returns>Lucro bruto, em moeda.</returns>
    /// <example>
    /// <code>
    /// var lucroBruto = Contabil.LucroBruto(750m, 450m); // 300
    /// </code>
    /// </example>
    public static decimal LucroBruto(decimal receitaLiquida, decimal custoMercadoriasVendidas) =>
        receitaLiquida - custoMercadoriasVendidas;

    /// <summary>Calcula o lucro operacional.</summary>
    /// <remarks>Lucro operacional = lucro bruto − despesas operacionais.</remarks>
    /// <param name="lucroBruto">Lucro bruto, em moeda.</param>
    /// <param name="despesasOperacionais">Despesas operacionais, em moeda.</param>
    /// <returns>Lucro operacional, em moeda.</returns>
    /// <example>
    /// <code>
    /// var lucroOperacional = Contabil.LucroOperacional(300m, 120m); // 180
    /// </code>
    /// </example>
    public static decimal LucroOperacional(decimal lucroBruto, decimal despesasOperacionais) =>
        lucroBruto - despesasOperacionais;

    /// <summary>Calcula o lucro líquido a partir do lucro bruto e das deduções.</summary>
    /// <remarks>Lucro líquido = lucro bruto − despesas operacionais − tributos − despesas financeiras.</remarks>
    /// <param name="lucroBruto">Lucro bruto, em moeda.</param>
    /// <param name="despesasOperacionais">Despesas operacionais, em moeda.</param>
    /// <param name="tributos">Tributos sobre o lucro, em moeda.</param>
    /// <param name="despesasFinanceiras">Despesas financeiras, em moeda.</param>
    /// <returns>Lucro líquido, em moeda (negativo indica prejuízo).</returns>
    /// <example>
    /// <code>
    /// var lucroLiquido = Contabil.LucroLiquido(300m, 120m, 30m, 20m); // 130
    /// </code>
    /// </example>
    public static decimal LucroLiquido(decimal lucroBruto, decimal despesasOperacionais, decimal tributos, decimal despesasFinanceiras) =>
        lucroBruto - despesasOperacionais - tributos - despesasFinanceiras;

    /// <summary>Calcula o EBIT (lucro antes dos juros e do imposto de renda).</summary>
    /// <remarks>EBIT = receita − despesas operacionais.</remarks>
    /// <param name="receita">Receita considerada, em moeda.</param>
    /// <param name="despesasOperacionais">Despesas operacionais (incluindo custos), em moeda.</param>
    /// <returns>EBIT, em moeda.</returns>
    /// <example>
    /// <code>
    /// var ebit = Contabil.EBIT(1000m, 800m); // 200
    /// </code>
    /// </example>
    public static decimal EBIT(decimal receita, decimal despesasOperacionais) => receita - despesasOperacionais;

    /// <summary>Calcula o EBITDA (lucro antes de juros, impostos, depreciação e amortização).</summary>
    /// <remarks>
    /// <para>
    /// EBITDA = EBIT + depreciação + amortização. Até 31/12/2026, a Res. CVM 156/2022, art. 3º, I,
    /// define o LAJIDA divulgado pelas companhias abertas como "resultado líquido do período, acrescido
    /// dos tributos sobre o lucro, das despesas financeiras líquidas das receitas financeiras e das
    /// depreciações, amortizações e exaustões", sem excluir itens não recorrentes. Dá o mesmo valor quando
    /// o EBIT é o LAJIR do art. 3º, II, e a exaustão vai junto da depreciação. Ajustes só no valor
    /// "ajustado" (arts. 4º e 5º).
    /// </para>
    /// <para>
    /// A Res. CVM 237/2025 revoga a 156 em 01/01/2027, para exercícios iniciados a partir dessa data, e
    /// torna obrigatório o CPC 51 (IFRS 18). Daí em diante nenhuma norma da CVM fixa a fórmula. O CPC 51,
    /// item 118(b), trata o "lucro ou prejuízo operacional antes de depreciação, amortização e reduções ao
    /// valor recuperável" como subtotal que não é medida de desempenho definida pela administração; ele
    /// parte do lucro operacional do CPC 51 (item 70) e soma também as reduções ao valor recuperável, então
    /// pode diferir desta função. Um EBITDA calculado de outro jeito e usado em comunicados públicos é
    /// medida de desempenho definida pela administração, divulgada numa única nota explicativa (itens
    /// 117, 119 e 122). A Res. CVM 80/2022, formulário de referência, item 2.5, continua pedindo o valor
    /// do Lajida divulgado, a conciliação com as demonstrações auditadas e o motivo de usá-lo.
    /// </para>
    /// </remarks>
    /// <param name="ebit">EBIT, em moeda.</param>
    /// <param name="depreciacao">Depreciação do período, em moeda; inclua a exaustão, se houver.</param>
    /// <param name="amortizacao">Amortização do período, em moeda.</param>
    /// <returns>EBITDA, em moeda.</returns>
    /// <example>
    /// <code>
    /// var ebitda = Contabil.EBITDA(200m, 50m, 10m); // 260
    /// </code>
    /// </example>
    public static decimal EBITDA(decimal ebit, decimal depreciacao, decimal amortizacao) => ebit + depreciacao + amortizacao;

    /// <summary>Calcula a margem de contribuição unitária.</summary>
    /// <remarks>Margem de contribuição unitária = preço de venda unitário − custo variável unitário.</remarks>
    /// <param name="precoVendaUnitario">Preço de venda por unidade, em moeda.</param>
    /// <param name="custoVariavelUnitario">Custo variável por unidade, em moeda.</param>
    /// <returns>Margem de contribuição por unidade, em moeda.</returns>
    /// <example>
    /// <code>
    /// var margem = Contabil.MargemContribuicaoUnitaria(50m, 30m); // 20
    /// </code>
    /// </example>
    public static decimal MargemContribuicaoUnitaria(decimal precoVendaUnitario, decimal custoVariavelUnitario) =>
        precoVendaUnitario - custoVariavelUnitario;

    #endregion

    #region Depreciação

    /// <summary>Calcula o valor contábil líquido de um bem.</summary>
    /// <remarks>Valor contábil = custo de aquisição − depreciação acumulada.</remarks>
    /// <param name="custoAquisicao">Custo de aquisição do bem, em moeda.</param>
    /// <param name="depreciacaoAcumulada">Depreciação acumulada até a data, em moeda.</param>
    /// <returns>Valor contábil, em moeda.</returns>
    /// <example>
    /// <code>
    /// var valor = Contabil.ValorContabil(10000m, 2500m); // 7500
    /// </code>
    /// </example>
    public static decimal ValorContabil(decimal custoAquisicao, decimal depreciacaoAcumulada) =>
        custoAquisicao - depreciacaoAcumulada;

    /// <summary>Calcula a depreciação linear por período.</summary>
    /// <remarks>
    /// Depreciação por período = (custo de aquisição − valor residual) / vida útil. A cota é constante em
    /// todos os períodos; a vida útil e a cota usam a mesma unidade de tempo (por exemplo, anos).
    /// </remarks>
    /// <param name="custoAquisicao">Custo de aquisição do bem, em moeda.</param>
    /// <param name="valorResidual">Valor residual esperado ao fim da vida útil, em moeda.</param>
    /// <param name="vidaUtil">Vida útil do bem, em períodos (por exemplo, anos).</param>
    /// <returns>Depreciação por período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="vidaUtil"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var cota = Contabil.DepreciacaoLinear(10000m, 2000m, 8m); // 1000
    /// </code>
    /// </example>
    public static decimal DepreciacaoLinear(decimal custoAquisicao, decimal valorResidual, decimal vidaUtil)
    {
        Validar.MaiorQueZero(vidaUtil);
        return (custoAquisicao - valorResidual) / vidaUtil;
    }

    /// <summary>Calcula a depreciação do período pelo método do saldo decrescente.</summary>
    /// <remarks>
    /// Depreciação = taxa de depreciação × valor contábil no início do período. A cota diminui a cada
    /// período porque a base é o saldo contábil remanescente. Não valida os argumentos.
    /// </remarks>
    /// <param name="taxaDepreciacao">Taxa de depreciação por período, em fração (0,20 = 20%).</param>
    /// <param name="valorContabilInicioPeriodo">Valor contábil do bem no início do período, em moeda.</param>
    /// <returns>Depreciação do período, em moeda.</returns>
    /// <example>
    /// <code>
    /// var cota = Contabil.DepreciacaoSaldoDecrescente(0.20m, 10000m); // 2000
    /// </code>
    /// </example>
    public static decimal DepreciacaoSaldoDecrescente(decimal taxaDepreciacao, decimal valorContabilInicioPeriodo) =>
        taxaDepreciacao * valorContabilInicioPeriodo;

    /// <summary>Calcula a depreciação do período pelo método da soma dos dígitos dos anos.</summary>
    /// <remarks>
    /// Depreciação = (custo − residual) × (vida útil − período + 1) × 2 / (vida útil × (vida útil + 1)).
    /// A cota cai em linha reta a cada período e a soma das cotas da vida útil dá custo − residual.
    /// Equivale à função SDA do Excel.
    /// </remarks>
    /// <param name="custoAquisicao">Custo de aquisição do bem, em moeda.</param>
    /// <param name="valorResidual">Valor residual esperado ao fim da vida útil, em moeda.</param>
    /// <param name="vidaUtil">Vida útil do bem, em períodos (por exemplo, anos); precisa ser maior que zero.</param>
    /// <param name="periodo">Período da cota, na mesma unidade da vida útil; maior que zero e no máximo a vida útil.</param>
    /// <returns>Depreciação do período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="vidaUtil"/> ou <paramref name="periodo"/> é menor ou igual a zero, ou
    /// <paramref name="periodo"/> é maior que <paramref name="vidaUtil"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// // Exemplo da função SDA do Excel: custo 30.000, residual 7.500, 10 anos
    /// var primeiroAno = Math.Round(Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 1m), 2); // 4090,91
    /// var decimoAno = Math.Round(Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 10m), 2); // 409,09
    /// </code>
    /// </example>
    public static decimal DepreciacaoSomaDosDigitos(decimal custoAquisicao, decimal valorResidual, decimal vidaUtil, decimal periodo)
    {
        Validar.MaiorQueZero(vidaUtil);
        Validar.MaiorQueZero(periodo);
        ValidarPeriodoNaVidaUtil(periodo, vidaUtil);
        return (custoAquisicao - valorResidual) * (vidaUtil - periodo + 1) * 2 / (vidaUtil * (vidaUtil + 1));
    }

    /// <summary>Calcula a depreciação do período pelo saldo decrescente com fator sobre a taxa linear (saldo duplo, por padrão).</summary>
    /// <remarks>
    /// Depreciação = mín(valor contábil × fator / vida útil, valor contábil − residual), sem passar de zero,
    /// com o valor contábil no início do período = custo × (1 − fator / vida útil)^(período − 1). A cota
    /// para quando o valor contábil chega ao residual. Com fator / vida útil de 1 ou mais, o bem se
    /// deprecia todo no primeiro período. Equivale à função BDD do Excel. Para trocar para o método
    /// linear quando ele der cota maior, use <see cref="DepreciacaoSaldoDecrescenteComTrocaParaLinear"/>.
    /// </remarks>
    /// <param name="custoAquisicao">Custo de aquisição do bem, em moeda; não pode ser negativo.</param>
    /// <param name="valorResidual">Valor residual, em moeda; de zero ao custo de aquisição.</param>
    /// <param name="vidaUtil">Vida útil do bem, em períodos; precisa ser maior que zero.</param>
    /// <param name="periodo">Período da cota, de 1 à vida útil.</param>
    /// <param name="fator">Fator sobre a taxa linear; precisa ser maior que zero. Padrão 2 (saldo duplo).</param>
    /// <returns>Depreciação do período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="custoAquisicao"/> ou <paramref name="valorResidual"/> é negativo,
    /// <paramref name="vidaUtil"/> ou <paramref name="fator"/> é menor ou igual a zero, ou
    /// <paramref name="periodo"/> é menor que 1 ou maior que <paramref name="vidaUtil"/>.
    /// </exception>
    /// <exception cref="System.ArgumentException"><paramref name="valorResidual"/> é maior que <paramref name="custoAquisicao"/>.</exception>
    /// <example>
    /// <code>
    /// // Exemplos da função BDD do Excel: custo 2.400, residual 300, 10 anos
    /// var primeiroAno = Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 1); // 480
    /// var segundoAno = Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 2, 1.5m); // 306
    /// var decimoAno = Math.Round(Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 10), 2); // 22,12
    /// </code>
    /// </example>
    public static decimal DepreciacaoSaldoDecrescenteDuplo(decimal custoAquisicao, decimal valorResidual, decimal vidaUtil, int periodo, decimal fator = 2)
    {
        ValidarSaldoDecrescente(custoAquisicao, valorResidual, vidaUtil, fator);
        if (periodo < 1)
            throw new ArgumentOutOfRangeException(nameof(periodo), periodo, $"O '{nameof(periodo)}' precisa ser pelo menos 1.");
        ValidarPeriodoNaVidaUtil(periodo, vidaUtil);
        return CotaSaldoDecrescente(custoAquisicao, valorResidual, fator / vidaUtil, periodo);
    }

    /// <summary>
    /// Calcula a depreciação do período pelo saldo decrescente, trocando para o método linear quando
    /// ele der cota maior.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Em cada período, compara a cota do saldo decrescente (<see cref="DepreciacaoSaldoDecrescenteDuplo"/>)
    /// com a linear sobre o que falta depreciar: (valor contábil − residual) / (vida útil − período + 1).
    /// No primeiro período em que a linear for maior, passa a usá-la até o fim, com a mesma cota. A soma
    /// das cotas da vida útil dá custo − residual.
    /// </para>
    /// <para>
    /// Equivale à função BDV do Excel com períodos inteiros e troca ligada:
    /// <c>BDV(custo; residual; vida; período − 1; período; fator; FALSO)</c>. Para a depreciação de um
    /// intervalo de períodos, some as cotas. Períodos fracionários do BDV não estão cobertos.
    /// </para>
    /// </remarks>
    /// <param name="custoAquisicao">Custo de aquisição do bem, em moeda; não pode ser negativo.</param>
    /// <param name="valorResidual">Valor residual, em moeda; de zero ao custo de aquisição.</param>
    /// <param name="vidaUtil">Vida útil do bem, em períodos inteiros; precisa ser maior que zero.</param>
    /// <param name="periodo">Período da cota, de 1 à vida útil.</param>
    /// <param name="fator">Fator sobre a taxa linear; precisa ser maior que zero. Padrão 2 (saldo duplo).</param>
    /// <returns>Depreciação do período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="custoAquisicao"/> ou <paramref name="valorResidual"/> é negativo,
    /// <paramref name="vidaUtil"/> ou <paramref name="fator"/> é menor ou igual a zero, ou
    /// <paramref name="periodo"/> é menor que 1 ou maior que <paramref name="vidaUtil"/>.
    /// </exception>
    /// <exception cref="System.ArgumentException"><paramref name="valorResidual"/> é maior que <paramref name="custoAquisicao"/>.</exception>
    /// <example>
    /// <code>
    /// // Custo 2.400, sem residual, 10 anos: a troca para o linear acontece no 7º ano (629,1456 / 4)
    /// var setimoAno = Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 0m, 10, 7); // 157,2864
    /// </code>
    /// </example>
    public static decimal DepreciacaoSaldoDecrescenteComTrocaParaLinear(decimal custoAquisicao, decimal valorResidual, int vidaUtil, int periodo, decimal fator = 2)
    {
        ValidarSaldoDecrescente(custoAquisicao, valorResidual, vidaUtil, fator);
        if (periodo < 1)
            throw new ArgumentOutOfRangeException(nameof(periodo), periodo, $"O '{nameof(periodo)}' precisa ser pelo menos 1.");
        ValidarPeriodoNaVidaUtil(periodo, vidaUtil);

        var taxa = fator / vidaUtil;
        // Com taxa de 100% ou mais, o bem se deprecia todo no 1º período e a linear nunca passa a frente.
        if (taxa >= 1)
            return CotaSaldoDecrescente(custoAquisicao, valorResidual, taxa, periodo);

        // A linear passa a frente no período k quando (VC − residual) / (vida − k + 1) > VC × taxa, com
        // VC = custo × (1 − taxa)^(k − 1), isto é, quando VC × (1 − taxa × (vida − k + 1)) > residual.
        // O lado esquerdo cresce com k enquanto é positivo, então a troca é a primeira k em que vale, e
        // dá para achá-la por bisseção, sem percorrer a vida útil.
        bool Trocou(int k) =>
            custoAquisicao * MatematicaDecimal.PotenciaInteira(1 - taxa, k - 1) * (1 - taxa * (vidaUtil - k + 1)) > valorResidual;

        if (!Trocou(periodo))
            return CotaSaldoDecrescente(custoAquisicao, valorResidual, taxa, periodo);

        int baixo = 1, alto = periodo;
        while (baixo < alto)
        {
            var meio = baixo + (alto - baixo) / 2;
            if (Trocou(meio))
                alto = meio;
            else
                baixo = meio + 1;
        }
        var valorContabilNaTroca = custoAquisicao * MatematicaDecimal.PotenciaInteira(1 - taxa, baixo - 1);
        return (valorContabilNaTroca - valorResidual) / (vidaUtil - baixo + 1);
    }

    // Cota do saldo decrescente, como o BDD do Excel: valor contábil no início do período menos o maior
    // entre o do fim e o residual. Com taxa de 100% ou mais, só o 1º período tem cota.
    private static decimal CotaSaldoDecrescente(decimal custoAquisicao, decimal valorResidual, decimal taxa, int periodo)
    {
        decimal inicio, fim;
        if (taxa >= 1)
        {
            inicio = periodo == 1 ? custoAquisicao : 0;
            fim = 0;
        }
        else
        {
            inicio = custoAquisicao * MatematicaDecimal.PotenciaInteira(1 - taxa, periodo - 1);
            fim = inicio * (1 - taxa);
        }
        return Math.Max(0, inicio - Math.Max(fim, valorResidual));
    }

    private static void ValidarSaldoDecrescente(decimal custoAquisicao, decimal valorResidual, decimal vidaUtil, decimal fator)
    {
        Validar.NaoNegativo(custoAquisicao);
        Validar.NaoNegativo(valorResidual);
        Validar.MaiorQueZero(vidaUtil);
        Validar.MaiorQueZero(fator);
        Validar.Argumento(valorResidual <= custoAquisicao, nameof(valorResidual),
            $"O '{nameof(valorResidual)}' não pode ser maior que o '{nameof(custoAquisicao)}'.");
    }

    private static void ValidarPeriodoNaVidaUtil(decimal periodo, decimal vidaUtil)
    {
        if (periodo > vidaUtil)
            throw new ArgumentOutOfRangeException(nameof(periodo), periodo, $"O '{nameof(periodo)}' não pode ser maior que a '{nameof(vidaUtil)}'.");
    }

    /// <summary>Taxa anual de depreciação linear de uma vida útil em anos: <c>1 / vida útil</c>.</summary>
    /// <remarks>Taxa anual = 1 / vida útil em anos. Por exemplo, 10 anos de vida útil correspondem a 0,10 (10% ao ano).</remarks>
    /// <param name="vidaUtilEmAnos">Vida útil do bem, em anos.</param>
    /// <returns>Taxa anual de depreciação, em fração (0,10 = 10% ao ano).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="vidaUtilEmAnos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var taxa = Contabil.TaxaDepreciacaoAnual(10m); // 0,1
    /// </code>
    /// </example>
    public static decimal TaxaDepreciacaoAnual(decimal vidaUtilEmAnos)
    {
        Validar.MaiorQueZero(vidaUtilEmAnos);
        return 1 / vidaUtilEmAnos;
    }

    /// <summary>Vida útil em anos de uma taxa anual de depreciação linear: <c>1 / taxa</c>.</summary>
    /// <remarks>Vida útil em anos = 1 / taxa anual de depreciação. Inverso de <see cref="TaxaDepreciacaoAnual(decimal)"/>.</remarks>
    /// <param name="taxaDepreciacaoAnual">Taxa anual de depreciação, em fração (0,20 = 20% ao ano).</param>
    /// <returns>Vida útil, em anos.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaDepreciacaoAnual"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var anos = Contabil.VidaUtilPelaTaxa(0.2m); // 5
    /// </code>
    /// </example>
    public static decimal VidaUtilPelaTaxa(decimal taxaDepreciacaoAnual)
    {
        Validar.MaiorQueZero(taxaDepreciacaoAnual);
        return 1 / taxaDepreciacaoAnual;
    }

    /// <summary>
    /// Quota de depreciação fiscal do período: <c>custo × taxa × coeficiente × meses / 12</c>, limitada
    /// ao que falta depreciar do custo.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Quota = taxa anual × custo de aquisição (RIR/2018, Decreto 9.580/2018, art. 319; IN RFB
    /// 1.700/2017, art. 123), proporcional aos meses do período (art. 319, § 1º). Em quotas mensais, o
    /// mês em que o bem é posto em funcionamento ou baixado entra inteiro (art. 319, § 2º). A quota é
    /// dedutível a partir de quando o bem é instalado, posto em serviço ou em condições de produzir, e
    /// o acumulado não pode passar do custo de aquisição (art. 317, §§ 2º e 3º). O resultado nunca é
    /// negativo nem excede <c>custo − depreciação acumulada</c>.
    /// </para>
    /// <para>
    /// A taxa anual do Anexo III da IN RFB 1.700/2017 sai de <see cref="TaxaDepreciacaoFiscal(string)"/>;
    /// para bem usado, use <see cref="VidaUtilBemUsado"/>. O coeficiente de turnos vale só para bens
    /// móveis: 1 para um turno de oito horas, 1,5 para dois turnos e 2 para três turnos (RIR/2018, art. 323;
    /// Lei 3.470/1958, art. 69; conferidos no texto oficial em 29/10/2026). Ele é parâmetro obrigatório,
    /// sem padrão, porque depende de quantos turnos o bem opera. A depreciação acelerada incentivada
    /// (por exemplo, Lei 14.871/2024) fica fora desta função; essa lei manda calculá-la antes dos
    /// coeficientes de turnos (art. 2º, § 10).
    /// </para>
    /// </remarks>
    /// <param name="custoAquisicao">Custo de aquisição do bem, em moeda.</param>
    /// <param name="taxaAnual">Taxa anual de depreciação do bem, em fração (0,10 = 10% ao ano).</param>
    /// <param name="coeficienteDeTurnos">Coeficiente de turnos de trabalho, adimensional (1 para um turno).</param>
    /// <param name="meses">Número de meses do período, em meses.</param>
    /// <param name="depreciacaoAcumulada">Depreciação já acumulada do bem, em moeda. Padrão 0.</param>
    /// <returns>Quota de depreciação do período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="custoAquisicao"/>, <paramref name="taxaAnual"/>, <paramref name="meses"/> ou
    /// <paramref name="depreciacaoAcumulada"/> é negativo, ou <paramref name="coeficienteDeTurnos"/> é menor ou igual a zero.
    /// </exception>
    /// <example>
    /// <code>
    /// var quota = Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m); // 1000
    /// var ultima = Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m, depreciacaoAcumulada: 9800m); // 200
    /// </code>
    /// </example>
    public static decimal DepreciacaoFiscal(decimal custoAquisicao, decimal taxaAnual, decimal coeficienteDeTurnos, decimal meses, decimal depreciacaoAcumulada = 0)
    {
        Validar.NaoNegativo(custoAquisicao);
        Validar.NaoNegativo(taxaAnual);
        Validar.MaiorQueZero(coeficienteDeTurnos);
        Validar.NaoNegativo(meses);
        Validar.NaoNegativo(depreciacaoAcumulada);
        var quota = custoAquisicao * taxaAnual * coeficienteDeTurnos * meses / 12;
        return Math.Max(0, Math.Min(quota, custoAquisicao - depreciacaoAcumulada));
    }

    /// <summary>Calcula a depreciação do período pelo método das unidades produzidas.</summary>
    /// <remarks>
    /// Depreciação = ((custo de aquisição − valor residual) / produção total estimada) × produção do período.
    /// A depreciação acompanha o uso do bem, e não o tempo.
    /// </remarks>
    /// <param name="custoAquisicao">Custo de aquisição do bem, em moeda.</param>
    /// <param name="valorResidual">Valor residual esperado, em moeda.</param>
    /// <param name="producaoTotalEstimada">Produção total estimada durante a vida do bem, em unidades produzidas.</param>
    /// <param name="producaoPeriodo">Produção efetiva do período, em unidades produzidas.</param>
    /// <returns>Depreciação do período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="producaoTotalEstimada"/> é menor ou igual a zero, ou <paramref name="producaoPeriodo"/> é negativa.
    /// </exception>
    /// <example>
    /// <code>
    /// var cota = Contabil.DepreciacaoUnidadesProduzidas(10000m, 2000m, 8000m, 1000m); // 1000
    /// </code>
    /// </example>
    public static decimal DepreciacaoUnidadesProduzidas(decimal custoAquisicao, decimal valorResidual, decimal producaoTotalEstimada, decimal producaoPeriodo)
    {
        Validar.MaiorQueZero(producaoTotalEstimada);
        Validar.NaoNegativo(producaoPeriodo);
        return ((custoAquisicao - valorResidual) / producaoTotalEstimada) * producaoPeriodo;
    }

    #endregion
}
