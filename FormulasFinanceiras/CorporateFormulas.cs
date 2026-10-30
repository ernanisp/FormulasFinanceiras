using System;
using System.Collections;
using FormulasFinanceiras;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras.Compatibilidade
{
    /// <summary>
    /// A collection of methods for solving Corporate Finance/Accounting equations.
    /// </summary>
    public static class CorporateFormulas
    {
        /// <summary>
        /// Calculates Asset to Sales Ratio from Total Assets and Sales Revenue
        /// </summary>
        /// <param name="totalAssets">Total Assets</param>
        /// <param name="salesRevenue">Sales Revenue</param>
        /// <returns>Decimal value for Asset to Sales Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.AtivoSobreReceita.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAssetToSalesRatio(decimal totalAssets, decimal salesRevenue)
        {
            return IndicadoresFinanceiros.AtivoSobreReceita(totalAssets, salesRevenue);
        }

        /// <summary>
        /// Calculates Asset Turnover Ratio from Sales Revenue and Total Assets
        /// </summary>
        /// <param name="salesRevenue">Sales Revenue</param>
        /// <param name="totalAssets">Total Assets</param>
        /// <returns>Decimal value for Asset Turnover Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.GiroAtivo.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAssetTurnoverRatio(decimal salesRevenue, decimal totalAssets)
        {
            return IndicadoresFinanceiros.GiroAtivo(salesRevenue, totalAssets);
        }

        /// <summary>
        /// Calculates Average Collection Period from Receivables Turnover
        /// </summary>
        /// <param name="receivablesTurnover">Receivables Turnover</param>
        /// <returns>Decimal value for Average Collection Period</returns>
        [Obsolete("Use IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcAverageCollectionPeriod(decimal receivablesTurnover)
        {
            return IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro(receivablesTurnover, BaseDias.Corridos365);
        }

        /// <summary>
        /// Calculates Contribution Margin from Price per Product and Variable Cost per Product
        /// </summary>
        /// <param name="pricePerProduct">Price per Product</param>
        /// <param name="variableCostPerProduct">Variable Cost Per Product</param>
        /// <returns>Decimal value for Contribution Margin</returns>
        [Obsolete("Use Contabil.MargemContribuicaoUnitaria.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcContributionMargin(decimal pricePerProduct, decimal variableCostPerProduct)
        {
            return Contabil.MargemContribuicaoUnitaria(pricePerProduct, variableCostPerProduct);
        }

        /// <summary>
        /// Calculates Current Ratio from Current Assets and Current Liabilities
        /// </summary>
        /// <param name="currentAssets">Current Assets</param>
        /// <param name="currentLiabilities">Current Liabilities</param>
        /// <returns>Decimal value for Current Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.IndiceLiquidezCorrente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcCurrentRatio(decimal currentAssets, decimal currentLiabilities)
        {
            return IndicadoresFinanceiros.IndiceLiquidezCorrente(currentAssets, currentLiabilities);
        }

        /// <summary>
        /// Calculates Days In Inventory from Inventory Turnover
        /// </summary>
        /// <param name="inventoryTurnover">Inventory Turnover</param>
        /// <returns>Decimal value for Days In Inventory</returns>
        [Obsolete("Use IndicadoresFinanceiros.PrazoMedioEstocagemPorGiro.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDaysInInventory(decimal inventoryTurnover)
        {
            return IndicadoresFinanceiros.PrazoMedioEstocagemPorGiro(inventoryTurnover, BaseDias.Corridos365);
        }

        /// <summary>
        /// Calculates Debt Coverage Ratio from Net Operating Income and Debt Service
        /// </summary>
        /// <param name="netOperatingIncome">Net Operating Income</param>
        /// <param name="debtService">Debt Service</param>
        /// <returns>Decimal value for Debt Coverage Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.IndiceCoberturaServicoDivida.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDebtCoverageRatio(decimal netOperatingIncome, decimal debtService)
        {
            return IndicadoresFinanceiros.IndiceCoberturaServicoDivida(netOperatingIncome, debtService);
        }

        /// <summary>
        /// Calculates Debt Ratio from Total Liabilities and Total Assets
        /// </summary>
        /// <param name="totalLiabilities">Total Liabilities</param>
        /// <param name="totalAssets">Total Assets</param>
        /// <returns>Decimal value for Debt Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.EndividamentoGeral.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDebtRatio(decimal totalLiabilities, decimal totalAssets)
        {
            return IndicadoresFinanceiros.EndividamentoGeral(totalLiabilities, totalAssets);
        }

        /// <summary>
        /// Calculates Debt to Equity Ratio from Total Liabilities and Total Equity
        /// </summary>
        /// <param name="totalLiabilities">Total Liabilities</param>
        /// <param name="totalEquity">Total Equity</param>
        /// <returns>Decimal value for Debt to Equity Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.ParticipacaoCapitalTerceiros.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDebtToEquityRatio(decimal totalLiabilities, decimal totalEquity)
        {
            return IndicadoresFinanceiros.ParticipacaoCapitalTerceiros(totalLiabilities, totalEquity);
        }

        /// <summary>
        /// Calculates Discounted Payback Period from Initial Investment, Rate and Periodic Cash Flow
        /// </summary>
        /// <param name="initialInvestment">Initial Investment</param>
        /// <param name="rate">Rate</param>
        /// <param name="periodicCashFlow">Periodic Cash Flow</param>
        /// <returns>Decimal value for Discounted Payback Period</returns>
        [Obsolete("Use AnaliseInvestimentos.PaybackDescontadoFluxoConstante.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcDiscountedPaybackPeriod(decimal initialInvestment, decimal rate, decimal periodicCashFlow)
        {
            return AnaliseInvestimentos.PaybackDescontadoFluxoConstante(initialInvestment, rate, periodicCashFlow);
        }

        /// <summary>
        /// Calculates for Equivalent Annual Annuity from Equivalent Annuity Cash Flow, Net Present Value, Rate per Period and Number of Periods
        /// </summary>
        /// <param name="netPresentValue">Net Present Value</param>
        /// <param name="ratePerPeriod">Rate per Period</param>
        /// <param name="numberOfPeriods">Number of Periods</param>
        /// <returns>Decimal value for Equivalent Annual Annuity</returns>
        [Obsolete("Use AnaliseInvestimentos.ValorAnualUniformeEquivalente.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcEquivalentAnnualAnnuity(decimal netPresentValue, decimal ratePerPeriod, decimal numberOfPeriods)
        {
            return AnaliseInvestimentos.ValorAnualUniformeEquivalente(netPresentValue, ratePerPeriod, numberOfPeriods);
        }

        /// <summary>
        /// Calculates Free Cash Flow to Equity from Net Income, Depreciation and Amortization, Capital Expenditures, Change in Working Capital and Net Borrowing
        /// </summary>
        /// <param name="netIncome">Net Income</param>
        /// <param name="depreciationAndAmortization">Depreciation and Amortization</param>
        /// <param name="capitalExpenditure">Capital Expenditures</param>
        /// <param name="changeInWorkingCapital">Change in Working Capital</param>
        /// <param name="netBorrowing">Net Borrowing</param>
        /// <returns>Decimal value for Free Cash Flow to Equity</returns>
        [Obsolete("Use AnaliseInvestimentos.FluxoCaixaLivreAcionista.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFreeCashFlowToEquity(decimal netIncome, decimal depreciationAndAmortization, decimal capitalExpenditure, decimal changeInWorkingCapital, decimal netBorrowing)
        {
            return AnaliseInvestimentos.FluxoCaixaLivreAcionista(netIncome, depreciationAndAmortization, capitalExpenditure, changeInWorkingCapital, netBorrowing);
        }

        /// <summary>
        /// Calculates Free Cash Flow to Firm from EBIT, Tax rate, Depreciation and Amortization, Capital Expenditures and Change in Working Capital
        /// </summary>
        /// <param name="ebit">EBIT</param>
        /// <param name="taxRate">Tax Rate</param>
        /// <param name="depreciationAndAmortization">Depreciation and Amortization</param>
        /// <param name="capitalExpenditure">Capital Expenditures</param>
        /// <param name="changeInWorkingCapital">Change in Working Capital</param>
        /// <returns>Decimal value for Free Cash Flow to Firm</returns>
        [Obsolete("Use AnaliseInvestimentos.FluxoCaixaLivreEmpresa.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcFreeCashFlowToFirm(decimal ebit, decimal taxRate, decimal depreciationAndAmortization, decimal capitalExpenditure, decimal changeInWorkingCapital)
        {
            return AnaliseInvestimentos.FluxoCaixaLivreEmpresa(ebit, taxRate, depreciationAndAmortization, capitalExpenditure, changeInWorkingCapital);
        }

        /// <summary>
        /// Calculates Interest Coverage Ratio from EBIT and Interest Expense
        /// </summary>
        /// <param name="ebit">EBIT</param>
        /// <param name="interestExpense">Interest Expense</param>
        /// <returns>Decimal value for Interest Coverage Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.CoberturaDeJuros.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcInterestCoverageRatio(decimal ebit, decimal interestExpense)
        {
            return IndicadoresFinanceiros.CoberturaDeJuros(ebit, interestExpense);
        }

        /// <summary>
        /// Calculates Inventory Turnover Ratio from Sales and Inventory
        /// </summary>
        /// <param name="sales">Sales</param>
        /// <param name="inventory">Inventory</param>
        /// <returns>Decimal value for Inventory Turnover Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.GiroEstoque.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcInventoryTurnoverRatio(decimal sales, decimal inventory)
        {
            return IndicadoresFinanceiros.GiroEstoque(sales, inventory);
        }

        /// <summary>
        /// Calculates Net Present Value from Initial Investment, Cash Flows and Discount Rate
        /// </summary>
        /// <param name="initialInvestment">Initial Investment</param>
        /// <param name="cashFlows">Cash Flows</param>
        /// <param name="discountRate">Discount Rate</param>
        /// <returns>Decimal value for Net Present Value</returns>
        [Obsolete("Use AnaliseInvestimentos.VPL.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcNetPresentValue(decimal initialInvestment, ICollection cashFlows, decimal discountRate)
        {
            return AnaliseInvestimentos.VPL(initialInvestment, Validar.ColecaoDeDecimais(cashFlows), discountRate);
        }

        /// <summary>
        /// Calculates Net Profit Margin from Net Income and Sales Revenue
        /// </summary>
        /// <param name="netIncome">Net Income</param>
        /// <param name="salesRevenue">Sales Revenue</param>
        /// <returns>Decimal value for Net Profit Margin</returns>
        [Obsolete("Use IndicadoresFinanceiros.MargemLiquida.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcNetProfitMargin(decimal netIncome, decimal salesRevenue)
        {
            return IndicadoresFinanceiros.MargemLiquida(netIncome, salesRevenue);
        }

        /// <summary>
        /// Calculates Net Working Capital from Current Assets and Current Liabilities
        /// </summary>
        /// <param name="currentAssets">Current Assets</param>
        /// <param name="currentLiabilities">Current Liabilities</param>
        /// <returns>Decimal value for Net Working Capital</returns>
        [Obsolete("Use IndicadoresFinanceiros.CapitalCirculanteLiquido.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcNetWorkingCapital(decimal currentAssets, decimal currentLiabilities)
        {
            return IndicadoresFinanceiros.CapitalCirculanteLiquido(currentAssets, currentLiabilities);
        }

        /// <summary>
        /// Calculates Payback Period from Initial Investment and Periodic Cash Flow
        /// </summary>
        /// <param name="initialInvestment">Initial Investment</param>
        /// <param name="periodicCashFlow">Periodic Cash Flow</param>
        /// <returns>Decimal value for Payback Period</returns>
        [Obsolete("Use AnaliseInvestimentos.PaybackSimplesFluxoConstante.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcPaybackPeriod(decimal initialInvestment, decimal periodicCashFlow)
        {
            return AnaliseInvestimentos.PaybackSimplesFluxoConstante(initialInvestment, periodicCashFlow);
        }

        /// <summary>
        /// Calculates Quick Ratio from Quick Assets and Current Liabilities
        /// </summary>
        /// <param name="quickAssets">Quick Assets</param>
        /// <param name="currentLiabilities">Current Liabilities</param>
        /// <returns>Decimal value for Quick Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.IndiceLiquidezSeca.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcQuickRatio(decimal quickAssets, decimal currentLiabilities)
        {
            return IndicadoresFinanceiros.IndiceLiquidezSeca(quickAssets, 0m, currentLiabilities);
        }

        /// <summary>
        /// Calculates Receivables Turnover Ratio from Sales Revenue and Average Accounts Receivable
        /// </summary>
        /// <param name="salesRevenue">Sales Revenue</param>
        /// <param name="averageAccountsReceivable">Average Accounts Receivable</param>
        /// <returns>Decimal value for Receivables Turnover Ratio</returns>
        [Obsolete("Use IndicadoresFinanceiros.GiroContasReceber.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcReceivablesTurnoverRatio(decimal salesRevenue, decimal averageAccountsReceivable)
        {
            return IndicadoresFinanceiros.GiroContasReceber(salesRevenue, averageAccountsReceivable);
        }

        /// <summary>
        /// Calculates Retention Ratio from Net Income and Dividends
        /// </summary>
        /// <param name="netIncome">Net Income</param>
        /// <param name="dividends">Dividends</param>
        /// <returns>Decimal value for Retention Ratio</returns>
        [Obsolete("Use Acoes.IndiceRetencao.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcRetentionRatio(decimal netIncome, decimal dividends)
        {
            return Acoes.IndiceRetencao(netIncome, dividends);
        }

        /// <summary>
        /// Calculates Return on Assets from Net Income and Average Total Assets
        /// </summary>
        /// <param name="netIncome">Net Income</param>
        /// <param name="averageTotalAssets">Average Total Assets</param>
        /// <returns>Decimal value for Return on Assets</returns>
        [Obsolete("Use IndicadoresFinanceiros.ROA.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcReturnOnAssets(decimal netIncome, decimal averageTotalAssets)
        {
            return IndicadoresFinanceiros.ROA(netIncome, averageTotalAssets);
        }

        /// <summary>
        /// Calculates Return on Equity from Net Income and Average Stockholders Equity
        /// </summary>
        /// <param name="netIncome">Net Income</param>
        /// <param name="averageStockholdersEquity">Average Stockholders Equity</param>
        /// <returns>Decimal value for Return on Equity</returns>
        [Obsolete("Use IndicadoresFinanceiros.ROE.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcReturnOnEquity(decimal netIncome, decimal averageStockholdersEquity)
        {
            return IndicadoresFinanceiros.ROE(netIncome, averageStockholdersEquity);
        }

        /// <summary>
        /// Calculates Return on Investment from Earnings and Initial Investment
        /// </summary>
        /// <param name="earnings">Earnings</param>
        /// <param name="initialInvestment">Initial Investment</param>
        /// <returns>Decimal value for Return on Investment</returns>
        [Obsolete("Use IndicadoresFinanceiros.ROI.", DiagnosticId = "FF0001", UrlFormat = "https://github.com/ernanicl/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md#quem-usava-a-biblioteca-original")]
        public static decimal CalcReturnOnInvestment(decimal earnings, decimal initialInvestment)
        {
            return IndicadoresFinanceiros.ROI(earnings, initialInvestment);
        }
    }
}
