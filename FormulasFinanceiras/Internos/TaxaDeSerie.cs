using System;

namespace FormulasFinanceiras.Internos;

/// <summary>
/// Taxa que iguala o valor presente de uma série uniforme com valor final a um valor dado (a conta
/// da função <c>TAXA</c> do Excel).
/// </summary>
/// <remarks>
/// Resolve VP = PMT × a(i) + VF × (1 + i)^−n para i, com a(i) = (1 − (1 + i)^−n) / i na série
/// postecipada e a(i) × (1 + i) na antecipada. Com PMT e VF não negativos (e ao menos um positivo), o
/// lado direito decresce com i e vai a infinito quando i → −1; quando i → ∞, vai a zero na série
/// postecipada e a PMT na antecipada. Há uma só raiz em (−1, ∞) quando VP passa desse limite. A raiz
/// sai por bisseção em double (~15 dígitos), entre −1 e (PMT + VF) / (VP − PMT na antecipada), porque
/// para i positivo a parte que decresce é menor que (PMT + VF) / i.
/// </remarks>
internal static class TaxaDeSerie
{
    public static decimal Resolver(decimal valorPresente, decimal pagamento, decimal valorFinal, decimal numeroPeriodos, bool antecipado = false)
    {
        if (pagamento * numeroPeriodos + valorFinal == valorPresente)
            return 0;

        double vp = (double)valorPresente, pmt = (double)pagamento, vf = (double)valorFinal, n = (double)numeroPeriodos;

        double Valor(double taxa)
        {
            var desconto = Math.Pow(1 + taxa, -n);
            var valor = 0.0;
            // Perto de −1 o desconto é infinito: o termo só entra se o coeficiente não for zero (0 × ∞ = NaN).
            if (pmt != 0)
                valor += pmt * (taxa == 0 ? n : (1 - desconto) / taxa) * (antecipado ? 1 + taxa : 1);
            if (vf != 0)
                valor += vf * desconto;
            return valor;
        }

        var limiteNoInfinito = antecipado ? pmt : 0;
        double baixo = -1, alto = Math.Max((pmt + vf) / (vp - limiteNoInfinito), double.Epsilon);
        for (var iteracao = 0; iteracao < 2000; iteracao++)
        {
            var meio = baixo + (alto - baixo) / 2;
            if (meio <= baixo || meio >= alto)
                break;
            if (Valor(meio) > vp)
                baixo = meio;
            else
                alto = meio;
        }
        return MatematicaDecimal.ParaDecimal(baixo + (alto - baixo) / 2);
    }
}
