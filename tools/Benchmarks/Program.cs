extern alias Original;

using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using FormulasFinanceiras;
using Antiga = Original::srbrettle.FinancialFormulas;
using Nova = FormulasFinanceiras.Compatibilidade;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

namespace FormulasFinanceiras.Benchmarks
{
    // Cada categoria compara o 1.3.1 (baseline) com o mesmo nome na biblioteca atual e, quando
    // existe, com o núcleo novo (interno até a Fase 5).
    [MemoryDiagnoser]
    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
    [CategoriesColumn]
    public class Formulas
    {
        private readonly decimal[] _fluxos5 = { 35_000m, 55_000m, 45_000m, 20_000m, 5_000m };
        private readonly decimal[] _fluxos360 = Enumerable.Repeat(1_000m, 360).ToArray();
        private readonly decimal[] _retornos = { 0.11m, 0.09m, 0.08m, 0.07m, 0.05m };

        // ---- Potência com expoente inteiro ------------------------------------------------

        [Benchmark(Baseline = true), BenchmarkCategory("ValorFuturo(1000; 4%; 10)")]
        public decimal ValorFuturo_Original() => Antiga.GeneralFinanceFormulas.CalcFutureValue(1000m, 0.04m, 10m);

        [Benchmark, BenchmarkCategory("ValorFuturo(1000; 4%; 10)")]
        public decimal ValorFuturo_Atual() => Nova.GeneralFinanceFormulas.CalcFutureValue(1000m, 0.04m, 10m);

        [Benchmark(Baseline = true), BenchmarkCategory("ParcelaPrice(250000; 1%; 360)")]
        public decimal Parcela_Original() => Antiga.BankingFormulas.CalcLoanPayment(250_000m, 0.01m, 360m);

        [Benchmark, BenchmarkCategory("ParcelaPrice(250000; 1%; 360)")]
        public decimal Parcela_Atual() => Nova.BankingFormulas.CalcLoanPayment(250_000m, 0.01m, 360m);

        // ---- Potência com expoente fracionário (parte inteira exata + double) ---------------

        [Benchmark(Baseline = true), BenchmarkCategory("PrecoZeroCupom(1000; 10%; 2,5)")]
        public decimal ZeroCupom_Original() => Antiga.StocksBondsFormulas.CalcZeroCouponBondValue(1000m, 0.1m, 2.5m);

        [Benchmark, BenchmarkCategory("PrecoZeroCupom(1000; 10%; 2,5)")]
        public decimal ZeroCupom_Atual() => Nova.StocksBondsFormulas.CalcZeroCouponBondValue(1000m, 0.1m, 2.5m);

        // ---- Coleções: ICollection com boxing × ReadOnlySpan<decimal> ----------------------

        [Benchmark(Baseline = true), BenchmarkCategory("VPL(5 fluxos)")]
        public decimal Vpl5_Original() => Antiga.CorporateFormulas.CalcNetPresentValue(100_000m, _fluxos5, 0.04m);

        [Benchmark, BenchmarkCategory("VPL(5 fluxos)")]
        public decimal Vpl5_Atual() => Nova.CorporateFormulas.CalcNetPresentValue(100_000m, _fluxos5, 0.04m);

        [Benchmark, BenchmarkCategory("VPL(5 fluxos)")]
        public decimal Vpl5_NucleoSpan() => AnaliseInvestimentos.VPL(100_000m, _fluxos5, 0.04m);

        [Benchmark(Baseline = true), BenchmarkCategory("VPL(360 fluxos)")]
        public decimal Vpl360_Original() => Antiga.CorporateFormulas.CalcNetPresentValue(100_000m, _fluxos360, 0.01m);

        [Benchmark, BenchmarkCategory("VPL(360 fluxos)")]
        public decimal Vpl360_Atual() => Nova.CorporateFormulas.CalcNetPresentValue(100_000m, _fluxos360, 0.01m);

        [Benchmark, BenchmarkCategory("VPL(360 fluxos)")]
        public decimal Vpl360_NucleoSpan() => AnaliseInvestimentos.VPL(100_000m, _fluxos360, 0.01m);

        [Benchmark(Baseline = true), BenchmarkCategory("MediaGeometrica(5 retornos)")]
        public decimal MediaGeometrica_Original() => Antiga.StocksBondsFormulas.CalcGeometricMeanReturn(_retornos);

        [Benchmark, BenchmarkCategory("MediaGeometrica(5 retornos)")]
        public decimal MediaGeometrica_Atual() => Nova.StocksBondsFormulas.CalcGeometricMeanReturn(_retornos);

        // ---- Razão simples: custo da validação ------------------------------------------

        [Benchmark(Baseline = true), BenchmarkCategory("LiquidezCorrente(1500; 1000)")]
        public decimal Liquidez_Original() => Antiga.CorporateFormulas.CalcCurrentRatio(1500m, 1000m);

        [Benchmark, BenchmarkCategory("LiquidezCorrente(1500; 1000)")]
        public decimal Liquidez_Atual() => Nova.CorporateFormulas.CalcCurrentRatio(1500m, 1000m);
    }
}
