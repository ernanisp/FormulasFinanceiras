using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Erros de validação achados na revisão da Fase 5 e corrigidos na Fase 6.
    public class CorrecoesDeValidacaoTests
    {
        [Theory]
        [InlineData(2031, 3, 1)]  // sábado
        [InlineData(2031, 3, 2)]  // domingo
        [InlineData(2024, 12, 28)] // sábado
        public void EhDiaUtil_ValidaOAnoTambemNosFinsDeSemana(int ano, int mes, int dia) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.EhDiaUtil(new DateOnly(ano, mes, dia)));

        [Fact]
        public void ProximoDiaUtil_ValidaOAnoTambemNosFinsDeSemana() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.ProximoDiaUtil(new DateOnly(2031, 3, 1)));

        [Fact]
        public void GrauAlavancagemOperacional_EbitZeroApontaOParametroDoMetodo()
        {
            // 100 × (50 − 30) = 2.000 de margem total, igual aos custos fixos: EBIT zero.
            var erro = Assert.Throws<ArgumentOutOfRangeException>(
                () => IndicadoresFinanceiros.GrauAlavancagemOperacional(100m, 50m, 30m, 2000m));
            Assert.Equal("custosFixos", erro.ParamName);
        }
    }
}
