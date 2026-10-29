using System;
using FormulasFinanceiras;

namespace FormulasFinanceiras.Compatibilidade
{
    /// <summary>
    /// A collection of methods for solving Financial-Markets-focused Finance/Accounting equations.
    /// </summary>
    public static class FinancialMarketsFormulas
    {
        /// <summary>
        /// Calculates Rate of Inflation from Initial Consumer Price Index and Ending Consumer Price Index
        /// </summary>
        /// <param name="initialConsumerPriceIndex">Initial Consumer Price Index</param>
        /// <param name="endingConsumerPriceIndex">Ending Consumer Price Index</param>
        /// <returns>Decimal value for Rate of Inflation</returns>
        [Obsolete("Use MercadoFinanceiro.TaxaInflacao.")]
        public static decimal CalcRateOfInflation(decimal initialConsumerPriceIndex, decimal endingConsumerPriceIndex)
        {
            return MercadoFinanceiro.TaxaInflacao(initialConsumerPriceIndex, endingConsumerPriceIndex);
        }

        /// <summary>
        /// Calculates Real Rate of Return from Nominal Rate and Inflation Rate
        /// </summary>
        /// <param name="nominalRate">Nominal Rate</param>
        /// <param name="inflationRate">Inflation Rate</param>
        /// <returns>Decimal value for Real Rate of Return</returns>
        [Obsolete("Use MercadoFinanceiro.TaxaReal.")]
        public static decimal CalcRealRateOfReturn(decimal nominalRate, decimal inflationRate)
        {
            return MercadoFinanceiro.TaxaReal(nominalRate, inflationRate);
        }
    }
}
