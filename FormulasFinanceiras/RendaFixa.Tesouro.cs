using System;
using System.Runtime.CompilerServices;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

// CDI e títulos públicos federais. Base de 252 dias úteis; du = dias úteis da liquidação
// (inclusive) ao vencimento (exclusive), que é o que CalendarioAnbima.DiasUteis devolve.
//
// Truncamentos e arredondamentos pelas fontes primárias (docs/PARAMETROS-REGULATORIOS.md, itens 5
// e 6): títulos pela Tabela 3 da Metodologia de Cálculo dos Títulos Públicos Federais Ofertados nos
// Leilões Primários (STN); CDI pelo Caderno de Fórmulas CDBs-DIs da B3 (28/06/2021), item 6.1.
// ValorPresenteDiasUteis, CupomSemestral e PrecoTituloComCupons ficam em decimal cheio, para
// títulos genéricos.
public static partial class RendaFixa
{
    private const decimal DiasUteisPorAno = 252m;

    /// <summary>Taxa anual do cupom da NTN-F: 10% a.a. (0,10).</summary>
    /// <remarks>Fonte: Metodologia de Cálculo dos Títulos Públicos Federais, STN.</remarks>
    public const decimal TaxaCupomNTNF = 0.10m;

    /// <summary>Taxa anual do cupom da NTN-B: 6% a.a. (0,06).</summary>
    /// <remarks>Fonte: Metodologia de Cálculo dos Títulos Públicos Federais, STN.</remarks>
    public const decimal TaxaCupomNTNB = 0.06m;

    #region CDI

    /// <summary>Calcula o fator de um dia útil de uma taxa DI anual, pela regra da B3.</summary>
    /// <remarks>
    /// Fórmula: <c>fator = 1 + TDI</c>, com <c>TDI = (1 + DI)^(1/252) − 1</c> arredondada em 8
    /// casas, base de 252 dias úteis. Fonte: Caderno de Fórmulas CDBs-DIs da B3 (28/06/2021),
    /// item 6.1. A B3 usa a taxa DI com 2 casas na forma percentual (4 na fração); a função não
    /// arredonda a entrada. Regra de empate do arredondamento não escrita no caderno: aqui, meio
    /// para longe de zero (docs/PARAMETROS-REGULATORIOS.md, item 6).
    /// </remarks>
    /// <param name="taxaDIAnual">Taxa DI anual, em fração (0,1365 = 13,65% a.a.); precisa ser maior que −1.</param>
    /// <returns>Fator diário, com 8 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaDIAnual"/> é menor ou igual a −1 (−100%).</exception>
    /// <example>
    /// <code>
    /// var fator = RendaFixa.FatorDiarioDI(0.1365m);
    /// // fator = 1,00050788
    /// </code>
    /// </example>
    public static decimal FatorDiarioDI(decimal taxaDIAnual) => 1 + TaxaDiariaDI(taxaDIAnual);

    /// <summary>
    /// Calcula o Fator DI de uma sequência de taxas DI anuais, uma por dia útil, para uma
    /// aplicação que rende <paramref name="percentualDoCDI"/> do CDI (1 = 100%), pela regra da B3.
    /// </summary>
    /// <remarks>
    /// O percentual incide sobre a taxa diária, e não sobre a taxa anual. Cada fator diário
    /// <c>1 + TDI × p</c> fica com 16 casas sem arredondamento. O produtório é truncado em 16 casas a
    /// cada fator acumulado, e o Fator DI final é arredondado em 8 casas. Fonte: Caderno de Fórmulas
    /// CDBs-DIs da B3 (28/06/2021), item 6.1, observações 1ª a 3ª. A B3 informa p com 2 casas na
    /// forma percentual; a função não arredonda a entrada (docs/PARAMETROS-REGULATORIOS.md, item 6).
    /// </remarks>
    /// <param name="taxasDIAnuais">Taxas DI anuais de cada dia útil, em fração (0,1365 = 13,65% a.a.); cada uma precisa ser maior que −1.</param>
    /// <param name="percentualDoCDI">Percentual do CDI contratado, em fração (1 = 100%, 1,10 = 110%); não pode ser negativo.</param>
    /// <returns>Fator DI do período, com 8 casas decimais; 1 se a sequência for vazia.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="percentualDoCDI"/> é negativo, ou alguma taxa de <paramref name="taxasDIAnuais"/> é menor ou igual a −1.
    /// </exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var fator = RendaFixa.FatorAcumuladoCDI(new[] { 0.1365m, 0.1365m, 0.1315m, 0.1040m });
    /// // fator = 1,00190018
    /// </code>
    /// </example>
    public static decimal FatorAcumuladoCDI(ReadOnlySpan<decimal> taxasDIAnuais, decimal percentualDoCDI = 1m)
    {
        try
        {
            Validar.NaoNegativo(percentualDoCDI);
            var fator = 1m;
            foreach (var taxa in taxasDIAnuais)
                fator = Truncar(fator * Truncar(1 + (TaxaDiariaDI(taxa) * percentualDoCDI), 16), 16);
            return Arredondar(fator, 8);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    private static decimal TaxaDiariaDI(decimal taxaDIAnual)
    {
        Validar.TaxaComposta(taxaDIAnual);
        return Arredondar(MatematicaDecimal.Potencia(1 + taxaDIAnual, 1 / DiasUteisPorAno) - 1, 8);
    }

    #endregion

    #region Tesouro Direto

    /// <summary>Calcula o valor presente de um fluxo, descontado em base 252 dias úteis, em decimal cheio.</summary>
    /// <remarks>
    /// Fórmula: <c>VP = fluxo / (1 + taxa)^(du/252)</c>, com du contado da liquidação (inclusive)
    /// ao vencimento (exclusive). Conta genérica, sem os truncamentos da STN: para os títulos
    /// públicos use <see cref="PrecoLTN"/>, <see cref="PrecoLFT"/>, <see cref="PrecoNTNB"/> e
    /// <see cref="PrecoNTNF"/>.
    /// </remarks>
    /// <param name="fluxo">Valor do fluxo futuro, em moeda.</param>
    /// <param name="taxaAnual">Taxa anual de desconto, em fração (0,10 = 10% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasUteis">Dias úteis até o fluxo (du); não pode ser negativo.</param>
    /// <returns>Valor presente do fluxo, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaAnual"/> é menor ou igual a −1, ou <paramref name="diasUteis"/> é negativo.
    /// </exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    public static decimal ValorPresenteDiasUteis(decimal fluxo, decimal taxaAnual, int diasUteis)
    {
        Validar.TaxaComposta(taxaAnual);
        ArgumentOutOfRangeException.ThrowIfNegative(diasUteis);
        return MatematicaDecimal.DividirPorFator(fluxo, MatematicaDecimal.Potencia(1 + taxaAnual, diasUteis / DiasUteisPorAno));
    }

    /// <summary>Calcula o PU da LTN: o valor nominal descontado pela taxa anual, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>PU = valorNominal / (1 + taxa)^(du/252)</c>, base de 252 dias úteis, com a taxa
    /// truncada em 6 casas na forma percentual (8 na fração), o expoente du/252 truncado em 14 casas
    /// e o PU truncado em 6. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais Ofertados
    /// nos Leilões Primários (STN), Tabela 3 e exemplo da LTN (docs/PARAMETROS-REGULATORIOS.md, item 5).
    /// </remarks>
    /// <param name="valorNominal">Valor nominal pago no vencimento, em moeda (1.000 na LTN).</param>
    /// <param name="taxaAnual">Taxa anual negociada, em fração (0,1436 = 14,36% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasUteis">Dias úteis da liquidação (inclusive) ao vencimento (exclusive); não pode ser negativo.</param>
    /// <returns>PU da LTN, em moeda, com 6 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaAnual"/> é menor ou igual a −1, ou <paramref name="diasUteis"/> é negativo.
    /// </exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    /// <example>
    /// <code>
    /// var pu = RendaFixa.PrecoLTN(1000m, 0.1436m, 532);
    /// // pu = 753,315323 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal PrecoLTN(decimal valorNominal, decimal taxaAnual, int diasUteis)
    {
        var taxa = TaxaSTN(taxaAnual);
        ArgumentOutOfRangeException.ThrowIfNegative(diasUteis);
        return Truncar(MatematicaDecimal.DividirPorFator(valorNominal, DescontoSTN(taxa, diasUteis)), 6);
    }

    /// <summary>Calcula a taxa anual implícita no PU de uma LTN, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>taxa = (valorNominal / PU)^(252/du) − 1</c>, base de 252 dias úteis, com o
    /// expoente 252/du truncado em 14 casas e a taxa truncada em 6 casas na forma percentual (8 na
    /// fração). Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), exemplo da LTN.
    /// </remarks>
    /// <param name="valorNominal">Valor nominal pago no vencimento, em moeda; não pode ser negativo.</param>
    /// <param name="preco">PU da LTN, em moeda; precisa ser maior que zero.</param>
    /// <param name="diasUteis">Dias úteis da liquidação (inclusive) ao vencimento (exclusive); precisa ser maior que zero.</param>
    /// <returns>Taxa anual, em fração (0,1436 = 14,36% a.a.), com 8 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorNominal"/> é negativo, <paramref name="preco"/> é menor ou igual a zero,
    /// ou <paramref name="diasUteis"/> é menor ou igual a zero.
    /// </exception>
    /// <example>
    /// <code>
    /// var taxa = RendaFixa.TaxaLTN(1000m, 753.315323m, 532);
    /// // taxa = 0,1436 (14,3600% a.a., exemplo da STN)
    /// </code>
    /// </example>
    public static decimal TaxaLTN(decimal valorNominal, decimal preco, int diasUteis)
    {
        Validar.NaoNegativo(valorNominal);
        Validar.MaiorQueZero(preco);
        ArgumentOutOfRangeException.ThrowIfNegative(diasUteis);
        Validar.MaiorQueZero(diasUteis);
        return Truncar(MatematicaDecimal.Potencia(valorNominal / preco, Truncar(DiasUteisPorAno / diasUteis, 14)) - 1, 8);
    }

    /// <summary>Calcula a cotação da LFT, em %, pelo ágio ou deságio sobre a Selic, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>cotação = 100 / (1 + taxa)^(du/252)</c>, base de 252 dias úteis, com a taxa
    /// truncada em 6 casas na forma percentual (8 na fração), o expoente truncado em 14 casas e a
    /// cotação truncada em 4. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN),
    /// Tabela 3 e exemplo da LFT.
    /// </remarks>
    /// <param name="taxaAnual">Taxa anual de ágio ou deságio, em fração (−0,0002 = −0,02% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasUteis">Dias úteis da liquidação (inclusive) ao vencimento (exclusive); não pode ser negativo.</param>
    /// <returns>Cotação, em % (100,1158 = 100,1158%), com 4 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaAnual"/> é menor ou igual a −1, ou <paramref name="diasUteis"/> é negativo.
    /// </exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    /// <example>
    /// <code>
    /// var cotacao = RendaFixa.CotacaoLFT(-0.0002m, 1459);
    /// // cotacao = 100,1158 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal CotacaoLFT(decimal taxaAnual, int diasUteis)
    {
        var taxa = TaxaSTN(taxaAnual);
        ArgumentOutOfRangeException.ThrowIfNegative(diasUteis);
        return Truncar(MatematicaDecimal.DividirPorFator(100m, DescontoSTN(taxa, diasUteis)), 4);
    }

    /// <summary>Projeta o VNA da LFT por um dia útil pela Meta Selic, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>VNA projetado = VNA × (1 + Meta Selic)^(1/252)</c>, com o VNA truncado em 6 casas,
    /// a Meta Selic truncada em 4 casas na forma percentual (6 na fração), o expoente 1/252 truncado
    /// em 14 casas e o resultado truncado em 6. Fonte: Metodologia de Cálculo dos Títulos Públicos
    /// Federais (STN), exemplo da LFT.
    /// </remarks>
    /// <param name="vna">VNA do dia útil anterior à liquidação, em moeda.</param>
    /// <param name="metaSelicAnual">Meta Selic anual, em fração (0,1175 = 11,75% a.a.); precisa ser maior que −1.</param>
    /// <returns>VNA projetado para a liquidação, em moeda, com 6 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="metaSelicAnual"/> é menor ou igual a −1.</exception>
    /// <example>
    /// <code>
    /// var vna = RendaFixa.VnaProjetadoLFT(3449.694215m, 0.1175m);
    /// // vna = 3.451,215345 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal VnaProjetadoLFT(decimal vna, decimal metaSelicAnual)
    {
        Validar.TaxaComposta(metaSelicAnual);
        var meta = Truncar(metaSelicAnual, 6);
        return Truncar(Truncar(vna, 6) * MatematicaDecimal.Potencia(1 + meta, Truncar(1 / DiasUteisPorAno, 14)), 6);
    }

    /// <summary>Calcula o PU da LFT: o VNA projetado vezes a cotação, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>PU = VNA projetado × cotação / 100</c>, com o VNA truncado em 6 casas, a cotação
    /// de <see cref="CotacaoLFT"/> (4 casas) e o PU truncado em 6. Com taxa zero a cotação é 100% e
    /// o PU é o próprio VNA. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN),
    /// Tabela 3 e exemplo da LFT.
    /// </remarks>
    /// <param name="vnaProjetado">Valor nominal atualizado (VNA) projetado para a liquidação, em moeda.</param>
    /// <param name="taxaAnual">Taxa anual de ágio ou deságio, em fração (−0,0002 = −0,02% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasUteis">Dias úteis da liquidação (inclusive) ao vencimento (exclusive); não pode ser negativo.</param>
    /// <returns>PU da LFT, em moeda, com 6 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaAnual"/> é menor ou igual a −1, ou <paramref name="diasUteis"/> é negativo.
    /// </exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    /// <example>
    /// <code>
    /// var pu = RendaFixa.PrecoLFT(3451.215345m, -0.0002m, 1459);
    /// // pu = 3.455,211852 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal PrecoLFT(decimal vnaProjetado, decimal taxaAnual, int diasUteis) =>
        Truncar(Truncar(vnaProjetado, 6) * CotacaoLFT(taxaAnual, diasUteis) / 100m, 6);

    /// <summary>Calcula o cupom semestral equivalente a uma taxa anual, em decimal cheio.</summary>
    /// <remarks>
    /// Fórmula: <c>cupom = valorBase × ((1 + taxa)^(1/2) − 1)</c>. Conta genérica, sem os
    /// arredondamentos da STN: o cupom que a STN paga sai de <see cref="CupomPagoTesouro"/>.
    /// </remarks>
    /// <param name="valorBase">Valor nominal (NTN-F) ou VNA (NTN-B), em moeda.</param>
    /// <param name="taxaCupomAnual">Taxa anual do cupom, em fração (0,10 = 10% a.a.); precisa ser maior que −1.</param>
    /// <returns>Valor do cupom semestral, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaCupomAnual"/> é menor ou igual a −1.</exception>
    /// <example>
    /// <code>
    /// var cupom = RendaFixa.CupomSemestral(1000m, RendaFixa.TaxaCupomNTNF);
    /// // cupom arredondado a 6 casas: 48,808848
    /// </code>
    /// </example>
    public static decimal CupomSemestral(decimal valorBase, decimal taxaCupomAnual)
    {
        Validar.TaxaComposta(taxaCupomAnual);
        return valorBase * (MatematicaDecimal.Potencia(1 + taxaCupomAnual, 0.5m) - 1);
    }

    /// <summary>Calcula o cupom semestral pago pela STN na data de pagamento ou no vencimento.</summary>
    /// <remarks>
    /// Fórmula: <c>cupom = valorBase × fator</c>, com <c>fator = (1 + taxa)^0,5 − 1</c> arredondado
    /// em 8 casas e o cupom truncado em 6. Para a NTN-F o valor base é o valor nominal (1.000) e a
    /// taxa é <see cref="TaxaCupomNTNF"/>; para a NTN-B é o VNA da data e <see cref="TaxaCupomNTNB"/>.
    /// Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), exemplos de cupom da NTN-B
    /// e da NTN-F.
    /// </remarks>
    /// <param name="valorBase">Valor nominal (NTN-F) ou VNA da data de pagamento (NTN-B), em moeda.</param>
    /// <param name="taxaCupomAnual">Taxa anual do cupom, em fração (0,10 = 10% a.a.); precisa ser maior que −1.</param>
    /// <returns>Valor do cupom pago, em moeda, com 6 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaCupomAnual"/> é menor ou igual a −1.</exception>
    /// <example>
    /// <code>
    /// var cupom = RendaFixa.CupomPagoTesouro(1000m, RendaFixa.TaxaCupomNTNF);
    /// // cupom = 48,808850 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal CupomPagoTesouro(decimal valorBase, decimal taxaCupomAnual)
    {
        Validar.TaxaComposta(taxaCupomAnual);
        var fator = Arredondar(MatematicaDecimal.Potencia(1 + taxaCupomAnual, 0.5m) - 1, 8);
        return Truncar(valorBase * fator, 6);
    }

    /// <summary>
    /// Calcula o PU de um título com cupons semestrais, em decimal cheio: cada cupom, e o valor base
    /// no último fluxo, descontados pela taxa anual.
    /// </summary>
    /// <remarks>
    /// Fórmula: <c>PU = Σ fluxo_i / (1 + taxa)^(du_i/252)</c>, com <c>fluxo_i = cupom</c> e, no
    /// último fluxo, <c>cupom + valorBase</c>. Base de 252 dias úteis. Conta genérica, sem os
    /// truncamentos da STN: para a NTN-F e a NTN-B use <see cref="PrecoNTNF"/> e <see cref="PrecoNTNB"/>.
    /// </remarks>
    /// <param name="valorBase">Valor nominal ou VNA projetado, em moeda.</param>
    /// <param name="taxaCupomAnual">Taxa anual do cupom, em fração (0,10 = 10% a.a.); precisa ser maior que −1.</param>
    /// <param name="taxaAnual">Taxa anual de desconto (rendimento negociado), em fração; precisa ser maior que −1.</param>
    /// <param name="diasUteisDosFluxos">du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento.</param>
    /// <returns>PU do título, em moeda.</returns>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="diasUteisDosFluxos"/> é vazio, ou não é estritamente crescente e não negativo
    /// (parâmetro <c>diasUteisDosFluxos</c>).
    /// </exception>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaCupomAnual"/> ou <paramref name="taxaAnual"/> é menor ou igual a −1.
    /// </exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    public static decimal PrecoTituloComCupons(decimal valorBase, decimal taxaCupomAnual, decimal taxaAnual, ReadOnlySpan<int> diasUteisDosFluxos)
    {
        try
        {
            ValidarDiasUteisDosFluxos(diasUteisDosFluxos);
            var cupom = CupomSemestral(valorBase, taxaCupomAnual);
            var preco = 0m;
            for (var i = 0; i < diasUteisDosFluxos.Length; i++)
            {
                var fluxo = i == diasUteisDosFluxos.Length - 1 ? cupom + valorBase : cupom;
                preco += ValorPresenteDiasUteis(fluxo, taxaAnual, diasUteisDosFluxos[i]);
            }
            return preco;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula o PU da NTN-F (cupom de 10% a.a.), pelos du de cada fluxo, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>PU = Σ fluxo_i / (1 + taxa)^(du_i/252)</c>, base de 252 dias úteis. O cupom do
    /// fluxo, <c>valorNominal × (1,10^0,5 − 1)</c>, é arredondado em 5 casas (48,80885 por R$ 1.000);
    /// a taxa é truncada em 6 casas na forma percentual (8 na fração), cada expoente em 14 casas,
    /// cada fluxo descontado arredondado em 9 casas e o PU truncado em 6. Fonte: Metodologia de
    /// Cálculo dos Títulos Públicos Federais (STN), Tabela 3 (base 1000) e exemplo da NTN-F.
    /// </remarks>
    /// <param name="valorNominal">Valor nominal da NTN-F, em moeda (1.000).</param>
    /// <param name="taxaAnual">Taxa anual negociada, em fração (0,1366 = 13,66% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasUteisDosFluxos">du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento.</param>
    /// <returns>PU da NTN-F, em moeda, com 6 casas decimais.</returns>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="diasUteisDosFluxos"/> é vazio, ou não é estritamente crescente e não negativo.
    /// </exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaAnual"/> é menor ou igual a −1.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var pu = RendaFixa.PrecoNTNF(1000m, 0.1366m, new[] { 28, 159, 281, 409, 532, 660, 784, 911, 1036, 1162, 1285, 1415 });
    /// // pu = 903,075616 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal PrecoNTNF(decimal valorNominal, decimal taxaAnual, ReadOnlySpan<int> diasUteisDosFluxos)
    {
        try
        {
            var cupom = Arredondar(valorNominal * (MatematicaDecimal.Potencia(1 + TaxaCupomNTNF, 0.5m) - 1), 5);
            return Truncar(SomaFluxosSTN(valorNominal, cupom, taxaAnual, diasUteisDosFluxos, 9), 6);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula a cotação da NTN-B (cupom de 6% a.a.), em %, pela taxa real, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>cotação = Σ fluxo_i / (1 + taxa)^(du_i/252)</c> sobre a base 100, base de 252
    /// dias úteis. O cupom do fluxo, <c>100 × (1,06^0,5 − 1)</c>, é arredondado em 6 casas
    /// (2,956301); a taxa é truncada em 6 casas na forma percentual (8 na fração), cada expoente em
    /// 14 casas, cada fluxo descontado arredondado em 10 casas e a cotação truncada em 4. Fonte:
    /// Metodologia de Cálculo dos Títulos Públicos Federais (STN), Tabela 3 e exemplo da NTN-B.
    /// </remarks>
    /// <param name="taxaRealAnual">Taxa real anual negociada, em fração (0,0829 = 8,29% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasUteisDosFluxos">du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento.</param>
    /// <returns>Cotação, em % (97,0813 = 97,0813%), com 4 casas decimais.</returns>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="diasUteisDosFluxos"/> é vazio, ou não é estritamente crescente e não negativo.
    /// </exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaRealAnual"/> é menor ou igual a −1.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var cotacao = RendaFixa.CotacaoNTNB(0.0829m, new[] { 61, 190, 314, 439, 564 });
    /// // cotacao = 97,0813 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal CotacaoNTNB(decimal taxaRealAnual, ReadOnlySpan<int> diasUteisDosFluxos)
    {
        try
        {
            var cupom = Arredondar(100m * (MatematicaDecimal.Potencia(1 + TaxaCupomNTNB, 0.5m) - 1), 6);
            return Truncar(SomaFluxosSTN(100m, cupom, taxaRealAnual, diasUteisDosFluxos, 10), 4);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula o PU da NTN-B: VNA projetado × cotação, pela taxa real, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>PU = VNA projetado × cotação / 100</c>, com o VNA truncado em 6 casas, a cotação
    /// de <see cref="CotacaoNTNB"/> (4 casas) e o PU truncado em 6. O VNA projetado sai de
    /// <see cref="VnaProjetadoNTNB"/>. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais
    /// (STN), Tabela 3 e exemplo da NTN-B.
    /// </remarks>
    /// <param name="vnaProjetado">VNA projetado para a data de liquidação, em moeda.</param>
    /// <param name="taxaRealAnual">Taxa real anual negociada, em fração (0,0829 = 8,29% a.a.); precisa ser maior que −1.</param>
    /// <param name="diasUteisDosFluxos">du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento.</param>
    /// <returns>PU da NTN-B, em moeda, com 6 casas decimais.</returns>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="diasUteisDosFluxos"/> é vazio, ou não é estritamente crescente e não negativo.
    /// </exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaRealAnual"/> é menor ou igual a −1.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var pu = RendaFixa.PrecoNTNB(1728.461136m, 0.0829m, new[] { 61, 190, 314, 439, 564 });
    /// // pu = 1.678,012540 (exemplo da STN)
    /// </code>
    /// </example>
    public static decimal PrecoNTNB(decimal vnaProjetado, decimal taxaRealAnual, ReadOnlySpan<int> diasUteisDosFluxos)
    {
        try
        {
            return 
                Truncar(Truncar(vnaProjetado, 6) * CotacaoNTNB(taxaRealAnual, diasUteisDosFluxos) / 100m, 6);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Projeta o VNA da NTN-B do dia 15 até a liquidação pela projeção do IPCA, pela regra da STN.</summary>
    /// <remarks>
    /// Fórmula: <c>VNA projetado = VNA × (1 + projeção)^pr</c>, com
    /// <c>pr = dias corridos do dia 15 até a liquidação / dias corridos entre os dois dias 15</c>
    /// truncado em 14 casas, a projeção arredondada em 2 casas na forma percentual (4 na fração), o
    /// VNA truncado em 6 casas e o resultado truncado em 6. Fonte: Metodologia de Cálculo dos
    /// Títulos Públicos Federais (STN), Tabela 3 e exemplo da NTN-B.
    /// </remarks>
    /// <param name="vna">VNA no dia 15 do mês atual ou anterior, em moeda.</param>
    /// <param name="projecaoIPCA">Projeção do IPCA do mês, em fração (0,0046 = 0,46%); precisa ser maior que −1.</param>
    /// <param name="diasCorridosDecorridos">Dias corridos do dia 15 até a liquidação; de zero a <paramref name="diasCorridosDoPeriodo"/>.</param>
    /// <param name="diasCorridosDoPeriodo">Dias corridos entre o dia 15 anterior e o seguinte; precisa ser maior que zero.</param>
    /// <returns>VNA projetado para a liquidação, em moeda, com 6 casas decimais.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="projecaoIPCA"/> é menor ou igual a −1; <paramref name="diasCorridosDoPeriodo"/> é menor ou igual a
    /// zero; ou <paramref name="diasCorridosDecorridos"/> é negativo ou maior que <paramref name="diasCorridosDoPeriodo"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// var vna = RendaFixa.VnaProjetadoNTNB(1726.926459m, 0.0046m, 6, 31);
    /// // vna = 1.728,461136 (exemplo da STN: de 15/05 a 21/05/2008, sobre 15/05 a 15/06)
    /// </code>
    /// </example>
    public static decimal VnaProjetadoNTNB(decimal vna, decimal projecaoIPCA, int diasCorridosDecorridos, int diasCorridosDoPeriodo)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(diasCorridosDoPeriodo);
        ArgumentOutOfRangeException.ThrowIfNegative(diasCorridosDecorridos);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(diasCorridosDecorridos, diasCorridosDoPeriodo);
        var projecao = Arredondar(projecaoIPCA, 4);
        Validar.TaxaComposta(projecao, nameof(projecaoIPCA));
        var proRata = Truncar(diasCorridosDecorridos / (decimal)diasCorridosDoPeriodo, 14);
        return Truncar(Truncar(vna, 6) * MatematicaDecimal.Potencia(1 + projecao, proRata), 6);
    }

    #endregion

    #region Regras da STN e da B3

    // Taxa na forma percentual com 6 casas: 8 casas na fração (Tabela 3 da STN).
    private static decimal TaxaSTN(decimal taxaAnual, [CallerArgumentExpression(nameof(taxaAnual))] string parametro = "")
    {
        Validar.TaxaComposta(taxaAnual, parametro);
        return Truncar(taxaAnual, 8);
    }

    // (1 + taxa)^(du/252), com o expoente truncado em 14 casas ("Exponencial de Dias", Tabela 3 da STN).
    private static decimal DescontoSTN(decimal taxa, int diasUteis) =>
        MatematicaDecimal.Potencia(1 + taxa, Truncar(diasUteis / DiasUteisPorAno, 14));

    // Soma dos fluxos descontados (cupons e, no último, cupom + base), cada um arredondado.
    private static decimal SomaFluxosSTN(decimal valorBase, decimal cupom, decimal taxaAnual, ReadOnlySpan<int> diasUteisDosFluxos, int casasDoFluxo)
    {
        ValidarDiasUteisDosFluxos(diasUteisDosFluxos);
        var taxa = TaxaSTN(taxaAnual);
        var soma = 0m;
        for (var i = 0; i < diasUteisDosFluxos.Length; i++)
        {
            var fluxo = i == diasUteisDosFluxos.Length - 1 ? cupom + valorBase : cupom;
            soma += Arredondar(MatematicaDecimal.DividirPorFator(fluxo, DescontoSTN(taxa, diasUteisDosFluxos[i])), casasDoFluxo);
        }
        return soma;
    }

    private static void ValidarDiasUteisDosFluxos(ReadOnlySpan<int> diasUteisDosFluxos)
    {
        Validar.Argumento(!diasUteisDosFluxos.IsEmpty, nameof(diasUteisDosFluxos), $"Os '{nameof(diasUteisDosFluxos)}' não podem ser vazios.");
        var anterior = -1;
        foreach (var du in diasUteisDosFluxos)
        {
            Validar.Argumento(du > anterior, nameof(diasUteisDosFluxos), $"Os '{nameof(diasUteisDosFluxos)}' precisam ser crescentes e não negativos.");
            anterior = du;
        }
    }

    private static decimal Truncar(decimal valor, int casas) => decimal.Round(valor, casas, MidpointRounding.ToZero);

    // Nem a STN nem a B3 escrevem a regra de empate do "arredondar": aqui, meio para longe de zero
    // (docs/PARAMETROS-REGULATORIOS.md, itens 5 e 6).
    private static decimal Arredondar(decimal valor, int casas) => decimal.Round(valor, casas, MidpointRounding.AwayFromZero);

    #endregion
}
