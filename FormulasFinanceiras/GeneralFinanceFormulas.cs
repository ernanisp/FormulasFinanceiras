using System;
using System.Collections.Generic;
using FormulasFinanceiras;

namespace FormulasFinanceiras.Compatibilidade
{
    /// <summary>
    /// A collection of methods for solving General-Finance-focused Finance/Accounting equations.
    /// </summary>
    public static class GeneralFinanceFormulas
    {
        /// <summary>
        /// Calculates Future Value of Annuity from Periodic Payment, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="periodicPayment">Periodic Payment</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Future Value of Annuity</returns>
        [Obsolete("Use MatematicaFinanceira.ValorFuturoSerieUniforme.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFutureValueOfAnnuity(decimal periodicPayment, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorFuturoSerieUniforme(periodicPayment, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Future Value of Annuity with Continuous Compounding from Cash Flow, Rate and Time
        /// </summary>
        /// <param name="cashFlow">Cash Flow</param>
        /// <param name="rate">Rate</param>
        /// <param name="time">Time</param>
        /// <returns>Decimal value for Future Value of Annuity with Continuous Compounding</returns>
        [Obsolete("Use MatematicaFinanceira.ValorFuturoSerieCapitalizacaoContinua.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFutureValueOfAnnuityWithContinuousCompounding(decimal cashFlow, decimal rate, decimal time)
        {
            return MatematicaFinanceira.ValorFuturoSerieCapitalizacaoContinua(cashFlow, rate, time);
        }

        /// <summary>
        /// Calculates Number of Periods for Future Value of Annuity from Future Value of Annuity, Rate and Payment
        /// </summary>
        /// <param name="futureValueOfAnnuity">Future Value of Annuity</param>
        /// <param name="rate">Rate</param>
        /// <param name="payment">Payment</param>
        /// <returns>Decimal value for Number of Periods for Future Value of Annuity</returns>
        [Obsolete("Use MatematicaFinanceira.NumeroPeriodosSeriePorValorFuturo.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcNumberOfPeriodsForFutureValueOfAnnuity(decimal futureValueOfAnnuity, decimal rate, decimal payment)
        {
            return MatematicaFinanceira.NumeroPeriodosSeriePorValorFuturo(futureValueOfAnnuity, rate, payment);
        }

        /// <summary>
        /// Calculates Present Value Annuity Payment from Present Value, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Present Value Annuity Payment</returns>
        [Obsolete("Use MatematicaFinanceira.PagamentoPorValorPresente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAnnuityPaymentPresentValue(decimal presentValue, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.PagamentoPorValorPresente(presentValue, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Future Value Annuity Payment from Future Value, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="futureValue">Future Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Future Value Annuity Payment</returns>
        [Obsolete("Use MatematicaFinanceira.PagamentoPorValorFuturo.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAnnuityPaymentFutureValue(decimal futureValue, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.PagamentoPorValorFuturo(futureValue, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Number of Periods for Present Value of Annuity from Present Value of Annuity, Rate and Payment
        /// </summary>
        /// <param name="presentValueOfAnnuity">Present Value of Annuity</param>
        /// <param name="rate">Rate</param>
        /// <param name="payment">Payment</param>
        /// <returns>Decimal value for Number of Periods for Present Value of Annuity</returns>
        [Obsolete("Use MatematicaFinanceira.NumeroPeriodosSeriePorValorPresente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcNumberOfPeriodsForPresentValueOfAnnuity(decimal presentValueOfAnnuity, decimal rate, decimal payment)
        {
            return MatematicaFinanceira.NumeroPeriodosSeriePorValorPresente(presentValueOfAnnuity, rate, payment);
        }

        /// <summary>
        /// Calculates Present Value of Annuity from Periodic Payment, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="periodicPayment">Calculates Present Value of Annuity</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Present Value of Annuity</returns>
        [Obsolete("Use MatematicaFinanceira.ValorPresenteSerieUniforme.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValueOfAnnuity(decimal periodicPayment, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorPresenteSerieUniforme(periodicPayment, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Average Collection Period from Receivables Turnover
        /// </summary>
        /// <param name="receivableTurnover">Receivables Turnover</param>
        /// <returns>Decimal value for Average Collection Period</returns>
        [Obsolete("Use IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAverageCollectionPeriod(decimal receivableTurnover)
        {
            return IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro(receivableTurnover, BaseDias.Corridos365);
        }

        /// <summary>
        /// Calculates Present Value Annuity Factor from Rate per Period and Number of Periods
        /// </summary>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Present Value Annuity Factor</returns>
        [Obsolete("Use MatematicaFinanceira.FatorValorPresenteSerie.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValueAnnuityFactor(decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.FatorValorPresenteSerie(ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Present Value of Annuity Due from Periodic Payment, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="periodicPayment">Periodic Payment</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Present Value of Annuity Due</returns>
        [Obsolete("Use MatematicaFinanceira.ValorPresenteSerieAntecipada.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValueOfAnnuityDue(decimal periodicPayment, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorPresenteSerieAntecipada(periodicPayment, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Future Value of Annuity Due from Periodic Payment, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="periodicPayment">Periodic Payment</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Future Value of Annuity Due</returns>
        [Obsolete("Use MatematicaFinanceira.ValorFuturoSerieAntecipada.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFutureValueOfAnnuityDue(decimal periodicPayment, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorFuturoSerieAntecipada(periodicPayment, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Annuity Due Payment using Present Value from Present Value, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">number of Periods</param>
        /// <returns>Decimal value for Annuity Due Payment using Present Value</returns>
        [Obsolete("Use MatematicaFinanceira.PagamentoAntecipadoPorValorPresente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAnnuityDuePaymentUsingPresentValue(decimal presentValue, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.PagamentoAntecipadoPorValorPresente(presentValue, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Annuity Due Payment using Future Value from Future Value, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="futureValue">Future Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">number of Periods</param>
        /// <returns>Decimal value for Annuity Due Payment using Future Value</returns>
        [Obsolete("Use MatematicaFinanceira.PagamentoAntecipadoPorValorFuturo.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAnnuityDuePaymentUsingFutureValue(decimal futureValue, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.PagamentoAntecipadoPorValorFuturo(futureValue, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Doubling Time from Rate of Return
        /// </summary>
        /// <param name="rateOfReturn">Rate of Return</param>
        /// <returns>Decimal value for Doubling Time</returns>
        [Obsolete("Use MatematicaFinanceira.TempoDuplicacao.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDoublingTime(decimal rateOfReturn)
        {
            return MatematicaFinanceira.TempoDuplicacao(rateOfReturn);
        }

        /// <summary>
        /// Calculates Doubling Time with Continuous Compounding from Rate
        /// </summary>
        /// <param name="rate">Rate</param>
        /// <returns>Decimal value for Doubling Time with Continuous Compounding</returns>
        [Obsolete("Use MatematicaFinanceira.TempoDuplicacaoCapitalizacaoContinua.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDoublingTimeWithContinuousCompounding(decimal rate)
        {
            return MatematicaFinanceira.TempoDuplicacaoCapitalizacaoContinua(rate);
        }

        /// <summary>
        /// Calculates Doubling Time For Simple Interest
        /// </summary>
        /// <param name="rate">Rate</param>
        /// <returns>Decimal value for Doubling Time</returns>
        [Obsolete("Use MatematicaFinanceira.TempoDuplicacaoJurosSimples.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDoublingTimeForSimpleInterest(decimal rate)
        {
            return MatematicaFinanceira.TempoDuplicacaoJurosSimples(rate);
        }

        /// <summary>
        /// Calculates Future Value from Initial Cash Flow, Rate of Return and Number of Periods
        /// </summary>
        /// <param name="initialCashFlow">Initial Cash Flow</param>
        /// <param name="rateOfReturn">Rate of Return</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Future Value</returns>
        [Obsolete("Use MatematicaFinanceira.ValorFuturo.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFutureValue(decimal initialCashFlow, decimal rateOfReturn, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorFuturo(initialCashFlow, rateOfReturn, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Future Value with Continuous Compounding from Present Value, Rate and Time
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="rate">Rate</param>
        /// <param name="time">Time</param>
        /// <returns>Decimal value for Future Value with Continuous Compounding</returns>
        [Obsolete("Use MatematicaFinanceira.ValorFuturoCapitalizacaoContinua.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFutureValueWithContinuousCompounding(decimal presentValue, decimal rate, decimal time)
        {
            return MatematicaFinanceira.ValorFuturoCapitalizacaoContinua(presentValue, rate, time);
        }

        /// <summary>
        /// Calculates Future Value Factor from Rate per Period and Number of Periods
        /// </summary>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Future Value Factor</returns>
        [Obsolete("Use MatematicaFinanceira.FatorValorFuturo.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFutureValueFactor(decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.FatorValorFuturo(ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Future Value of Growing Annuity from First Payment, Rate per Period, Growth Rate and Number of Periods
        /// </summary>
        /// <param name="firstPayment">First Payment</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="growthRate">Growth Rate</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Future Value of Growing Annuity</returns>
        [Obsolete("Use MatematicaFinanceira.ValorFuturoSerieCrescente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFutureValueOfGrowingAnnuity(decimal firstPayment, decimal ratePerPeriod, decimal growthRate, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorFuturoSerieCrescente(firstPayment, ratePerPeriod, growthRate, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Growing Annuity Payment from Present Value from Present value, Rate per Period, Growth Rate and Number of Periods
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="growthRate">Growth Rate</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Growing Annuity Payment</returns>
        [Obsolete("Use MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorPresente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcGrowingAnnuityPaymentFromPresentValue(decimal presentValue, decimal ratePerPeriod, decimal growthRate, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorPresente(presentValue, ratePerPeriod, growthRate, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Growing Annuity Payment from Future Value from Future Value, Rate per Period, Growth Rate and Number of Periods
        /// </summary>
        /// <param name="futureValue">Future Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="growthRate">Growth Rate</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Growing Annuity Payment</returns>
        [Obsolete("Use MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorFuturo.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcGrowingAnnuityPaymentFromFutureValue(decimal futureValue, decimal ratePerPeriod, decimal growthRate, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorFuturo(futureValue, ratePerPeriod, growthRate, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Present Value of Growing Annuity from First Payment, Rate per Period, Growth Rate and Number of Periods
        /// </summary>
        /// <param name="firstPayment">First Payment</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="growthRate">Growth Rate</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Present Value of Growing Annuity</returns>
        [Obsolete("Use MatematicaFinanceira.ValorPresenteSerieCrescente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValueOfGrowingAnnuity(decimal firstPayment, decimal ratePerPeriod, decimal growthRate, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorPresenteSerieCrescente(firstPayment, ratePerPeriod, growthRate, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Present Value of Growing Perpetuity from Dividend or Coupon at First Period, Discount Rate and Growth Rate
        /// </summary>
        /// <param name="dividendOrCouponAtFirstPeriod">Dividend or Coupon at First Period</param>
        /// <param name="discountRate">Discount Rate</param>
        /// <param name="growthRate">Growth Rate</param>
        /// <returns>Decimal value for Present Value of Growing Perpetuity</returns>
        [Obsolete("Use MatematicaFinanceira.ValorPresentePerpetuidadeCrescente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValueOfGrowingPerpetuity(decimal dividendOrCouponAtFirstPeriod, decimal discountRate, decimal growthRate)
        {
            return MatematicaFinanceira.ValorPresentePerpetuidadeCrescente(dividendOrCouponAtFirstPeriod, discountRate, growthRate);
        }
        /// <summary>
        /// Calculates Number of Periods for Present Value to reach Future Value from Future Value, Present Value and Rate per Period
        /// </summary>
        /// <param name="futureValue">Future Value</param>
        /// <param name="presentValue">Present Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <returns>Decimal value for Number of Periods for Present Value to reach Future Value</returns>
        [Obsolete("Use MatematicaFinanceira.NumeroPeriodos (atenção: a nova ordem dos argumentos é valorPresente, valorFuturo, taxa).", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcNumberOfPeriodsForPresentValueToReachFutureValue(decimal futureValue, decimal presentValue, decimal ratePerPeriod)
        {
            return MatematicaFinanceira.NumeroPeriodos(presentValue, futureValue, ratePerPeriod);
        }

        /// <summary>
        /// Calculates Present Value of Perpetuity from Dividend or Coupon per Period and Discount Rate
        /// </summary>
        /// <param name="dividendOrCouponPerPeriod">Dividend or Coupon per Period</param>
        /// <param name="discountRate">Discount Rate</param>
        /// <returns>Decimal value for Present Value of Perpetuity</returns>
        [Obsolete("Use MatematicaFinanceira.ValorPresentePerpetuidade.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValueOfPerpetuity(decimal dividendOrCouponPerPeriod, decimal discountRate)
        {
            return MatematicaFinanceira.ValorPresentePerpetuidade(dividendOrCouponPerPeriod, discountRate);
        }

        /// <summary>
        /// Calculate Present Value from Cash Flow After First Period, Rate of Return and Number of Periods
        /// </summary>
        /// <param name="cashFlowAfterFirstPeriod">Cash Flow After First Period</param>
        /// <param name="rateOfReturn">Rate of return</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Present Value</returns>
        [Obsolete("Use MatematicaFinanceira.ValorPresente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValue(decimal cashFlowAfterFirstPeriod, decimal rateOfReturn, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.ValorPresente(cashFlowAfterFirstPeriod, rateOfReturn, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Present Value with Continuous Compounding from Cash Flow, Rate and Time
        /// </summary>
        /// <param name="cashFlow">Cash Flow</param>
        /// <param name="rate">Rate</param>
        /// <param name="time">Time</param>
        /// <returns>Decimal value for Present Value with Continuous Compounding</returns>
        [Obsolete("Use MatematicaFinanceira.ValorPresenteCapitalizacaoContinua.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalculatePresentValueWithContinuousCompounding(decimal cashFlow, decimal rate, decimal time)
        {
            return MatematicaFinanceira.ValorPresenteCapitalizacaoContinua(cashFlow, rate, time);
        }

        /// <summary>
        /// Calculates Present Value Factor from Rate of Return and Number of Periods
        /// </summary>
        /// <param name="rateOfReturn">Rate of Return</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Present Value Factor</returns>
        [Obsolete("Use MatematicaFinanceira.FatorValorPresente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPresentValueFactor(decimal rateOfReturn, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.FatorValorPresente(rateOfReturn, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Rule of 72 from Rate Expressed as a Whole Number
        /// </summary>
        /// <param name="rate">Rate</param>
        /// <returns>Decimal value for Rule of 72</returns>
        [Obsolete("Use MatematicaFinanceira.RegraDos72.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcRuleOf72(decimal rate)
        {
            return MatematicaFinanceira.RegraDos72(rate);
        }

        /// <summary>
        /// Calculates the Rate Required to Double from Length of Time
        /// </summary>
        /// <param name="lengthOfTime">Length of Time</param>
        /// <returns>Decimal value for Rate Required to Double</returns>
        [Obsolete("Use MatematicaFinanceira.TaxaParaDobrarRegraDos72.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcRateRequiredToDoubleByRuleOf72(decimal lengthOfTime)
        {
            return MatematicaFinanceira.TaxaParaDobrarRegraDos72(lengthOfTime);
        }

        /// <summary>
        /// Calculates Weighted Average from Relative Weights and Values
        /// </summary>
        /// <param name="relativeWeightsAndValues">Relative Weights and Values</param>
        /// <returns>Decimal value for Weighted Average</returns>
        [Obsolete("Use MatematicaFinanceira.MediaPonderada (atenção: a nova média é normalizada pela soma dos pesos).", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcWeightedAverage(ICollection<KeyValuePair<decimal, decimal>> relativeWeightsAndValues)
        {
            ArgumentNullException.ThrowIfNull(relativeWeightsAndValues);
            decimal sumTotal = 0;
            foreach (var item in relativeWeightsAndValues)
            {
                sumTotal += (item.Key * item.Value);
            }

            return sumTotal;
        }
    }
}
