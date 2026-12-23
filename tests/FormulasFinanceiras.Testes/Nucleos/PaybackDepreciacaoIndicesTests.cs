using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Payback de fluxos irregulares, depreciação fiscal e correção por índice.
    public class PaybackDepreciacaoIndicesTests
    {
        [Fact]
        public void Payback_InterpolaDentroDoPeriodo()
        {
            // Acumulado: −700, −300, +200. Vira no período 3, depois de 300 dos 500: 2 + 300/500.
            Assert.Equal(2.6m, AnaliseInvestimentos.Payback(new[] { -1000m, 300m, 400m, 500m }));
        }

        [Fact]
        public void Payback_FluxoConstanteIgualaAFormulaFechada()
        {
            var fluxos = new[] { -1000m, 250m, 250m, 250m, 250m };
            Assert.Equal(AnaliseInvestimentos.PaybackSimplesFluxoConstante(1000m, 250m), AnaliseInvestimentos.Payback(fluxos));
        }

        [Fact]
        public void Payback_NuncaSePagaDevolveNulo()
        {
            Assert.Null(AnaliseInvestimentos.Payback(new[] { -1000m, 100m, 100m }));
            Assert.Null(AnaliseInvestimentos.PaybackDescontado(new[] { -1000m, 100m, 100m }, 0.1m));
        }

        [Fact]
        public void Payback_SemInvestimentoEhZero() =>
            Assert.Equal(0m, AnaliseInvestimentos.Payback(new[] { 100m, 100m }));

        [Fact]
        public void PaybackDescontado_ExemploDeMaoEInterpolacao()
        {
            // −100, 60/1,1 = 54,5454, 60/1,21 = 49,5868: acumulado −45,4545 e +4,1322 → 1 + 45,4545/49,5868.
            var payback = AnaliseInvestimentos.PaybackDescontado(new[] { -100m, 60m, 60m }, 0.10m);
            Assert.InRange(payback!.Value, 1.916666m, 1.916667m);
        }

        [Fact]
        public void PaybackDescontado_TaxaZeroIgualaOSimples()
        {
            var fluxos = new[] { -1000m, 300m, 400m, 500m };
            Assert.Equal(AnaliseInvestimentos.Payback(fluxos), AnaliseInvestimentos.PaybackDescontado(fluxos, 0m));
        }

        [Fact]
        public void PaybackDescontado_ENuncaMenorQueOSimples()
        {
            var fluxos = new[] { -1000m, 300m, 400m, 500m, 600m };
            // Simples: acumulado −700, −300, +200 → 2 + 300 / 500.
            Assert.Equal(2.6m, AnaliseInvestimentos.Payback(fluxos));
            // Descontado a 15%: 300/1,15 + 400/1,15² + 500/1,15³ = 892,0846…, falta 107,9154… e o 4º fluxo
            // vale 600/1,15⁴ = 343,0519…, então 3 + 107,9154 / 343,0519.
            var acumulado = (300m / 1.15m) + (400m / (1.15m * 1.15m)) + (500m / (1.15m * 1.15m * 1.15m));
            var quarto = 600m / (1.15m * 1.15m * 1.15m * 1.15m);
            var esperado = 3 + ((1000m - acumulado) / quarto);
            Assert.InRange(AnaliseInvestimentos.PaybackDescontado(fluxos, 0.15m)!.Value, esperado - 1e-9m, esperado + 1e-9m);
            Assert.InRange(esperado, 3.31m, 3.32m);
        }

        [Fact]
        public void Payback_Validacao()
        {
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.Payback(new[] { -1m }));
            Assert.Throws<ArgumentOutOfRangeException>(() => AnaliseInvestimentos.PaybackDescontado(new[] { -1m, 2m }, -1m));
        }

        // ---- Depreciação fiscal ----

        [Fact]
        public void TaxaEVidaUtilSaoInversas()
        {
            Assert.Equal(0.1m, Contabil.TaxaDepreciacaoAnual(10m));
            Assert.Equal(5m, Contabil.VidaUtilPelaTaxa(0.2m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.TaxaDepreciacaoAnual(0m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.VidaUtilPelaTaxa(-0.1m));
        }

        [Fact]
        public void DepreciacaoFiscal_AnoCompletoEProporcional()
        {
            Assert.Equal(1000m, Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m));
            Assert.Equal(500m, Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 6m));
        }

        [Fact]
        public void DepreciacaoFiscal_CoeficienteDeTurnos() =>
            Assert.Equal(1500m, Contabil.DepreciacaoFiscal(10000m, 0.10m, 1.5m, 12m));

        [Fact]
        public void DepreciacaoFiscal_NaoPassaDoCusto()
        {
            Assert.Equal(200m, Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m, depreciacaoAcumulada: 9800m));
            Assert.Equal(0m, Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m, depreciacaoAcumulada: 10000m));
        }

        [Fact]
        public void DepreciacaoFiscal_Validacao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoFiscal(1m, 0.1m, 0m, 12m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoFiscal(1m, -0.1m, 1m, 12m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoFiscal(1m, 0.1m, 1m, -1m));
        }

        // ---- Índices ----

        [Fact]
        public void CorrigirPorVariacoes()
        {
            Assert.Equal(1030.2m, MercadoFinanceiro.CorrigirPorVariacoes(1000m, new[] { 0.01m, 0.02m }));
            Assert.Equal(1000m, MercadoFinanceiro.CorrigirPorVariacoes(1000m, ReadOnlySpan<decimal>.Empty));
        }

        [Fact]
        public void CorrigirPorNumeroIndice()
        {
            Assert.Equal(1100m, MercadoFinanceiro.CorrigirPorNumeroIndice(1000m, 100m, 110m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MercadoFinanceiro.CorrigirPorNumeroIndice(1000m, 0m, 110m));
        }
    }
}
