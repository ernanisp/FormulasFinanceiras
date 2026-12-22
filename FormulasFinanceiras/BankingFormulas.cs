using System;
using FormulasFinanceiras;

namespace FormulasFinanceiras.Compatibilidade
{
    /// <summary>
    /// A collection of methods for solving Banking-focused Finance/Accounting equations.
    /// </summary>
    public static class BankingFormulas
    {
        /// <summary>
        /// Calculates Annual Percentage Yield from Stated Annual Interest Rate and Number of Times Compounded
        /// </summary>
        /// <param name="statedAnnualInterestRate">Stated Annual Interest Rate</param>
        /// <param name="numberOfTimesCompounded">Number of Times Compounded</param>
        /// <returns>Decimal value for Annual Percentage Yield</returns>
        [Obsolete("Use MatematicaFinanceira.TaxaNominalParaEfetiva.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAnnualPercentageYield(decimal statedAnnualInterestRate, decimal numberOfTimesCompounded)
        {
            return MatematicaFinanceira.TaxaNominalParaEfetiva(statedAnnualInterestRate, numberOfTimesCompounded);
        }

        /// <summary>
        /// Calculates Balloon Loan Payment from Present Value, Balloon Amount, Rate Per Period and Number of Periods
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="balloonAmount">Balloon Amount</param>
        /// <param name="ratePerPeriod">Rate Per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Balloon Loan Payment</returns>
        [Obsolete("Use Bancario.ParcelaComBalao.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcBalloonLoanPayment(decimal presentValue, decimal balloonAmount, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return Bancario.ParcelaComBalao(presentValue, balloonAmount, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Compound Interest from Principal, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="principal">Principal</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Compound Interest</returns>
        [Obsolete("Use MatematicaFinanceira.JurosCompostos.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcCompoundInterest(decimal principal, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return MatematicaFinanceira.JurosCompostos(principal, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Continuous Compounding from Principal, Rate and Time
        /// </summary>
        /// <param name="principal">Principal</param>
        /// <param name="rate">Rate</param>
        /// <param name="time">Time</param>
        /// <returns>Decimal value for Continuous Compounding</returns>
        [Obsolete("Use MatematicaFinanceira.ValorFuturoCapitalizacaoContinua.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcContinuousCompounding(decimal principal, decimal rate, decimal time)
        {
            return MatematicaFinanceira.ValorFuturoCapitalizacaoContinua(principal, rate, time);
        }

        /// <summary>
        /// Calculates Debt to Income Ratio from Monthly Debt Payments and Gross Monthly Income
        /// </summary>
        /// <param name="monthlyDebtPayments">Monthly Debt Payments</param>
        /// <param name="grossMonthlyIncome">Gross Monthly Income</param>
        /// <returns>Decimal value for Debt to Income Ratio</returns>
        [Obsolete("Use Bancario.ComprometimentoDeRenda.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDebtToIncomeRatio(decimal monthlyDebtPayments, decimal grossMonthlyIncome)
        {
            return Bancario.ComprometimentoDeRenda(monthlyDebtPayments, grossMonthlyIncome);
        }

        /// <summary>
        /// Calculates Balloon Balance of Loan from Present Value, Payment, Rate Per Payment and Number Of Payments
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="payment">Payment</param>
        /// <param name="ratePerPayment">Rate Per Payment</param>
        /// <param name="numberOfPayments">Number Of Payments</param>
        /// <returns>Decimal value for Balloon Balance of Loan</returns>
        [Obsolete("Use Bancario.SaldoDevedor.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcBalloonBalanceOfLoan(decimal presentValue, decimal payment, decimal ratePerPayment, decimal numberOfPayments)
        {
            return Bancario.SaldoDevedor(presentValue, payment, ratePerPayment, numberOfPayments);
        }

        /// <summary>
        /// Calculates Loan Payment from Present Value, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Loan Payment</returns>
        [Obsolete("Use Bancario.ParcelaPrice.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcLoanPayment(decimal presentValue, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return Bancario.ParcelaPrice(presentValue, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Remaining Balance on Loan from Present Value, Payment, Rate per Payment and Number of Payments
        /// </summary>
        /// <param name="presentValue">Present Value</param>
        /// <param name="payment">Payment</param>
        /// <param name="ratePerPayment">Rate Per Payment</param>
        /// <param name="numberOfPayments">Number Of Payments</param>
        /// <returns>Decimal value for Remaining Balance on Loan</returns>
        [Obsolete("Use Bancario.SaldoDevedor.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcRemainingBalanceOnLoan(decimal presentValue, decimal payment, decimal ratePerPayment, decimal numberOfPayments)
        {
            return Bancario.SaldoDevedor(presentValue, payment, ratePerPayment, numberOfPayments);
        }

        /// <summary>
        /// Calculates Loan to Deposit Ratio from Loans and Deposits
        /// </summary>
        /// <param name="loans">Loans</param>
        /// <param name="deposits">Deposits</param>
        /// <returns>Decimal value for Loan to Deposit Ratio</returns>
        [Obsolete("Use Bancario.EmprestimosSobreDepositos.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcLoanToDepositRatio(decimal loans, decimal deposits)
        {
            return Bancario.EmprestimosSobreDepositos(loans, deposits);
        }

        /// <summary>
        /// Calculates Loan to Value Ratio from Loan Amount and Value of Collateral
        /// </summary>
        /// <param name="loanAmount">Loan Amount</param>
        /// <param name="valueOfCollateral">Value of Collateral</param>
        /// <returns>Decimal value for Loan to Value Ratio</returns>
        [Obsolete("Use Bancario.LTV.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcLoanToValueRatio(decimal loanAmount, decimal valueOfCollateral)
        {
            return Bancario.LTV(loanAmount, valueOfCollateral);
        }

        /// <summary>
        /// Calculates Simple Interest from Principal, Rate and Time
        /// </summary>
        /// <param name="principal">Principal</param>
        /// <param name="rate">Rate</param>
        /// <param name="time">Time</param>
        /// <returns>Decimal value for Simple Interest</returns>
        [Obsolete("Use MatematicaFinanceira.JurosSimples.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcSimpleInterest(decimal principal, decimal rate, decimal time)
        {
            return MatematicaFinanceira.JurosSimples(principal, rate, time);
        }

        /// <summary>
        /// Calculates Simple Interest Rate from Principal, Interest and Time
        /// </summary>
        /// <param name="principal">Principal</param>
        /// <param name="interest">Interest</param>
        /// <param name="time">Time</param>
        /// <returns>Decimal value for Simple Interest Rate</returns>
        [Obsolete("Use MatematicaFinanceira.TaxaJurosSimples.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcSimpleInterestRate(decimal principal, decimal interest, decimal time)
        {
            return MatematicaFinanceira.TaxaJurosSimples(principal, interest, time);
        }

        /// <summary>
        /// Calculates Simple Interest Principal from Interest, Rate and Time
        /// </summary>
        /// <param name="interest">Interest</param>
        /// <param name="rate">Rate</param>
        /// <param name="time">Time</param>
        /// <returns>Decimal value for Simple Interest Principal</returns>
        [Obsolete("Use MatematicaFinanceira.CapitalJurosSimples.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcSimpleInterestPrincipal(decimal interest, decimal rate, decimal time)
        {
            return MatematicaFinanceira.CapitalJurosSimples(interest, rate, time);
        }

        /// <summary>
        /// Calculates Simple Interest Time from Principal, Interest, and Rate
        /// </summary>
        /// <param name="principal">Principal</param>
        /// <param name="interest">Interest</param>
        /// <param name="rate">Rate</param>        
        /// <returns>Decimal value for Simple Interest Time</returns>
        [Obsolete("Use MatematicaFinanceira.PrazoJurosSimples.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcSimpleInterestTime(decimal principal, decimal interest, decimal rate)
        {
            return MatematicaFinanceira.PrazoJurosSimples(principal, interest, rate);
        }
    }
}
