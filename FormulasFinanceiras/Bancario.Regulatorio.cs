using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

// CET, IOF de crédito, encargos de boleto em atraso e antecipação de recebíveis.
public static partial class Bancario
{
    /// <summary>
    /// Custo Efetivo Total anual: a TIR anual do fluxo de caixa do crédito, com todos os valores
    /// recebidos e pagos pelo cliente, arredondada para 2 casas em percentual (4 casas na fração).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Fonte: Res. CMN 4.881/2020, arts. 3º e 4º. A fórmula do art. 4º desconta cada valor por
    /// <c>(dj − d0)/365</c>, com os intervalos em dias corridos, igual ao <see cref="AnaliseInvestimentos.XTIR"/>
    /// (conferido no texto oficial em 01/10/2026). O parágrafo único manda divulgar a taxa anual com
    /// 2 casas decimais pelas regras da NBR 5891 (ABNT). <b>A regra de empate da NBR 5891 não foi
    /// conferida</b> (<c>docs/PARAMETROS-REGULATORIOS.md</c>, item 2), então o modo de arredondamento
    /// continua parâmetro obrigatório: quem divulga o CET precisa escolher o modo que a norma pede.
    /// Cópias de terceiros da edição de 2014 indicam arredondar ao par (<see cref="MidpointRounding.ToEven"/>),
    /// mas a vigência dessa edição também não foi confirmada. O modo só muda o resultado num empate
    /// exato, como 12,345% (12,34% com <c>ToEven</c>, 12,35% com <c>AwayFromZero</c>).
    /// O fluxo deve conter todos os valores cobrados do cliente (amortizações, juros, tarifas, tributos,
    /// seguros e qualquer outro custo vinculado à operação, art. 4º, II), e o valor liberado deve vir
    /// já deduzido das despesas e tarifas pagas antecipadamente (art. 4º, I).
    /// </para>
    /// <para>
    /// O fluxo entra como o cliente o vive: o valor liberado com um sinal e tarifas, seguros,
    /// tributos e parcelas com o sinal oposto. Indexadores variáveis não entram como previsão.
    /// </para>
    /// </remarks>
    /// <param name="fluxos">Fluxo de caixa do crédito, em moeda, com o valor liberado num sinal e os pagamentos no sinal oposto; ao menos dois valores, com um positivo e um negativo.</param>
    /// <param name="datas">Data de cada fluxo, na mesma ordem e com o mesmo tamanho de <paramref name="fluxos"/>; nenhuma anterior à primeira.</param>
    /// <param name="modoDeArredondamento">Modo de arredondamento das 4 casas da fração; sem padrão, quem chama escolhe.</param>
    /// <returns>O CET anual, em fração com 4 casas (0,10 = 10,00% a.a.).</returns>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> tem menos de dois valores ou não tem ao menos um positivo e um negativo, os tamanhos de <paramref name="fluxos"/> e <paramref name="datas"/> diferem, alguma data é anterior à primeira, ou a taxa não converge (ver <see cref="AnaliseInvestimentos.XTIR"/>).</exception>
    /// <example>
    /// <code>
    /// var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) };
    /// decimal cet = Bancario.CET(new[] { 1000m, -1100m }, datas, MidpointRounding.AwayFromZero); // 0,10
    /// </code>
    /// </example>
    public static decimal CET(ReadOnlySpan<decimal> fluxos, ReadOnlySpan<DateOnly> datas, MidpointRounding modoDeArredondamento) =>
        Math.Round(AnaliseInvestimentos.XTIR(fluxos, datas), 4, modoDeArredondamento);

    /// <summary>
    /// IOF de uma operação de crédito com pagamento único: <c>principal × (alíquota diária ×
    /// min(dias, 365) + alíquota adicional)</c>.
    /// </summary>
    /// <remarks>
    /// Fonte: Decreto 6.306/2007, art. 7º. As alíquotas variam por tipo de tomador e por data do fato
    /// gerador. Na ADC 96, em 16/07/2025, o relator do STF restabeleceu a eficácia do Decreto 12.499/2025
    /// (ad referendum do Plenário, com efeitos desde a edição) e manteve suspensa só a redação de 2025
    /// dos §§ 15, 23 e 24 do art. 7º, que tratam do "risco sacado". Em 29/10/2026 o portal do STF não
    /// mostra referendo do Plenário nem julgamento de mérito (<c>docs/PARAMETROS-REGULATORIOS.md</c>, item 1). Por isso as duas alíquotas são parâmetros
    /// obrigatórios, sem padrão. O teto de 365 dias vale quando a base não é a soma de saldos diários
    /// (art. 7º, §1º).
    /// </remarks>
    /// <param name="principal">Valor do principal da operação, em moeda; não pode ser negativo.</param>
    /// <param name="diasDoPrazo">Prazo da operação, em dias corridos; não pode ser negativo (acima de 365, vale 365).</param>
    /// <param name="aliquotaDiaria">Alíquota diária, em fração por dia (0,000082 = 0,0082% ao dia); não pode ser negativa.</param>
    /// <param name="aliquotaAdicional">Alíquota adicional, em fração do principal (0,0038 = 0,38%); não pode ser negativa.</param>
    /// <returns>O valor do IOF, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="principal"/>, <paramref name="diasDoPrazo"/>, <paramref name="aliquotaDiaria"/> ou <paramref name="aliquotaAdicional"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // 10.000 × (0,000082 × 30 + 0,0038)
    /// decimal iof = Bancario.IOFCredito(10000m, 30, 0.000082m, 0.0038m); // 62,6
    /// </code>
    /// </example>
    public static decimal IOFCredito(decimal principal, int diasDoPrazo, decimal aliquotaDiaria, decimal aliquotaAdicional)
    {
        Validar.NaoNegativo(principal);
        Validar.NaoNegativo(diasDoPrazo);
        Validar.NaoNegativo(aliquotaDiaria);
        Validar.NaoNegativo(aliquotaAdicional);
        return principal * ((aliquotaDiaria * Math.Min(diasDoPrazo, 365)) + aliquotaAdicional);
    }

    /// <summary>
    /// IOF de um crédito pago em parcelas: a alíquota diária incide sobre cada principal amortizado,
    /// pelo prazo até a sua parcela, e a adicional sobre o principal total.
    /// </summary>
    /// <remarks>
    /// IOF = Σ (principal amortizado k × alíquota diária × min(dias k, 365)) + (Σ principais amortizados) × alíquota adicional.
    /// Mesmas ressalvas de <see cref="IOFCredito"/>.
    /// </remarks>
    /// <param name="principaisAmortizados">Principal amortizado em cada parcela, em moeda; nenhum pode ser negativo.</param>
    /// <param name="diasAteCadaParcela">Dias corridos entre a liberação e cada parcela, na mesma ordem e com o mesmo tamanho de <paramref name="principaisAmortizados"/>; nenhum pode ser negativo.</param>
    /// <param name="aliquotaDiaria">Alíquota diária, em fração por dia (0,000082 = 0,0082% ao dia); não pode ser negativa.</param>
    /// <param name="aliquotaAdicional">Alíquota adicional, em fração do principal total (0,0038 = 0,38%); não pode ser negativa.</param>
    /// <returns>O valor total do IOF, em moeda.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="principaisAmortizados"/> e <paramref name="diasAteCadaParcela"/> têm tamanhos diferentes.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="aliquotaDiaria"/>, <paramref name="aliquotaAdicional"/>, algum principal amortizado ou algum prazo em dias é negativo.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // 5.000 × 0,000082 × 30 + 5.000 × 0,000082 × 60 + 10.000 × 0,0038 = 12,3 + 24,6 + 38
    /// decimal iof = Bancario.IOFCreditoParcelado(new[] { 5000m, 5000m }, new[] { 30, 60 }, 0.000082m, 0.0038m); // 74,9
    /// </code>
    /// </example>
    public static decimal IOFCreditoParcelado(ReadOnlySpan<decimal> principaisAmortizados, ReadOnlySpan<int> diasAteCadaParcela, decimal aliquotaDiaria, decimal aliquotaAdicional)
    {
        try
        {
            Validar.Argumento(principaisAmortizados.Length == diasAteCadaParcela.Length, nameof(diasAteCadaParcela),
                $"'{nameof(principaisAmortizados)}' e '{nameof(diasAteCadaParcela)}' precisam ter o mesmo tamanho.");
            Validar.NaoNegativo(aliquotaDiaria);
            Validar.NaoNegativo(aliquotaAdicional);
            var iof = 0m;
            var principalTotal = 0m;
            for (var i = 0; i < principaisAmortizados.Length; i++)
            {
                Validar.NaoNegativo(principaisAmortizados[i], nameof(principaisAmortizados));
                Validar.NaoNegativo(diasAteCadaParcela[i], nameof(diasAteCadaParcela));
                iof += principaisAmortizados[i] * aliquotaDiaria * Math.Min(diasAteCadaParcela[i], 365);
                principalTotal += principaisAmortizados[i];
            }
            return iof + (principalTotal * aliquotaAdicional);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>
    /// Valor de um boleto pago em atraso: multa única mais juros simples pro rata dia sobre o valor.
    /// </summary>
    /// <remarks>
    /// Multa, juros e o mês de 30 dias vêm do contrato ou do beneficiário, não de norma geral: a multa
    /// e a taxa de juros são obrigatórias. Sem atraso, o valor não muda.
    /// Valor = Nominal × (1 + multa + taxa mensal / 30 × dias de atraso).
    /// </remarks>
    /// <param name="valorNominal">Valor nominal do boleto, em moeda; não pode ser negativo.</param>
    /// <param name="diasDeAtraso">Dias corridos de atraso; não pode ser negativo. Com zero, devolve o valor nominal.</param>
    /// <param name="percentualMulta">Multa única, em fração do valor nominal (0,02 = 2%); não pode ser negativa.</param>
    /// <param name="taxaJurosMensal">Taxa de juros simples ao mês, em fração (0,01 = 1% a.m.); não pode ser negativa.</param>
    /// <returns>O valor a pagar, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="valorNominal"/>, <paramref name="diasDeAtraso"/>, <paramref name="percentualMulta"/> ou <paramref name="taxaJurosMensal"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // 1.000 + 2% de multa (20) + 1% a.m. pro rata por 10 dias (3,3333...)
    /// decimal valor = Bancario.ValorBoletoEmAtraso(1000m, 10, 0.02m, 0.01m); // 1023,3333... (4 casas: 1023,3333)
    /// </code>
    /// </example>
    public static decimal ValorBoletoEmAtraso(decimal valorNominal, int diasDeAtraso, decimal percentualMulta, decimal taxaJurosMensal)
    {
        Validar.NaoNegativo(valorNominal);
        Validar.NaoNegativo(diasDeAtraso);
        Validar.NaoNegativo(percentualMulta);
        Validar.NaoNegativo(taxaJurosMensal);
        if (diasDeAtraso == 0)
            return valorNominal;
        return valorNominal * (1 + percentualMulta + (taxaJurosMensal / 30 * diasDeAtraso));
    }

    /// <summary>
    /// Valor líquido recebido ao antecipar recebíveis: cada título descontado a juros compostos pela
    /// taxa mensal, com o prazo em dias sobre um mês de 30 dias, menos a tarifa.
    /// </summary>
    /// <remarks>
    /// Líquido = Σ Vk / (1 + i)^(dias k / 30) − Tarifa. Títulos com vencimento hoje (0 dia) não são
    /// descontados. Os valores dos títulos não são validados.
    /// </remarks>
    /// <param name="valores">Valor de face de cada título, em moeda.</param>
    /// <param name="diasAteVencimento">Dias corridos até o vencimento de cada título, na mesma ordem e com o mesmo tamanho de <paramref name="valores"/>; nenhum pode ser negativo.</param>
    /// <param name="taxaMensal">Taxa de desconto ao mês, em fração (0,02 = 2% a.m.); precisa ser maior que −1.</param>
    /// <param name="tarifa">Tarifa cobrada na operação, em moeda; não pode ser negativa.</param>
    /// <returns>O valor líquido recebido, em moeda.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="valores"/> e <paramref name="diasAteVencimento"/> têm tamanhos diferentes.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaMensal"/> é menor ou igual a −1 (−100%), <paramref name="tarifa"/> é negativa, ou algum prazo em <paramref name="diasAteVencimento"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto não cabe em <see cref="decimal"/> (taxa perto de −100% com prazos longos).</exception>
    /// <example>
    /// <code>
    /// // vencimento hoje: sem desconto
    /// decimal liquido = Bancario.AntecipacaoDeRecebiveis(new[] { 1000m }, new[] { 0 }, 0.05m); // 1000
    /// </code>
    /// </example>
    public static decimal AntecipacaoDeRecebiveis(ReadOnlySpan<decimal> valores, ReadOnlySpan<int> diasAteVencimento, decimal taxaMensal, decimal tarifa = 0)
    {
        try
        {
            Validar.Argumento(valores.Length == diasAteVencimento.Length, nameof(diasAteVencimento),
                $"'{nameof(valores)}' e '{nameof(diasAteVencimento)}' precisam ter o mesmo tamanho.");
            Validar.TaxaComposta(taxaMensal);
            Validar.NaoNegativo(tarifa);
            var liquido = 0m;
            for (var i = 0; i < valores.Length; i++)
            {
                Validar.NaoNegativo(diasAteVencimento[i], nameof(diasAteVencimento));
                liquido += MatematicaDecimal.DividirPorFator(valores[i], MatematicaDecimal.Potencia(1 + taxaMensal, diasAteVencimento[i] / 30m));
            }
            return liquido - tarifa;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Taxa mensal efetiva de uma antecipação: o que saiu de valor de face contra o que entrou.</summary>
    /// <remarks>Taxa = (Valor de face / Valor líquido)^(30 / prazo médio em dias) − 1, em juros compostos sobre um mês de 30 dias.</remarks>
    /// <param name="valorDeFace">Valor de face total dos títulos, em moeda; precisa ser maior que zero.</param>
    /// <param name="valorLiquido">Valor líquido recebido, em moeda; precisa ser maior que zero.</param>
    /// <param name="prazoMedioEmDias">Prazo médio até o vencimento, em dias corridos; precisa ser maior que zero.</param>
    /// <returns>A taxa efetiva mensal, em fração (0,1 = 10% a.m.).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="valorDeFace"/>, <paramref name="valorLiquido"/> ou <paramref name="prazoMedioEmDias"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // (1100 / 1000)^(30 / 30) − 1
    /// decimal taxa = Bancario.TaxaEfetivaDeAntecipacao(1100m, 1000m, 30m); // 0,1
    /// </code>
    /// </example>
    public static decimal TaxaEfetivaDeAntecipacao(decimal valorDeFace, decimal valorLiquido, decimal prazoMedioEmDias)
    {
        Validar.MaiorQueZero(valorDeFace);
        Validar.MaiorQueZero(valorLiquido);
        Validar.MaiorQueZero(prazoMedioEmDias);
        return MatematicaDecimal.Potencia(valorDeFace / valorLiquido, 30 / prazoMedioEmDias) - 1;
    }
}
