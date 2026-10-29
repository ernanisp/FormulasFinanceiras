using System;
using FormulasFinanceiras.Internos;
using UnitTest_FinancialFormulas.Referencia;
using Xunit;

namespace UnitTest_FinancialFormulas.Precisao
{
    public class MatematicaDecimalTests
    {
        private static readonly Racional Um = 1;

        [Fact]
        public void PotenciaInteira_ResultadoRepresentavel_EhExato()
        {
            // 1,01^12 tem 24 casas decimais e cabe inteiro no decimal.
            Assert.Equal(1.126825030131969720661201m, MatematicaDecimal.Potencia(1.01m, 12));
            // 2^90 = 1.237.940.039.285.380.274.899.124.224, calculado como (1/0,5)^90.
            Assert.Equal(1_237_940_039_285_380_274_899_124_224m, MatematicaDecimal.Potencia(0.5m, -90));
            Assert.Equal(1024m, MatematicaDecimal.Potencia(2m, 10));
            Assert.Equal(-8m, MatematicaDecimal.Potencia(-2m, 3));
        }

        [Theory]
        [InlineData("1.04", 10)]
        [InlineData("1.04", -10)]
        [InlineData("1.01", 360)]
        [InlineData("1.01", -360)]
        [InlineData("0.9903846153846153846153846154", 10)]
        [InlineData("1.12", 360)]
        public void PotenciaInteira_Tem25DigitosSignificativos(string @base, int expoente)
        {
            var b = decimal.Parse(@base, System.Globalization.CultureInfo.InvariantCulture);
            var obtido = MatematicaDecimal.Potencia(b, expoente);
            var exato = ((Racional)b).Potencia(expoente);
            Assert.True(exato.Aproxima(obtido, 25), $"{@base}^{expoente}: obtido {obtido}, exato {exato}");
        }

        [Fact]
        public void PotenciaInteira_ResultadoMinusculo_TemPrecisaoAbsolutaDoDecimal()
        {
            // 1,12^−360 ≈ 1,8·10^−18: o decimal só guarda 28 casas, então o erro é absoluto.
            var obtido = MatematicaDecimal.Potencia(1.12m, -360);
            var exato = ((Racional)1.12m).Potencia(-360);
            var erro = (Racional)obtido - exato;
            Assert.True(((Racional)1e-27m - Abs(erro)).Numerador.Sign >= 0, $"erro {erro}");
        }

        [Fact]
        public void PotenciaInteira_ExpoenteZero_DaUm()
        {
            Assert.Equal(1m, MatematicaDecimal.Potencia(0m, 0));
            Assert.Equal(1m, MatematicaDecimal.Potencia(-3.5m, 0));
            Assert.Equal(0m, MatematicaDecimal.Potencia(0m, 5));
        }

        [Theory]
        [InlineData("2", 100)]
        [InlineData("0", -1)]
        [InlineData("0.5", -100)]
        public void PotenciaInteira_ForaDoIntervalo_LancaOverflow(string @base, int expoente)
        {
            var b = decimal.Parse(@base, System.Globalization.CultureInfo.InvariantCulture);
            var erro = Assert.Throws<OverflowException>(() => MatematicaDecimal.Potencia(b, expoente));
            Assert.Contains("intervalo", erro.Message);
        }

        [Fact]
        public void PotenciaInteira_InversoDeValorEnorme_ArredondaParaZero()
        {
            Assert.Equal(0m, MatematicaDecimal.Potencia(10m, -40));
        }

        [Fact]
        public void PotenciaFracionaria_SeparaParteInteira()
        {
            Assert.Equal(2m, MatematicaDecimal.Potencia(4m, 0.5m));
            var obtido = MatematicaDecimal.Potencia(1.04m, 10.5m);
            var referencia = (decimal)Math.Pow(1.04, 10.5);
            Assert.True(Math.Abs(obtido - referencia) <= 1e-14m * referencia, $"obtido {obtido}, Math.Pow {referencia}");
        }

        [Fact]
        public void PotenciaFracionaria_BaseNegativa_LancaArgumentOutOfRangeComMensagem()
        {
            // D-1 (a): resultado sem valor real (NaN) é argumento fora do domínio, não estouro.
            var erro = Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaDecimal.Potencia(-8m, 0.5m));
            Assert.Contains("NaN", erro.Message);
        }

        [Fact]
        public void ExpELn_UsamDoubleComVerificacao()
        {
            Assert.Equal((decimal)Math.E, MatematicaDecimal.Exp(1m));
            Assert.Equal((decimal)Math.Log(2), MatematicaDecimal.Ln(2m));
            Assert.Throws<OverflowException>(() => MatematicaDecimal.Ln(0m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaDecimal.Ln(-1m));
            Assert.Throws<OverflowException>(() => MatematicaDecimal.Exp(1000m));
        }

        private static Racional Abs(Racional r) => r.Numerador.Sign < 0 ? -r : r;
    }
}
