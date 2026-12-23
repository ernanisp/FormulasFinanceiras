using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Juros sobre capital próprio: Lei 9.249/1995, art. 9º (caput, § 1º e § 2º), com a alíquota de
    // 17,5% da LC 224/2025 a partir de 01/01/2026. Textos conferidos no Planalto em 29/10/2026.
    public class JurosSobreCapitalProprioTests
    {
        // ---- Alíquota do IR na fonte ----------------------------------------------------

        [Theory]
        [InlineData(1996, 1, 1, "0.15")]
        [InlineData(2015, 12, 31, "0.15")]
        [InlineData(2025, 12, 31, "0.15")]
        [InlineData(2026, 1, 1, "0.175")]
        [InlineData(2030, 6, 30, "0.175")]
        public void Aliquota_MudaEm2026PelaLC224(int ano, int mes, int dia, string esperada)
        {
            var aliquota = Contabil.AliquotaIRJurosSobreCapitalProprio(new DateOnly(ano, mes, dia));
            Assert.Equal(decimal.Parse(esperada, System.Globalization.CultureInfo.InvariantCulture), aliquota);
        }

        [Fact]
        public void Aliquota_AntesDaLei9249_LancaExcecao()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.AliquotaIRJurosSobreCapitalProprio(new DateOnly(1995, 12, 31)));
            Assert.Equal("dataPagamentoOuCredito", ex.ParamName);
        }

        [Fact]
        public void IR_AplicaAAliquotaDaData()
        {
            Assert.Equal(1500m, Contabil.IRJurosSobreCapitalProprio(10000m, new DateOnly(2025, 12, 31)));
            Assert.Equal(1750m, Contabil.IRJurosSobreCapitalProprio(10000m, new DateOnly(2026, 1, 1)));
            Assert.Equal(0m, Contabil.IRJurosSobreCapitalProprio(0m, new DateOnly(2026, 1, 1)));
            Assert.Equal("juros", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.IRJurosSobreCapitalProprio(-1m, new DateOnly(2026, 1, 1))).ParamName);
        }

        // ---- Limite dos juros -----------------------------------------------------------

        [Fact]
        public void Limite_PelaTJLP_QuandoOLucroSobra()
        {
            // 1.000.000 × 7% = 70.000; metade do lucro = 100.000.
            Assert.Equal(70000m, Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0.07m, 200000m, 0m, 0m));
        }

        [Fact]
        public void Limite_PelaMetadeDoLucroDoPeriodo()
        {
            // Lucro antes dos juros de 100.000 cobre no máximo 50.000 de juros (§ 1º: o dobro dos juros).
            Assert.Equal(50000m, Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0.07m, 100000m, 30000m, 20000m));
        }

        [Fact]
        public void Limite_PelaMetadeDosLucrosAcumuladosEReservas_QuandoMaior()
        {
            // Prejuízo no período, mas 60.000 + 40.000 de lucros acumulados e reservas: limite 50.000.
            Assert.Equal(50000m, Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0.07m, -10000m, 60000m, 40000m));
        }

        [Fact]
        public void Limite_SemLucroOuComBaseNegativa_EZero()
        {
            Assert.Equal(0m, Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0.07m, -10000m, -5000m, 0m));
            Assert.Equal(0m, Contabil.LimiteJurosSobreCapitalProprio(-1000000m, 0.07m, 200000m, 0m, 0m));
            Assert.Equal(0m, Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0m, 200000m, 0m, 0m));
        }

        [Fact]
        public void Limite_VariacaoTJLPNegativa_LancaExcecao()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.LimiteJurosSobreCapitalProprio(1000000m, -0.01m, 200000m, 0m, 0m));
            Assert.Equal("variacaoTJLP", ex.ParamName);
        }
    }
}
