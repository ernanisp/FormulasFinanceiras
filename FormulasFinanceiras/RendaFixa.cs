using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Títulos de renda fixa: preço e taxa de zero-cupom, rendimento corrente, taxa ao vencimento,
/// duration e convexidade, taxas equivalentes, CDI, títulos públicos federais (Tesouro Direto) e
/// tributação de pessoa física.
/// </summary>
/// <remarks>
/// <para>
/// Taxas são sempre frações (0,10 = 10% a.a.) e valores monetários são <see cref="decimal"/>.
/// Nos métodos de títulos públicos a base é de 252 dias úteis: <c>du</c> é a contagem de dias úteis
/// da liquidação (inclusive) ao vencimento (exclusive), a mesma de
/// <see cref="CalendarioAnbima.DiasUteis(System.DateOnly, System.DateOnly)"/>. Comparações entre
/// CDB e LCI/LCA usam dias corridos e base de 365 dias.
/// </para>
/// <para>
/// A classe é <c>partial</c>: este arquivo traz o núcleo (zero-cupom, taxa ao vencimento, duration e
/// taxas equivalentes), o arquivo do Tesouro traz CDI e títulos públicos, e o de tributação traz o
/// IR regressivo. Os pontos marcados como <c>A CONFIRMAR</c> estão em
/// <c>docs/PARAMETROS-REGULATORIOS.md</c>.
/// </para>
/// </remarks>
public static partial class RendaFixa
{
    /// <summary>Calcula o preço (valor presente) de um título zero-cupom.</summary>
    /// <remarks>
    /// Fórmula: <c>PU = valorFace / (1 + taxa)^prazo</c>. O prazo precisa estar na mesma unidade da
    /// taxa (taxa anual com prazo em anos, por exemplo).
    /// </remarks>
    /// <param name="valorFace">Valor de face pago no vencimento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de desconto por período, em fração (0,10 = 10%); precisa ser maior que −1.</param>
    /// <param name="numeroPeriodos">Número de períodos até o vencimento, na unidade da taxa; não pode ser negativo.</param>
    /// <returns>Preço do título, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou <paramref name="numeroPeriodos"/> é negativo.
    /// </exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    public static decimal PrecoZeroCupom(decimal valorFace, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return MatematicaDecimal.DividirPorFator(valorFace, MatematicaDecimal.Potencia(1 + taxaPorPeriodo, numeroPeriodos));
    }

    /// <summary>Calcula a taxa de um título zero-cupom a partir do preço pago.</summary>
    /// <remarks>
    /// Fórmula: <c>taxa = (valorFace / preco)^(1 / prazo) − 1</c>. A taxa sai na mesma unidade do
    /// prazo (prazo em anos dá taxa anual).
    /// </remarks>
    /// <param name="valorFace">Valor de face pago no vencimento, em moeda; não pode ser negativo.</param>
    /// <param name="preco">Preço pago, em moeda; precisa ser maior que zero.</param>
    /// <param name="numeroPeriodos">Número de períodos até o vencimento; precisa ser maior que zero.</param>
    /// <returns>Taxa por período, em fração (0,10 = 10%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorFace"/> é negativo, ou <paramref name="preco"/> ou <paramref name="numeroPeriodos"/>
    /// é menor ou igual a zero.
    /// </exception>
    public static decimal TaxaZeroCupom(decimal valorFace, decimal preco, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(valorFace);
        Validar.MaiorQueZero(preco);
        Validar.MaiorQueZero(numeroPeriodos);
        return MatematicaDecimal.Potencia(valorFace / preco, 1 / numeroPeriodos) - 1;
    }

    /// <summary>Calcula o rendimento corrente (current yield) de um título.</summary>
    /// <remarks>Fórmula: <c>rendimento = cuponsAnuais / precoAtual</c>.</remarks>
    /// <param name="cuponsAnuais">Soma dos cupons pagos em um ano, em moeda.</param>
    /// <param name="precoAtual">Preço de mercado atual do título, em moeda; não pode ser zero.</param>
    /// <returns>Rendimento corrente anual, em fração (0,10 = 10% a.a.).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="precoAtual"/> é zero.</exception>
    public static decimal RendimentoCorrente(decimal cuponsAnuais, decimal precoAtual)
    {
        Validar.DiferenteDeZero(precoAtual);
        return cuponsAnuais / precoAtual;
    }

    /// <summary>Calcula a rentabilidade anualizada simples (juros lineares) de uma compra a preço de desconto.</summary>
    /// <remarks>
    /// Fórmula: <c>rentabilidade = ((valorFace − preco) / preco) × (diasPorAno / diasAteVencimento)</c>.
    /// Os dias por ano vêm de <paramref name="baseDias"/> (365 corridos por padrão).
    /// </remarks>
    /// <param name="valorFace">Valor de face recebido no vencimento, em moeda.</param>
    /// <param name="preco">Preço pago, em moeda; não pode ser zero.</param>
    /// <param name="diasAteVencimento">Dias até o vencimento, na contagem de <paramref name="baseDias"/>; precisa ser maior que zero.</param>
    /// <param name="baseDias">Base de dias do ano usada para anualizar; padrão <see cref="BaseDias.Corridos365"/>.</param>
    /// <returns>Rentabilidade anualizada, em fração (0,10 = 10% a.a.).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="preco"/> é zero, ou <paramref name="diasAteVencimento"/> é menor ou igual a zero.
    /// </exception>
    public static decimal RentabilidadeAnualizadaSimples(decimal valorFace, decimal preco, decimal diasAteVencimento, BaseDias baseDias = BaseDias.Corridos365)
    {
        Validar.DiferenteDeZero(preco);
        Validar.MaiorQueZero(diasAteVencimento);
        return ((valorFace - preco) / preco) * (baseDias.DiasPorAno() / diasAteVencimento);
    }

    /// <summary>Calcula a taxa aproximada ao vencimento (YTM aproximada) de um título com cupom.</summary>
    /// <remarks>
    /// Fórmula: <c>YTM ≈ (cupom + (valorFace − preco) / anosAteVencimento) / ((valorFace + preco) / 2)</c>.
    /// É uma aproximação; para a taxa exata use <see cref="TaxaAoVencimento"/>.
    /// </remarks>
    /// <param name="cupom">Cupom pago por ano, em moeda.</param>
    /// <param name="valorFace">Valor de face recebido no vencimento, em moeda.</param>
    /// <param name="preco">Preço pago, em moeda.</param>
    /// <param name="anosAteVencimento">Prazo até o vencimento, em anos; precisa ser maior que zero.</param>
    /// <returns>Taxa aproximada ao vencimento, em fração anual (0,10 = 10% a.a.).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="anosAteVencimento"/> é menor ou igual a zero.</exception>
    /// <exception cref="System.ArgumentException">A soma de <paramref name="valorFace"/> e <paramref name="preco"/> é zero (parâmetro <c>preco</c>).</exception>
    public static decimal TaxaAoVencimentoAproximada(decimal cupom, decimal valorFace, decimal preco, decimal anosAteVencimento)
    {
        Validar.MaiorQueZero(anosAteVencimento);
        Validar.Argumento(valorFace + preco != 0, nameof(preco),
            $"A soma '{nameof(valorFace)}' + '{nameof(preco)}' não pode ser zero.");
        var numerador = cupom + ((valorFace - preco) / anosAteVencimento);
        var denominador = (valorFace + preco) / 2;
        return numerador / denominador;
    }

    /// <summary>Calcula a taxa ao vencimento (YTM) exata de um título com cupons periódicos.</summary>
    /// <remarks>
    /// É a taxa y que resolve <c>preco = Σ cupom / (1 + y)^t + valorFace / (1 + y)^n</c>, com
    /// t = 1 … n: o título comprado na data de um cupom, com o próximo cupom a um período. Não tem
    /// fórmula fechada: sai por cálculo iterativo em double (~15 dígitos), com a mesma conta da função
    /// TAXA do Excel. A taxa vem por período do cupom (cupom semestral dá taxa semestral); para
    /// anualizar, use <see cref="MatematicaFinanceira.TaxaEquivalente"/>. Para títulos públicos com
    /// prazo em dias úteis, use as funções do Tesouro.
    /// </remarks>
    /// <param name="cupomPorPeriodo">Cupom pago a cada período, em moeda; não pode ser negativo.</param>
    /// <param name="valorFace">Valor de face pago no vencimento, em moeda; não pode ser negativo.</param>
    /// <param name="preco">Preço pago, em moeda; precisa ser maior que zero.</param>
    /// <param name="numeroPeriodos">Número de cupons até o vencimento; precisa ser maior que zero.</param>
    /// <returns>Taxa ao vencimento por período, em fração (0,05 = 5%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="cupomPorPeriodo"/> ou <paramref name="valorFace"/> é negativo, ou
    /// <paramref name="preco"/> ou <paramref name="numeroPeriodos"/> é menor ou igual a zero.
    /// </exception>
    /// <exception cref="System.ArgumentException"><paramref name="cupomPorPeriodo"/> e <paramref name="valorFace"/> são ambos zero (parâmetro <c>valorFace</c>).</exception>
    /// <example>
    /// <code>
    /// // Comprado ao par, a taxa é a do cupom: 10 por período sobre face 100
    /// var taxa = Math.Round(RendaFixa.TaxaAoVencimento(10m, 100m, 100m, 3), 12); // 0,10
    /// </code>
    /// </example>
    public static decimal TaxaAoVencimento(decimal cupomPorPeriodo, decimal valorFace, decimal preco, int numeroPeriodos)
    {
        Validar.NaoNegativo(cupomPorPeriodo);
        Validar.NaoNegativo(valorFace);
        Validar.MaiorQueZero(preco);
        Validar.MaiorQueZero(numeroPeriodos);
        Validar.Argumento(cupomPorPeriodo + valorFace > 0, nameof(valorFace),
            $"'{nameof(cupomPorPeriodo)}' e '{nameof(valorFace)}' não podem ser ambos zero: o título não pagaria nada.");
        return TaxaDeSerie.Resolver(preco, cupomPorPeriodo, valorFace, numeroPeriodos);
    }

    /// <summary>Calcula a duration de Macaulay de fluxos em períodos igualmente espaçados.</summary>
    /// <remarks>
    /// <c>D = Σ t × VP_t / Σ VP_t</c>, com <c>VP_t = fluxo_t / (1 + taxa)^t</c> e t = 1 … n: o
    /// prazo médio dos fluxos, ponderado pelo valor presente de cada um. O primeiro fluxo está a um
    /// período. A duration sai em períodos (com cupons semestrais, divida por 2 para ter anos).
    /// </remarks>
    /// <param name="fluxos">Fluxos dos períodos 1 a n, em moeda (cupons e, no último, cupom mais valor de face). Não pode ser vazio.</param>
    /// <param name="taxaPorPeriodo">Taxa ao vencimento por período, em fração (0,10 = 10%); precisa ser maior que −1.</param>
    /// <returns>A duration de Macaulay, em períodos.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%).</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> é vazio, ou o valor presente dos fluxos é zero.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // Zero-cupom: a duration é o prazo
    /// var duration = RendaFixa.DurationMacaulay(new[] { 0m, 0m, 100m }, 0.10m); // 3
    /// </code>
    /// </example>
    public static decimal DurationMacaulay(ReadOnlySpan<decimal> fluxos, decimal taxaPorPeriodo)
    {
        try
        {
            var (preco, somaPorPrazo, _) = SomasDescontadas(fluxos, taxaPorPeriodo);
            return somaPorPrazo / preco;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula a duration modificada a partir da duration de Macaulay.</summary>
    /// <remarks>
    /// <c>Dmod = D / (1 + taxa)</c>. Mede a sensibilidade do preço à taxa: uma alta de 1 ponto
    /// percentual na taxa por período derruba o preço em cerca de Dmod %. Sai na unidade de
    /// <paramref name="durationMacaulay"/>.
    /// </remarks>
    /// <param name="durationMacaulay">Duration de Macaulay, em períodos.</param>
    /// <param name="taxaPorPeriodo">Taxa ao vencimento por período, em fração (0,10 = 10%); precisa ser maior que −1.</param>
    /// <returns>A duration modificada, em períodos.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%).</exception>
    /// <example>
    /// <code>
    /// var dmod = RendaFixa.DurationModificada(2.2m, 0.10m); // 2
    /// </code>
    /// </example>
    public static decimal DurationModificada(decimal durationMacaulay, decimal taxaPorPeriodo)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        return durationMacaulay / (1 + taxaPorPeriodo);
    }

    /// <summary>Calcula a convexidade de fluxos em períodos igualmente espaçados.</summary>
    /// <remarks>
    /// <c>C = Σ t × (t + 1) × VP_t / (Σ VP_t × (1 + taxa)²)</c>, com <c>VP_t = fluxo_t / (1 + taxa)^t</c>
    /// e t = 1 … n. É a segunda derivada do preço em relação à taxa, dividida pelo preço. Sai em
    /// períodos ao quadrado (com cupons semestrais, divida por 4 para ter anos ao quadrado).
    /// </remarks>
    /// <param name="fluxos">Fluxos dos períodos 1 a n, em moeda. Não pode ser vazio.</param>
    /// <param name="taxaPorPeriodo">Taxa ao vencimento por período, em fração (0,10 = 10%); precisa ser maior que −1.</param>
    /// <returns>A convexidade, em períodos ao quadrado.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%).</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> é vazio, ou o valor presente dos fluxos é zero.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // Zero-cupom de 1 período a taxa zero: 1 × 2
    /// var convexidade = RendaFixa.Convexidade(new[] { 100m }, 0m); // 2
    /// </code>
    /// </example>
    public static decimal Convexidade(ReadOnlySpan<decimal> fluxos, decimal taxaPorPeriodo)
    {
        try
        {
            var (preco, _, somaConvexidade) = SomasDescontadas(fluxos, taxaPorPeriodo);
            return somaConvexidade / (preco * (1 + taxaPorPeriodo) * (1 + taxaPorPeriodo));
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Estima a variação percentual do preço de um título para uma variação da taxa.</summary>
    /// <remarks>
    /// <c>ΔP / P ≈ −Dmod × Δy + ½ × C × Δy²</c>. Sem a convexidade (zero), é a aproximação linear
    /// pela duration. A duration, a convexidade e a variação da taxa precisam estar na mesma
    /// unidade de período.
    /// </remarks>
    /// <param name="durationModificada">Duration modificada, em períodos.</param>
    /// <param name="convexidade">Convexidade, em períodos ao quadrado (zero para ignorar).</param>
    /// <param name="variacaoTaxa">Variação da taxa por período, em fração (0,01 = alta de 1 ponto percentual).</param>
    /// <returns>A variação estimada do preço, em fração (−0,02 = queda de 2%).</returns>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // −2 × 0,01 + 0,5 × 10 × 0,01²
    /// var variacao = RendaFixa.VariacaoPrecoEstimada(2m, 10m, 0.01m); // -0,0195
    /// </code>
    /// </example>
    public static decimal VariacaoPrecoEstimada(decimal durationModificada, decimal convexidade, decimal variacaoTaxa)
    {
        try
        {
            return 
                -durationModificada * variacaoTaxa + convexidade * variacaoTaxa * variacaoTaxa / 2;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    // Preço, Σ t·VP_t e Σ t·(t+1)·VP_t. O desconto é acumulado por multiplicação, para que uma taxa
    // perto de −100% estoure o decimal (OverflowException) em vez de dividir por zero.
    private static (decimal Preco, decimal SomaPorPrazo, decimal SomaConvexidade) SomasDescontadas(ReadOnlySpan<decimal> fluxos, decimal taxaPorPeriodo)
    {
        Validar.NaoVazia(fluxos, nameof(fluxos));
        Validar.TaxaComposta(taxaPorPeriodo);
        var fatorPorPeriodo = 1 / (1 + taxaPorPeriodo);
        var desconto = 1m;
        decimal preco = 0, somaPorPrazo = 0, somaConvexidade = 0;
        for (var t = 1; t <= fluxos.Length; t++)
        {
            desconto *= fatorPorPeriodo;
            var valorPresente = fluxos[t - 1] * desconto;
            preco += valorPresente;
            somaPorPrazo += t * valorPresente;
            somaConvexidade += (decimal)t * (t + 1) * valorPresente;
        }
        Validar.Argumento(preco != 0, nameof(fluxos),
            $"O valor presente dos '{nameof(fluxos)}' é zero: a duration e a convexidade não existem.");
        return (preco, somaPorPrazo, somaConvexidade);
    }

    /// <summary>Calcula a taxa tributada equivalente a uma taxa isenta de imposto de renda.</summary>
    /// <remarks>Fórmula: <c>taxaTributada = taxaIsenta / (1 − aliquotaIR)</c>.</remarks>
    /// <param name="taxaIsenta">Taxa do investimento isento, em fração (0,10 = 10%).</param>
    /// <param name="aliquotaIR">Alíquota de IR do investimento tributado, em fração (0,15 = 15%); precisa ser menor que 1.</param>
    /// <returns>Taxa bruta de um investimento tributado que empata com a isenta, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="aliquotaIR"/> é maior ou igual a 1 (100%).</exception>
    public static decimal TaxaEquivalenteTributada(decimal taxaIsenta, decimal aliquotaIR)
    {
        if (aliquotaIR >= 1)
            throw new ArgumentOutOfRangeException(nameof(aliquotaIR), aliquotaIR,
                $"A alíquota '{nameof(aliquotaIR)}' precisa ser menor que 100% (1).");
        return taxaIsenta / (1 - aliquotaIR);
    }
}
