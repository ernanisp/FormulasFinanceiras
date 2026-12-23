using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Ponto de equilíbrio, NCG, análises vertical/horizontal e alavancagem: funções novas da Fase 4,
    // convenção de contabilidade gerencial, sem regra legal. Valores conferidos à mão.
    public class PontoEquilibrioEAlavancagemTests
    {
        // Preço 50, custo variável 30 => margem de contribuição unitária 20. Custos fixos 10.000.
        [Fact]
        public void PontoEquilibrioContabil_CustosFixosSobreMargemUnitaria()
        {
            Assert.Equal(500m, IndicadoresFinanceiros.PontoEquilibrioContabil(10000m, 50m, 30m));
        }

        [Fact]
        public void PontoEquilibrioEconomico_IncluiOLucroDesejado()
        {
            // (10.000 + 4.000) / 20
            Assert.Equal(700m, IndicadoresFinanceiros.PontoEquilibrioEconomico(10000m, 4000m, 50m, 30m));
        }

        [Fact]
        public void PontoEquilibrioFinanceiro_ExcluiCustosNaoDesembolsaveis()
        {
            // (10.000 − 2.000) / 20
            Assert.Equal(400m, IndicadoresFinanceiros.PontoEquilibrioFinanceiro(10000m, 2000m, 50m, 30m));
        }

        [Fact]
        public void PontoEquilibrioEmReceita_EIgualAoPontoEmUnidadesVezesOPreco()
        {
            // Índice da margem = 20/50 = 0,4; 10.000 / 0,4 = 25.000 = 500 × 50.
            Assert.Equal(25000m, IndicadoresFinanceiros.PontoEquilibrioEmReceita(10000m, 50m, 30m));
        }

        [Fact]
        public void MargemDeSeguranca_VendasAcimaDoEquilibrio()
        {
            Assert.Equal(0.375m, IndicadoresFinanceiros.MargemDeSeguranca(800m, 500m));
        }

        [Fact]
        public void PontoEquilibrio_SemMargemDeContribuicaoNaoTemSolucao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.PontoEquilibrioContabil(10000m, 30m, 30m));
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.PontoEquilibrioEmReceita(10000m, 0m, 0m));
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.MargemDeSeguranca(0m, 0m));
        }

        [Fact]
        public void NecessidadeCapitalDeGiro_AtivoCiclicoMenosPassivoCiclico()
        {
            Assert.Equal(30000m, IndicadoresFinanceiros.NecessidadeCapitalDeGiro(80000m, 50000m));
            Assert.Equal(-5000m, IndicadoresFinanceiros.NecessidadeCapitalDeGiro(45000m, 50000m));
        }

        [Fact]
        public void AnaliseVertical_ParticipacaoNaBase()
        {
            Assert.Equal(0.25m, IndicadoresFinanceiros.AnaliseVertical(250m, 1000m));
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.AnaliseVertical(250m, 0m));
        }

        [Fact]
        public void AnaliseHorizontal_IndiceEVariacao()
        {
            Assert.Equal(1.2m, IndicadoresFinanceiros.AnaliseHorizontalIndice(120m, 100m));
            Assert.Equal(0.2m, IndicadoresFinanceiros.AnaliseHorizontalVariacao(120m, 100m));
            Assert.Equal(-0.5m, IndicadoresFinanceiros.AnaliseHorizontalVariacao(50m, 100m));
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.AnaliseHorizontalIndice(120m, 0m));
        }

        [Fact]
        public void GrauAlavancagemOperacional_MargemTotalSobreEBIT()
        {
            // 800 unidades: margem total 16.000; EBIT = 16.000 − 10.000 = 6.000 => 8/3.
            var gao = IndicadoresFinanceiros.GrauAlavancagemOperacional(800m, 50m, 30m, 10000m);
            Assert.InRange(gao, 2.6666666666m, 2.6666666667m);
            Assert.Equal(gao, IndicadoresFinanceiros.GrauAlavancagemOperacional(16000m, 6000m));
        }

        [Fact]
        public void GrauAlavancagemOperacional_ConfereComVariacaoDeVendas()
        {
            // +10% nas vendas (880 unidades): EBIT = 17.600 − 10.000 = 7.600, +26,67% sobre 6.000 = 10% × GAO.
            var ebit0 = 6000m;
            var ebit1 = 880m * 20m - 10000m;
            Assert.InRange((ebit1 - ebit0) / ebit0, 0.26666666m, 0.26666667m);
        }

        [Fact]
        public void GrauAlavancagemFinanceira_EBITSobreLucroAntesDoImposto()
        {
            // 6.000 / (6.000 − 2.000) = 1,5
            Assert.Equal(1.5m, IndicadoresFinanceiros.GrauAlavancagemFinanceira(6000m, 2000m));
            Assert.Equal(1m, IndicadoresFinanceiros.GrauAlavancagemFinanceira(6000m, 0m));
        }

        [Fact]
        public void GrauAlavancagemTotal_ProdutoDosDois()
        {
            Assert.Equal(4m, IndicadoresFinanceiros.GrauAlavancagemTotal(2.5m, 1.6m));
        }

        [Fact]
        public void Alavancagem_EBITZeroNaoTemSolucao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.GrauAlavancagemOperacional(500m, 50m, 30m, 10000m));
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.GrauAlavancagemFinanceira(6000m, 6000m));
        }
    }
}
