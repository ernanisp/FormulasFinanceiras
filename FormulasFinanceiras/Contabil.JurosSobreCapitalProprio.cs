using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

// Juros sobre capital próprio (Lei 9.249/1995, art. 9º). Fontes em docs/PARAMETROS-REGULATORIOS.md,
// item 14.
public static partial class Contabil
{
    #region Juros sobre capital próprio

    /// <summary>Alíquota do IR na fonte sobre juros sobre capital próprio pagos ou creditados até 31/12/2025: 15% (0,15).</summary>
    /// <remarks>
    /// Fonte: Lei 9.249/1995, art. 9º, § 2º, na redação original. A redação de 18% da MP 694/2015 consta
    /// no Planalto como "vigência encerrada".
    /// </remarks>
    public const decimal AliquotaIRJurosSobreCapitalProprioAte2025 = 0.15m;

    /// <summary>Alíquota do IR na fonte sobre juros sobre capital próprio pagos ou creditados a partir de 01/01/2026: 17,5% (0,175).</summary>
    /// <remarks>
    /// Fonte: Lei 9.249/1995, art. 9º, § 2º, com a redação da LC 224/2025, art. 8º; efeitos a partir de
    /// 01/01/2026 pela LC 224/2025, art. 14, III.
    /// </remarks>
    public const decimal AliquotaIRJurosSobreCapitalProprioDesde2026 = 0.175m;

    /// <summary>Obtém a alíquota do IR na fonte sobre juros sobre capital próprio na data do pagamento ou do crédito.</summary>
    /// <remarks>
    /// O imposto incide "na data do pagamento ou do crédito ao beneficiário" (Lei 9.249/1995, art. 9º,
    /// § 2º): 15% até 31/12/2025 e 17,5% a partir de 01/01/2026 (LC 224/2025, arts. 8º e 14, III). A Lei
    /// 9.249 produz efeitos a partir de 01/01/1996 (art. 35). O tratamento do imposto retido (antecipação
    /// ou tributação definitiva, § 3º) depende do beneficiário e fica com quem chama.
    /// </remarks>
    /// <param name="dataPagamentoOuCredito">Data do pagamento ou do crédito ao beneficiário; a partir de 01/01/1996.</param>
    /// <returns>Alíquota do IR na fonte, em fração (0,175 = 17,5%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="dataPagamentoOuCredito"/> é anterior a 01/01/1996.</exception>
    /// <example>
    /// <code>
    /// var aliquota = Contabil.AliquotaIRJurosSobreCapitalProprio(new DateOnly(2026, 3, 31)); // 0,175
    /// </code>
    /// </example>
    public static decimal AliquotaIRJurosSobreCapitalProprio(DateOnly dataPagamentoOuCredito)
    {
        if (dataPagamentoOuCredito < InicioJurosSobreCapitalProprio)
            throw new ArgumentOutOfRangeException(nameof(dataPagamentoOuCredito), dataPagamentoOuCredito,
                $"A '{nameof(dataPagamentoOuCredito)}' precisa ser a partir de 01/01/1996, quando a Lei 9.249/1995 passou a produzir efeitos.");
        return dataPagamentoOuCredito < InicioAliquotaJurosSobreCapitalProprioDe2026
            ? AliquotaIRJurosSobreCapitalProprioAte2025
            : AliquotaIRJurosSobreCapitalProprioDesde2026;
    }

    /// <summary>Calcula o IR na fonte sobre juros sobre capital próprio.</summary>
    /// <remarks>
    /// Fórmula: <c>IR = juros × alíquota(dataPagamentoOuCredito)</c>, com a alíquota de
    /// <see cref="AliquotaIRJurosSobreCapitalProprio"/>. Sem arredondamento.
    /// </remarks>
    /// <param name="juros">Juros pagos ou creditados, em moeda; não pode ser negativo.</param>
    /// <param name="dataPagamentoOuCredito">Data do pagamento ou do crédito ao beneficiário; a partir de 01/01/1996.</param>
    /// <returns>IR retido na fonte, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="juros"/> é negativo ou <paramref name="dataPagamentoOuCredito"/> é anterior a 01/01/1996.
    /// </exception>
    /// <example>
    /// <code>
    /// var ir = Contabil.IRJurosSobreCapitalProprio(10000m, new DateOnly(2026, 3, 31)); // 1750
    /// </code>
    /// </example>
    public static decimal IRJurosSobreCapitalProprio(decimal juros, DateOnly dataPagamentoOuCredito)
    {
        Validar.NaoNegativo(juros);
        return juros * AliquotaIRJurosSobreCapitalProprio(dataPagamentoOuCredito);
    }

    /// <summary>Calcula o limite dos juros sobre capital próprio de um período.</summary>
    /// <remarks>
    /// <para>
    /// Fórmula: <c>limite = máx(0, mín(base × variaçãoTJLP, máx(lucroAntesDosJuros, lucrosAcumulados +
    /// reservasDeLucros) / 2))</c>.
    /// </para>
    /// <para>
    /// O primeiro termo é o caput do art. 9º da Lei 9.249/1995: juros "calculados sobre as contas do
    /// patrimônio líquido e limitados à variação, pro rata dia, da TJLP". O segundo vem do § 1º (redação
    /// da Lei 9.430/1996): o pagamento ou crédito depende de "lucros, computados antes da dedução dos
    /// juros, ou de lucros acumulados e reservas de lucros, em montante igual ou superior ao valor de duas
    /// vezes os juros".
    /// </para>
    /// <para>
    /// Fica a cargo de quem chama:
    /// a base, só com as contas do § 8º (capital social integralizado; reservas de capital do art. 13,
    /// § 2º, e do art. 14, parágrafo único, da Lei 6.404/1976; reservas de lucros, exceto a de incentivo
    /// fiscal do art. 195-A; ações em tesouraria, que reduzem; lucros ou prejuízos acumulados) e com os
    /// ajustes dos §§ 8º-A e 8º-B para atos entre partes dependentes, em vigor desde 01/01/2024 (§ 8º-C);
    /// a variação da TJLP no período, porque a lei diz "pro rata dia" sem fixar a convenção de contagem;
    /// e o lucro do período, porque a lei não diz se é antes ou depois do IR e da CSLL.
    /// </para>
    /// <para>
    /// Os lucros acumulados, tanto na base quanto no segundo termo, seguem a IN RFB 1.700/2017, art. 75,
    /// § 1º, VI (redação da IN RFB 2.296/2025, em vigor desde 04/12/2025): a conta é "aquela apurada no
    /// decorrer do exercício social anterior, cujos valores foram incorporados ao patrimônio líquido após
    /// o encerramento desse período, momento a partir do qual poderão ser utilizados como base de cálculo
    /// dos juros sobre o capital próprio". O lucro do exercício em curso fica fora dessa conta; quem chama
    /// informa só o que já foi incorporado ao patrimônio líquido. A função não tem como conferir isso.
    /// </para>
    /// </remarks>
    /// <param name="baseDeCalculo">Soma das contas do patrimônio líquido do § 8º, em moeda; negativa não gera juros.</param>
    /// <param name="variacaoTJLP">Variação da TJLP no período, pro rata dia, em fração (0,07 = 7%); não pode ser negativa.</param>
    /// <param name="lucroAntesDosJuros">Lucro do período antes da dedução dos juros, em moeda (pode ser negativo).</param>
    /// <param name="lucrosAcumulados">Lucros acumulados do exercício social anterior já incorporados ao patrimônio líquido (IN RFB 1.700/2017, art. 75, § 1º, VI), em moeda (pode ser negativo).</param>
    /// <param name="reservasDeLucros">Reservas de lucros, em moeda.</param>
    /// <returns>Maior valor de juros sobre capital próprio dedutível e pagável no período, em moeda; nunca negativo.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="variacaoTJLP"/> é negativa.</exception>
    /// <example>
    /// <code>
    /// var limite = Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0.07m, 100000m, 30000m, 20000m); // 50000
    /// </code>
    /// </example>
    public static decimal LimiteJurosSobreCapitalProprio(decimal baseDeCalculo, decimal variacaoTJLP, decimal lucroAntesDosJuros, decimal lucrosAcumulados, decimal reservasDeLucros)
    {
        Validar.NaoNegativo(variacaoTJLP);
        var limitePelaTJLP = Math.Max(baseDeCalculo, 0) * variacaoTJLP;
        var limitePeloLucro = Math.Max(lucroAntesDosJuros, lucrosAcumulados + reservasDeLucros) / 2;
        return Math.Max(0, Math.Min(limitePelaTJLP, limitePeloLucro));
    }

    private static readonly DateOnly InicioJurosSobreCapitalProprio = new(1996, 1, 1);
    private static readonly DateOnly InicioAliquotaJurosSobreCapitalProprioDe2026 = new(2026, 1, 1);

    #endregion
}
