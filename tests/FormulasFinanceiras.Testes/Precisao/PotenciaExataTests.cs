using System;
using System.Collections.Generic;
using System.Linq;
using FormulasFinanceiras.Compatibilidade;
using UnitTest_FinancialFormulas.Referencia;
using Xunit;

namespace UnitTest_FinancialFormulas.Precisao
{
    // Mudança de resultado (a), decisão 4 do docs/interno/analise.md: a potência com expoente inteiro deixa
    // de passar por Math.Pow (double, ~15 dígitos significativos) e passa a ser calculada em
    // decimal por quadrados sucessivos.
    //
    // Fonte do valor correto: a própria definição da fórmula, calculada em aritmética racional
    // exata (Referencia/Racional.cs, BigInteger), sem nenhum arredondamento. Exigimos 20 dígitos
    // significativos; a implementação original (via double) só garante 15 e falha aqui.
    public class PotenciaExataTests
    {
        private const int DigitosExigidos = 20;

        private static readonly Racional Um = 1;

        private static Racional Fator(decimal taxa, int n) => (Um + taxa).Potencia(n);

        private static Racional ParcelaExata(decimal vp, decimal i, int n) => (Racional)i * vp / (Um - Fator(i, -n));

        private static readonly Dictionary<string, (Func<decimal> Obtido, Func<Racional> Exato)> Casos =
            new Dictionary<string, (Func<decimal>, Func<Racional>)>
            {
                ["CalcFutureValue(1e9; 1%; 360)"] = (
                    () => GeneralFinanceFormulas.CalcFutureValue(1_000_000_000m, 0.01m, 360),
                    () => (Racional)1_000_000_000m * Fator(0.01m, 360)),
                ["CalcFutureValueFactor(4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcFutureValueFactor(0.04m, 10),
                    () => Fator(0.04m, 10)),
                ["CalcPresentValue(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcPresentValue(1000m, 0.04m, 10),
                    () => (Racional)1000m / Fator(0.04m, 10)),
                ["CalcPresentValueFactor(4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcPresentValueFactor(0.04m, 10),
                    () => Um / Fator(0.04m, 10)),
                ["CalcLoanPayment(250000,55; 1%; 360)"] = (
                    () => BankingFormulas.CalcLoanPayment(250_000.55m, 0.01m, 360),
                    () => ParcelaExata(250_000.55m, 0.01m, 360)),
                ["CalcAnnuityPaymentPresentValue(250000,55; 1%; 360)"] = (
                    () => GeneralFinanceFormulas.CalcAnnuityPaymentPresentValue(250_000.55m, 0.01m, 360),
                    () => ParcelaExata(250_000.55m, 0.01m, 360)),
                ["CalcEquivalentAnnualAnnuity(1000; 4%; 10)"] = (
                    () => CorporateFormulas.CalcEquivalentAnnualAnnuity(1000m, 0.04m, 10),
                    () => ParcelaExata(1000m, 0.04m, 10)),
                ["CalcPresentValueOfAnnuity(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcPresentValueOfAnnuity(1000m, 0.04m, 10),
                    () => (Racional)1000m * (Um - Fator(0.04m, -10)) / 0.04m),
                ["CalcPresentValueAnnuityFactor(4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcPresentValueAnnuityFactor(0.04m, 10),
                    () => (Um - Fator(0.04m, -10)) / 0.04m),
                ["CalcFutureValueOfAnnuity(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcFutureValueOfAnnuity(1000m, 0.04m, 10),
                    () => (Racional)1000m * (Fator(0.04m, 10) - Um) / 0.04m),
                ["CalcAnnuityPaymentFutureValue(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcAnnuityPaymentFutureValue(1000m, 0.04m, 10),
                    () => (Racional)0.04m * 1000m / (Fator(0.04m, 10) - Um)),
                ["CalcPresentValueOfAnnuityDue(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcPresentValueOfAnnuityDue(1000m, 0.04m, 10),
                    () => (Racional)1000m + (Racional)1000m * (Um - Fator(0.04m, -9)) / 0.04m),
                ["CalcFutureValueOfAnnuityDue(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcFutureValueOfAnnuityDue(1000m, 0.04m, 10),
                    () => (Um + 0.04m) * 1000m * (Fator(0.04m, 10) - Um) / 0.04m),
                ["CalcAnnuityDuePaymentUsingPresentValue(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcAnnuityDuePaymentUsingPresentValue(1000m, 0.04m, 10),
                    () => ParcelaExata(1000m, 0.04m, 10) / (Um + 0.04m)),
                ["CalcAnnuityDuePaymentUsingFutureValue(1000; 4%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcAnnuityDuePaymentUsingFutureValue(1000m, 0.04m, 10),
                    () => (Racional)1000m * 0.04m / (Fator(0.04m, 10) - Um) / (Um + 0.04m)),
                ["CalcBalloonLoanPayment(10000; 2000; 4%; 10)"] = (
                    () => BankingFormulas.CalcBalloonLoanPayment(10_000m, 2_000m, 0.04m, 10),
                    () => ((Racional)10_000m - (Racional)2_000m / Fator(0.04m, 10)) * 0.04m / (Um - Fator(0.04m, -10))),
                ["CalcRemainingBalanceOnLoan(10000; 1000; 4%; 5)"] = (
                    () => BankingFormulas.CalcRemainingBalanceOnLoan(10_000m, 1_000m, 0.04m, 5),
                    () => (Racional)10_000m * Fator(0.04m, 5) - (Racional)1_000m * (Fator(0.04m, 5) - Um) / 0.04m),
                ["CalcBalloonBalanceOfLoan(10000; 1000; 4%; 5)"] = (
                    () => BankingFormulas.CalcBalloonBalanceOfLoan(10_000m, 1_000m, 0.04m, 5),
                    () => (Racional)10_000m * Fator(0.04m, 5) - (Racional)1_000m * (Fator(0.04m, 5) - Um) / 0.04m),
                ["CalcCompoundInterest(1000; 7%; 10)"] = (
                    () => BankingFormulas.CalcCompoundInterest(1000m, 0.07m, 10),
                    () => (Racional)1000m * (Fator(0.07m, 10) - Um)),
                ["CalcAnnualPercentageYield(12%; 12)"] = (
                    () => BankingFormulas.CalcAnnualPercentageYield(0.12m, 12),
                    () => Fator(0.01m, 12) - Um),
                // O golden master pegou este: o 1.3.1 erra a partir do 13º dígito (cancelamento em "− 1").
                ["CalcAnnualPercentageYield(4%; 360)"] = (
                    () => BankingFormulas.CalcAnnualPercentageYield(0.04m, 360),
                    () => (Um + (Racional)0.04m / 360).Potencia(360) - Um),
                ["CalcHoldingPeriodReturn(1%; 12)"] = (
                    () => StocksBondsFormulas.CalcHoldingPeriodReturn(0.01m, 12m),
                    () => Fator(0.01m, 12) - Um),
                ["CalcZeroCouponBondValue(1000; 10%; 10)"] = (
                    () => StocksBondsFormulas.CalcZeroCouponBondValue(1000m, 0.1m, 10),
                    () => (Racional)1000m / Fator(0.1m, 10)),
                ["CalcNetPresentValue(100000; fluxos; 4%)"] = (
                    () => CorporateFormulas.CalcNetPresentValue(100_000m, new[] { 35_000m, 55_000m, 45_000m, 20_000m, 5_000m }, 0.04m),
                    () => new[] { 35_000m, 55_000m, 45_000m, 20_000m, 5_000m }
                        .Select((fluxo, t) => (Racional)fluxo / Fator(0.04m, t + 1))
                        .Aggregate(-(Racional)100_000m, (soma, parcela) => soma + parcela)),
                ["CalcFutureValueOfGrowingAnnuity(1000; 4%; 3%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcFutureValueOfGrowingAnnuity(1000m, 0.04m, 0.03m, 10),
                    () => (Racional)1000m * (Fator(0.04m, 10) - Fator(0.03m, 10)) / ((Racional)0.04m - 0.03m)),
                ["CalcPresentValueOfGrowingAnnuity(1000; 4%; 3%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcPresentValueOfGrowingAnnuity(1000m, 0.04m, 0.03m, 10),
                    () => (Racional)1000m / ((Racional)0.04m - 0.03m) * (Um - (Fator(0.03m, 1) / Fator(0.04m, 1)).Potencia(10))),
                ["CalcGrowingAnnuityPaymentFromPresentValue(1000; 4%; 3%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcGrowingAnnuityPaymentFromPresentValue(1000m, 0.04m, 0.03m, 10),
                    () => (Racional)1000m * ((Racional)0.04m - 0.03m) / (Um - (Fator(0.03m, 1) / Fator(0.04m, 1)).Potencia(10))),
                ["CalcGrowingAnnuityPaymentFromFutureValue(1000; 4%; 3%; 10)"] = (
                    () => GeneralFinanceFormulas.CalcGrowingAnnuityPaymentFromFutureValue(1000m, 0.04m, 0.03m, 10),
                    () => (Racional)1000m * ((Racional)0.04m - 0.03m) / (Fator(0.04m, 10) - Fator(0.03m, 10))),
            };

        public static TheoryData<string> Nomes() => new TheoryData<string>(Casos.Keys.OrderBy(k => k, StringComparer.Ordinal));

        [Theory]
        [MemberData(nameof(Nomes))]
        public void PotenciaInteira_TemPrecisaoDe20Digitos(string caso)
        {
            var (obtido, exato) = Casos[caso];
            var valor = obtido();
            var referencia = exato();
            Assert.True(referencia.Aproxima(valor, DigitosExigidos),
                $"{caso}: obtido {valor}, exato ≈ {referencia}");
        }
    }
}
