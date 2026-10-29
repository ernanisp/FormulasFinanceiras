using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Taxa over e descontos: funções novas da Fase 4, sem regra legal (convenção de mercado e Assaf Neto).
    public class TaxaOverEDescontosTests
    {
        [Fact]
        public void TaxaOverParaEfetiva_UsaOverDivididoPor30PorDiaUtil()
        {
            // Over de 2,4% ao mês = 0,08% por dia útil; 21 dias úteis.
            var esperado = (decimal)(Math.Pow(1.0008, 21) - 1);
            Assert.InRange(MatematicaFinanceira.TaxaOverParaEfetiva(0.024m, 21m), esperado - 1e-12m, esperado + 1e-12m);
            // Um dia útil: a taxa diária, exata.
            Assert.Equal(0.0008m, MatematicaFinanceira.TaxaOverParaEfetiva(0.024m, 1m));
            Assert.Equal(0m, MatematicaFinanceira.TaxaOverParaEfetiva(0.024m, 0m));
        }

        [Fact]
        public void TaxaOver_IdaEVolta()
        {
            var over = MatematicaFinanceira.TaxaEfetivaParaOver(0.1065m, 252m);
            var anual = MatematicaFinanceira.TaxaOverParaEfetiva(over, 252m);
            Assert.InRange(anual, 0.1065m - 1e-12m, 0.1065m + 1e-12m);
            // Base 252: (1,1065)^(1/252) − 1 vezes 30.
            var esperado = (decimal)((Math.Pow(1.1065, 1.0 / 252) - 1) * 30);
            Assert.InRange(over, esperado - 1e-12m, esperado + 1e-12m);
        }

        [Fact]
        public void TaxaOver_ValidaEntradas()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaOverParaEfetiva(0.024m, -1m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaOverParaEfetiva(-30m, 5m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaEfetivaParaOver(0.1m, 0m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaEfetivaParaOver(-1m, 21m));
        }

        [Fact]
        public void DescontoRacionalSimples_N1000_2Porcento_3Periodos()
        {
            // D = 1000·0,06 / 1,06; V = 1000 / 1,06.
            var desconto = MatematicaFinanceira.DescontoRacionalSimples(1000m, 0.02m, 3m);
            Assert.InRange(desconto, 56.6037735m, 56.6037736m);
            Assert.InRange(MatematicaFinanceira.ValorAtualRacionalSimples(1000m, 0.02m, 3m), 943.3962264m, 943.3962265m);
        }

        [Fact]
        public void DescontoComercialSimples_N1000_2Porcento_3Periodos()
        {
            Assert.Equal(60m, MatematicaFinanceira.DescontoComercialSimples(1000m, 0.02m, 3m));
            Assert.Equal(940m, MatematicaFinanceira.ValorAtualComercialSimples(1000m, 0.02m, 3m));
            // A taxa efetiva é maior que a taxa de desconto: 0,02 / 0,94.
            Assert.InRange(MatematicaFinanceira.TaxaEfetivaDescontoComercialSimples(0.02m, 3m), 0.0212765957m, 0.0212765958m);
        }

        [Fact]
        public void TaxaEfetivaDoDescontoComercial_ReproduzOValorAtualNoDescontoRacional()
        {
            var i = MatematicaFinanceira.TaxaEfetivaDescontoComercialSimples(0.03m, 4m);
            Assert.InRange(MatematicaFinanceira.ValorAtualRacionalSimples(500m, i, 4m), 440m - 1e-20m, 440m + 1e-20m);
        }

        [Fact]
        public void DescontoRacionalComposto_N1000_2Porcento_3Periodos()
        {
            Assert.InRange(MatematicaFinanceira.DescontoRacionalComposto(1000m, 0.02m, 3m), 57.6776m, 57.6778m);
        }

        [Fact]
        public void DescontoComercialComposto_N1000_2Porcento_3Periodos()
        {
            // V = 1000·0,98³ = 941,192; D = 58,808.
            Assert.Equal(941.192m, MatematicaFinanceira.ValorAtualComercialComposto(1000m, 0.02m, 3m));
            Assert.Equal(58.808m, MatematicaFinanceira.DescontoComercialComposto(1000m, 0.02m, 3m));
        }

        [Fact]
        public void Descontos_PrazoZeroNaoDesconta()
        {
            Assert.Equal(0m, MatematicaFinanceira.DescontoRacionalSimples(1000m, 0.02m, 0m));
            Assert.Equal(0m, MatematicaFinanceira.DescontoComercialSimples(1000m, 0.02m, 0m));
            Assert.Equal(0m, MatematicaFinanceira.DescontoRacionalComposto(1000m, 0.02m, 0m));
            Assert.Equal(0m, MatematicaFinanceira.DescontoComercialComposto(1000m, 0.02m, 0m));
        }

        [Fact]
        public void Descontos_ValidamEntradas()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.DescontoRacionalSimples(1000m, 0.02m, -1m));
            Assert.Throws<ArgumentException>(() => MatematicaFinanceira.DescontoRacionalSimples(1000m, -0.5m, 2m));
            Assert.Throws<ArgumentException>(() => MatematicaFinanceira.DescontoComercialSimples(1000m, 0.5m, 2m));
            Assert.Throws<ArgumentException>(() => MatematicaFinanceira.TaxaEfetivaDescontoComercialSimples(0.5m, 2m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaEfetivaDescontoComercialSimples(0.1m, 0m));
            Assert.Throws<ArgumentException>(() => MatematicaFinanceira.ValorAtualComercialComposto(1000m, 1.5m, 2m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.DescontoRacionalComposto(1000m, -1m, 2m));
        }
    }
}
