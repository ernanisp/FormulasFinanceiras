using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>Resultado da comparação entre um CDB tributado e uma LCI/LCA isenta para pessoa física.</summary>
/// <param name="AliquotaIR">Alíquota da tabela regressiva para o prazo.</param>
/// <param name="RendimentoLiquidoCdb">Rendimento do CDB no prazo, depois do IR.</param>
/// <param name="RendimentoLiquidoLci">Rendimento da LCI/LCA no prazo (isento).</param>
/// <param name="TaxaAnualCdbEquivalente">Taxa anual bruta de CDB que empata com a LCI/LCA no prazo.</param>
public readonly record struct ComparacaoCdbLci(decimal AliquotaIR, decimal RendimentoLiquidoCdb, decimal RendimentoLiquidoLci, decimal TaxaAnualCdbEquivalente);

/// <summary>Resultado da tributação de um resgate de renda fixa: IOF regressivo e IR da tabela regressiva.</summary>
/// <param name="RendimentoBruto">Valor do resgate menos o valor aplicado.</param>
/// <param name="IOF">IOF regressivo, em moeda; zero a partir do 30º dia.</param>
/// <param name="IR">IR da tabela regressiva sobre o rendimento líquido do IOF, em moeda.</param>
/// <param name="RendimentoLiquido">Rendimento bruto menos o IOF e o IR.</param>
public readonly record struct TributacaoResgate(decimal RendimentoBruto, decimal IOF, decimal IR, decimal RendimentoLiquido);

// Tributação de renda fixa para pessoa física. Fundos (Lei 14.754/2023) seguem outro motor e não
// estão aqui. Fontes em docs/PARAMETROS-REGULATORIOS.md, itens 3 e 10.
//
// Contagem dos dias: nenhuma norma do IR ou do IOF diz se o dia da aplicação ou o do resgate entra na
// conta. Vale o CTN, art. 210 (prazos da legislação tributária excluem o dia de início e incluem o de
// vencimento), a mesma convenção da IN RFB 1.585/2015, art. 4º, I. É interpretação, não regra escrita.
public static partial class RendaFixa
{
    #region Alíquotas da tabela regressiva

    /// <summary>Alíquota de IR até 180 dias: 22,5% (0,225).</summary>
    /// <remarks>Fonte: Lei 11.033/2004, art. 1º, I.</remarks>
    public const decimal AliquotaIRAte180Dias = 0.225m;

    /// <summary>Alíquota de IR de 181 a 360 dias: 20% (0,20).</summary>
    /// <remarks>Fonte: Lei 11.033/2004, art. 1º, II.</remarks>
    public const decimal AliquotaIRDe181A360Dias = 0.20m;

    /// <summary>Alíquota de IR de 361 a 720 dias: 17,5% (0,175).</summary>
    /// <remarks>Fonte: Lei 11.033/2004, art. 1º, III.</remarks>
    public const decimal AliquotaIRDe361A720Dias = 0.175m;

    /// <summary>Alíquota de IR acima de 720 dias: 15% (0,15).</summary>
    /// <remarks>Fonte: Lei 11.033/2004, art. 1º, IV.</remarks>
    public const decimal AliquotaIRAcima720Dias = 0.15m;

    #endregion

    #region Imposto de renda regressivo

    /// <summary>Obtém a alíquota da tabela regressiva de IR para um prazo em dias corridos.</summary>
    /// <remarks>
    /// Faixas: até 180 dias, 22,5%; de 181 a 360, 20%; de 361 a 720, 17,5%; acima de 720, 15%
    /// (Lei 11.033/2004, art. 1º; IN RFB 1.585/2015, art. 46). Contagem dos dias em
    /// <see cref="DiasParaIR"/>. O IOF regressivo dos resgates em menos de 30 dias está em
    /// <see cref="TributarResgate"/>.
    /// </remarks>
    /// <param name="diasCorridos">Prazo da aplicação, em dias corridos; não pode ser negativo.</param>
    /// <returns>Alíquota de IR, em fração (0,15 = 15%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="diasCorridos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// var aliquota = RendaFixa.AliquotaIRRegressivo(181);
    /// // aliquota = 0,20
    /// </code>
    /// </example>
    public static decimal AliquotaIRRegressivo(int diasCorridos)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(diasCorridos);
        return diasCorridos switch
        {
            <= 180 => AliquotaIRAte180Dias,
            <= 360 => AliquotaIRDe181A360Dias,
            <= 720 => AliquotaIRDe361A720Dias,
            _ => AliquotaIRAcima720Dias,
        };
    }

    /// <summary>Calcula o prazo da aplicação em dias corridos, para a tabela regressiva.</summary>
    /// <remarks>
    /// Fórmula: <c>dias = dataResgate − dataAplicacao</c>, em dias corridos: exclui o dia da aplicação
    /// e inclui o do resgate. A Lei 11.033/2004, a IN RFB 1.585/2015 e o RIR não escrevem a regra;
    /// ela vem do CTN, art. 210, a mesma convenção da IN 1.585, art. 4º, I. Serve também para o IOF
    /// regressivo.
    /// </remarks>
    /// <param name="dataAplicacao">Data da aplicação.</param>
    /// <param name="dataResgate">Data do resgate; não pode ser anterior à data da aplicação.</param>
    /// <returns>Número de dias corridos entre as duas datas.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="dataResgate"/> é anterior a <paramref name="dataAplicacao"/> (parâmetro <c>dataResgate</c>).</exception>
    /// <example>
    /// <code>
    /// var dias = RendaFixa.DiasParaIR(new DateOnly(2025, 1, 1), new DateOnly(2025, 6, 30));
    /// // dias = 180
    /// </code>
    /// </example>
    public static int DiasParaIR(DateOnly dataAplicacao, DateOnly dataResgate)
    {
        Validar.Argumento(dataResgate >= dataAplicacao, nameof(dataResgate), $"A '{nameof(dataResgate)}' não pode ser anterior à '{nameof(dataAplicacao)}'.");
        return dataResgate.DayNumber - dataAplicacao.DayNumber;
    }

    /// <summary>Calcula o IR sobre o rendimento pela tabela regressiva. Rendimento negativo não gera imposto.</summary>
    /// <remarks>
    /// Fórmula: <c>IR = máx(rendimentoBruto, 0) × alíquota(diasCorridos)</c>. Não desconta o IOF
    /// regressivo, que só existe antes do 30º dia; para resgates com menos de 30 dias, use
    /// <see cref="TributarResgate"/>.
    /// </remarks>
    /// <param name="rendimentoBruto">Rendimento bruto, em moeda (pode ser negativo).</param>
    /// <param name="diasCorridos">Prazo da aplicação, em dias corridos; não pode ser negativo.</param>
    /// <returns>Imposto de renda devido, em moeda; zero se o rendimento for negativo ou nulo.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="diasCorridos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// var ir = RendaFixa.ImpostoDeRendaRegressivo(1000m, 181);
    /// // ir = 200
    /// </code>
    /// </example>
    public static decimal ImpostoDeRendaRegressivo(decimal rendimentoBruto, int diasCorridos) =>
        Math.Max(rendimentoBruto, 0) * AliquotaIRRegressivo(diasCorridos);

    /// <summary>Calcula o rendimento líquido, depois do IR da tabela regressiva.</summary>
    /// <remarks>
    /// Fórmula: <c>líquido = rendimentoBruto − IR</c>. Rendimento negativo não gera imposto e sai
    /// inalterado. Não desconta o IOF regressivo (veja <see cref="TributarResgate"/>).
    /// </remarks>
    /// <param name="rendimentoBruto">Rendimento bruto, em moeda (pode ser negativo).</param>
    /// <param name="diasCorridos">Prazo da aplicação, em dias corridos; não pode ser negativo.</param>
    /// <returns>Rendimento depois do imposto, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="diasCorridos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// var liquido = RendaFixa.RendimentoLiquidoRegressivo(1000m, 181);
    /// // liquido = 800
    /// </code>
    /// </example>
    public static decimal RendimentoLiquidoRegressivo(decimal rendimentoBruto, int diasCorridos) =>
        rendimentoBruto - ImpostoDeRendaRegressivo(rendimentoBruto, diasCorridos);

    #endregion

    #region IOF regressivo

    /// <summary>Alíquota diária do IOF sobre o valor do resgate de títulos: 1% ao dia (0,01).</summary>
    /// <remarks>Fonte: Decreto 6.306/2007, art. 32, caput. O imposto fica limitado pela tabela de <see cref="AliquotaIOFRegressivo"/>.</remarks>
    public const decimal AliquotaDiariaIOFRegressivo = 0.01m;

    // Decreto 6.306/2007, anexo: "% limite do rendimento" do 1º ao 29º dia; 0% no 30º.
    private static ReadOnlySpan<byte> PercentuaisIOFRegressivo =>
        [96, 93, 90, 86, 83, 80, 76, 73, 70, 66, 63, 60, 56, 53, 50, 46, 43, 40, 36, 33, 30, 26, 23, 20, 16, 13, 10, 6, 3];

    /// <summary>Obtém o limite do IOF regressivo, em fração do rendimento, para um prazo em dias corridos.</summary>
    /// <remarks>
    /// Tabela do anexo do Decreto 6.306/2007 (art. 32): 96% no 1º dia, caindo até 3% no 29º e 0% a
    /// partir do 30º. O anexo começa no dia 1, então resgate no mesmo dia não está na tabela. Dias
    /// contados como em <see cref="DiasParaIR"/>. As hipóteses de alíquota zero do art. 32, § 2º (LCA,
    /// CRA, debêntures, CRI, renda variável, entre outras) ficam a cargo de quem chama.
    /// </remarks>
    /// <param name="diasCorridos">Prazo da aplicação, em dias corridos; precisa ser pelo menos 1.</param>
    /// <returns>Limite do IOF, em fração do rendimento (0,96 = 96%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="diasCorridos"/> é menor que 1.</exception>
    /// <example>
    /// <code>
    /// var limite = RendaFixa.AliquotaIOFRegressivo(10);
    /// // limite = 0,66
    /// </code>
    /// </example>
    public static decimal AliquotaIOFRegressivo(int diasCorridos)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(diasCorridos, 1);
        return diasCorridos <= PercentuaisIOFRegressivo.Length ? PercentuaisIOFRegressivo[diasCorridos - 1] / 100m : 0m;
    }

    /// <summary>Calcula o IOF regressivo de um resgate de renda fixa com menos de 30 dias.</summary>
    /// <remarks>
    /// Fórmula: <c>IOF = mín(1% × diasCorridos × valorResgate, limite(diasCorridos) × rendimento)</c>,
    /// com <c>rendimento = valorResgate − valorAplicado</c>. Fonte: Decreto 6.306/2007, art. 32, caput
    /// ("um por cento ao dia sobre o valor do resgate [...], limitado ao rendimento da operação, em
    /// função do prazo, conforme tabela constante do Anexo"). Sem rendimento, ou a partir do 30º dia,
    /// não há imposto; sem rendimento, o resgate no mesmo dia (0 dia) é aceito e devolve zero. Sem arredondamento: o decreto não fixa casas decimais.
    /// </remarks>
    /// <param name="valorAplicado">Valor aplicado, em moeda; não pode ser negativo.</param>
    /// <param name="valorResgate">Valor do resgate, em moeda; não pode ser negativo.</param>
    /// <param name="diasCorridos">Prazo da aplicação, em dias corridos; precisa ser pelo menos 1 quando há rendimento (0 é aceito sem rendimento).</param>
    /// <returns>O IOF devido, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorAplicado"/> ou <paramref name="valorResgate"/> é negativo, <paramref name="diasCorridos"/> é negativo, ou é menor que 1 com rendimento.
    /// </exception>
    /// <example>
    /// <code>
    /// var iof = RendaFixa.IOFRegressivo(10000m, 11000m, 10);
    /// // iof = 660 (66% do rendimento de 1.000)
    /// </code>
    /// </example>
    public static decimal IOFRegressivo(decimal valorAplicado, decimal valorResgate, int diasCorridos)
    {
        Validar.NaoNegativo(valorAplicado);
        Validar.NaoNegativo(valorResgate);
        ArgumentOutOfRangeException.ThrowIfNegative(diasCorridos);
        var rendimento = valorResgate - valorAplicado;
        // Sem rendimento não há base de cálculo, então o mesmo dia (fora da tabela) não precisa de alíquota.
        if (rendimento <= 0)
            return 0m;
        var limite = AliquotaIOFRegressivo(diasCorridos);
        if (limite == 0)
            return 0m;
        return Math.Min(AliquotaDiariaIOFRegressivo * diasCorridos * valorResgate, limite * rendimento);
    }

    /// <summary>Calcula o IOF regressivo e o IR da tabela regressiva de um resgate de renda fixa.</summary>
    /// <remarks>
    /// <c>IOF</c> por <see cref="IOFRegressivo"/>; <c>IR = máx(rendimento − IOF, 0) × alíquota(diasCorridos)</c>,
    /// porque a base do IR é "a diferença positiva entre o valor da alienação, líquido do IOF, quando
    /// couber, e o valor da aplicação financeira" (IN RFB 1.585/2015, art. 46, § 1º; RIR, art. 793).
    /// Sem arredondamento. Quem chama decide se a operação está sujeita ao IOF (art. 32, § 2º).
    /// </remarks>
    /// <param name="valorAplicado">Valor aplicado, em moeda; não pode ser negativo.</param>
    /// <param name="valorResgate">Valor do resgate, em moeda; não pode ser negativo.</param>
    /// <param name="diasCorridos">Prazo da aplicação, em dias corridos (veja <see cref="DiasParaIR"/>); precisa ser pelo menos 1 quando há rendimento (0 é aceito sem rendimento).</param>
    /// <returns>O rendimento bruto, o IOF, o IR e o rendimento líquido.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorAplicado"/> ou <paramref name="valorResgate"/> é negativo, <paramref name="diasCorridos"/> é negativo, ou é menor que 1 com rendimento.
    /// </exception>
    /// <example>
    /// <code>
    /// var r = RendaFixa.TributarResgate(10000m, 11000m, 10);
    /// // r.IOF = 660; r.IR = 76,5 ((1.000 − 660) × 22,5%); r.RendimentoLiquido = 263,5
    /// </code>
    /// </example>
    public static TributacaoResgate TributarResgate(decimal valorAplicado, decimal valorResgate, int diasCorridos)
    {
        var iof = IOFRegressivo(valorAplicado, valorResgate, diasCorridos);
        var bruto = valorResgate - valorAplicado;
        var ir = ImpostoDeRendaRegressivo(bruto - iof, diasCorridos);
        return new TributacaoResgate(bruto, iof, ir, bruto - iof - ir);
    }

    #endregion

    #region Comparação CDB × LCI

    /// <summary>
    /// Compara um CDB tributado com uma LCI/LCA isenta (Lei 11.033/2004, art. 3º, II e IV) por taxa
    /// anual efetiva, para um prazo em dias corridos (base de 365 dias).
    /// </summary>
    /// <remarks>
    /// Com <c>anos = diasCorridos / 365</c>: rendimento bruto <c>(1 + taxa)^anos − 1</c> para cada
    /// título; o CDB é líquido do IR da tabela regressiva e a LCI/LCA é isenta. A taxa de CDB
    /// equivalente é <c>(brutoLci / (1 − alíquota) + 1)^(1/anos) − 1</c>. Não considera o IOF
    /// regressivo dos prazos com menos de 30 dias.
    /// </remarks>
    /// <param name="taxaAnualCdb">Taxa anual bruta do CDB, em fração (0,12 = 12% a.a.); precisa ser maior que −1.</param>
    /// <param name="taxaAnualLci">Taxa anual da LCI/LCA, em fração (0,10 = 10% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasCorridos">Prazo da aplicação, em dias corridos; precisa ser maior que zero.</param>
    /// <returns>A alíquota aplicada, os rendimentos líquidos no prazo e a taxa anual de CDB que empata com a LCI/LCA.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaAnualCdb"/> ou <paramref name="taxaAnualLci"/> é menor ou igual a −1, ou
    /// <paramref name="diasCorridos"/> é menor ou igual a zero.
    /// </exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var r = RendaFixa.CompararCdbELci(0.12m, 0.10m, 365);
    /// // r.AliquotaIR = 0,175; r.RendimentoLiquidoCdb ≈ 0,099; r.RendimentoLiquidoLci ≈ 0,10
    /// </code>
    /// </example>
    public static ComparacaoCdbLci CompararCdbELci(decimal taxaAnualCdb, decimal taxaAnualLci, int diasCorridos)
    {
        try
        {
            Validar.TaxaComposta(taxaAnualCdb);
            Validar.TaxaComposta(taxaAnualLci);
            Validar.MaiorQueZero(diasCorridos);
            var aliquota = AliquotaIRRegressivo(diasCorridos);
            var anos = diasCorridos / 365m;
            var brutoCdb = MatematicaDecimal.Potencia(1 + taxaAnualCdb, anos) - 1;
            var brutoLci = MatematicaDecimal.Potencia(1 + taxaAnualLci, anos) - 1;
            var equivalente = (brutoLci / (1 - aliquota)) + 1;
            return new ComparacaoCdbLci(
                aliquota,
                RendimentoLiquidoRegressivo(brutoCdb, diasCorridos),
                brutoLci,
                MatematicaDecimal.Potencia(equivalente, 1 / anos) - 1);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    #endregion
}
