using System;
using System.Collections.Generic;
using System.Linq;
using FormulasFinanceiras.Compatibilidade;
using Xunit;

namespace UnitTest_FinancialFormulas.Mudancas
{
    // Mudança de resultado (b), decisão 4 do docs/interno/analise.md: com taxa zero, as fórmulas de série
    // uniforme dividiam por zero e lançavam DivideByZeroException. Passam a devolver o limite
    // quando a taxa tende a zero, como o Excel faz.
    //
    // Fontes do valor esperado:
    // - Excel (documentação das funções VP, VF, PGTO e NPER, Microsoft Support): "se taxa for 0,
    //   então (pgto * nper) + vp + vf = 0". Sem a convenção de sinais do Excel (analise.md, A2),
    //   isso dá PGTO = VP/n, VP = VF = PGTO·n e NPER = VP/PGTO (ou VF/PGTO), séries postecipadas
    //   ou antecipadas.
    // - Limite matemático, para as duas fórmulas sem equivalente no Excel:
    //   (e^(r·t) − 1)/(e^r − 1) → t e ln(1/(1 − I·r/F))/ln(1 + r) → I/F quando r → 0.
    //
    // Além do valor, cada caso confere a continuidade: com taxa 1e-8 o resultado precisa estar a
    // menos de 0,01% do limite.
    public class TaxaZeroTests
    {
        private const decimal TaxaQuaseZero = 0.00000001m;
        private const decimal ToleranciaContinuidade = 0.0001m;

        private sealed record Caso(Func<decimal, decimal> ComTaxa, decimal Limite);

        private static readonly Dictionary<string, Caso> Casos = new Dictionary<string, Caso>
        {
            // Excel: PGTO(0; 10; −1000) = 100
            ["CalcLoanPayment(1000; 0; 10)"] = new Caso(i => BankingFormulas.CalcLoanPayment(1000m, i, 10m), 100m),
            ["CalcAnnuityPaymentPresentValue(1000; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcAnnuityPaymentPresentValue(1000m, i, 10m), 100m),
            ["CalcEquivalentAnnualAnnuity(1000; 0; 10)"] = new Caso(i => CorporateFormulas.CalcEquivalentAnnualAnnuity(1000m, i, 10m), 100m),
            // Excel: PGTO(0; 10; 0; −1000) = 100
            ["CalcAnnuityPaymentFutureValue(1000; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcAnnuityPaymentFutureValue(1000m, i, 10m), 100m),
            // Excel: PGTO(0; 10; −1000; ; 1) = 100 e PGTO(0; 10; 0; −1000; 1) = 100
            ["CalcAnnuityDuePaymentUsingPresentValue(1000; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcAnnuityDuePaymentUsingPresentValue(1000m, i, 10m), 100m),
            ["CalcAnnuityDuePaymentUsingFutureValue(1000; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcAnnuityDuePaymentUsingFutureValue(1000m, i, 10m), 100m),
            // Excel: VP(0; 10; −250) = 2500 e VF(0; 10; −250) = 2500 (tipo 0 ou 1)
            ["CalcPresentValueOfAnnuity(250; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcPresentValueOfAnnuity(250m, i, 10m), 2500m),
            ["CalcFutureValueOfAnnuity(250; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcFutureValueOfAnnuity(250m, i, 10m), 2500m),
            ["CalcPresentValueOfAnnuityDue(250; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcPresentValueOfAnnuityDue(250m, i, 10m), 2500m),
            ["CalcFutureValueOfAnnuityDue(250; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcFutureValueOfAnnuityDue(250m, i, 10m), 2500m),
            // Excel: VP(0; 10; −1) = 10
            ["CalcPresentValueAnnuityFactor(0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcPresentValueAnnuityFactor(i, 10m), 10m),
            // Excel: NPER(0; −250; 0; 1000) = 4 e NPER(0; −250; 1000) = 4
            ["CalcNumberOfPeriodsForFutureValueOfAnnuity(1000; 0; 250)"] = new Caso(i => GeneralFinanceFormulas.CalcNumberOfPeriodsForFutureValueOfAnnuity(1000m, i, 250m), 4m),
            ["CalcNumberOfPeriodsForPresentValueOfAnnuity(1000; 0; 250)"] = new Caso(i => GeneralFinanceFormulas.CalcNumberOfPeriodsForPresentValueOfAnnuity(1000m, i, 250m), 4m),
            // Excel: PGTO(0; 10; −10000; 2000) = 800 (financiamento de 10.000 com balão de 2.000)
            ["CalcBalloonLoanPayment(10000; 2000; 0; 10)"] = new Caso(i => BankingFormulas.CalcBalloonLoanPayment(10_000m, 2_000m, i, 10m), 800m),
            // Excel: VF(0; 5; 1000; −10000) = 5000 (saldo depois de 5 parcelas de 1.000)
            ["CalcRemainingBalanceOnLoan(10000; 1000; 0; 5)"] = new Caso(i => BankingFormulas.CalcRemainingBalanceOnLoan(10_000m, 1_000m, i, 5m), 5000m),
            ["CalcBalloonBalanceOfLoan(10000; 1000; 0; 5)"] = new Caso(i => BankingFormulas.CalcBalloonBalanceOfLoan(10_000m, 1_000m, i, 5m), 5000m),
            // Limite: (e^(r·t) − 1)/(e^r − 1) → t
            ["CalcFutureValueOfAnnuityWithContinuousCompounding(1000; 0; 10)"] = new Caso(i => GeneralFinanceFormulas.CalcFutureValueOfAnnuityWithContinuousCompounding(1000m, i, 10m), 10_000m),
            // Limite: ln(1/(1 − I·r/F))/ln(1 + r) → I/F (vira o payback simples)
            ["CalcDiscountedPaybackPeriod(4000; 0; 1000)"] = new Caso(i => CorporateFormulas.CalcDiscountedPaybackPeriod(4_000m, i, 1_000m), 4m),
        };

        public static TheoryData<string> Nomes() => new TheoryData<string>(Casos.Keys.OrderBy(k => k, StringComparer.Ordinal));

        [Theory]
        [MemberData(nameof(Nomes))]
        public void TaxaZero_DevolveOLimite(string caso)
        {
            var (comTaxa, limite) = Casos[caso];
            Assert.Equal(limite, comTaxa(0m));
        }

        [Theory]
        [MemberData(nameof(Nomes))]
        public void TaxaZero_EhContinuaComTaxaQuaseZero(string caso)
        {
            var (comTaxa, limite) = Casos[caso];
            var quaseZero = comTaxa(TaxaQuaseZero);
            Assert.True(Math.Abs(quaseZero - limite) <= ToleranciaContinuidade * Math.Abs(limite),
                $"{caso}: com taxa {TaxaQuaseZero} deu {quaseZero}, limite {limite}");
        }
    }
}
