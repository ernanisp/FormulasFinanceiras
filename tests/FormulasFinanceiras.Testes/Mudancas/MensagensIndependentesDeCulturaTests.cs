using System;
using System.Globalization;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Mudancas
{
    // As mensagens são em português, então os números nelas não podem seguir a cultura da máquina.
    public class MensagensIndependentesDeCulturaTests
    {
        [Theory]
        [InlineData("")]
        [InlineData("en-US")]
        [InlineData("pt-BR")]
        public void Mensagem_ComNumero_UsaSeparadorDoPortugues(string cultura)
        {
            var anterior = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultura);
            try
            {
                var erro = Assert.Throws<ArgumentOutOfRangeException>(
                    () => Bancario.TabelaSAC(1000m, 0.01m, Bancario.MaximoDeParcelas + 1));
                Assert.Contains("1.500.000.000", erro.Message);
            }
            finally
            {
                CultureInfo.CurrentCulture = anterior;
            }
        }
    }
}
