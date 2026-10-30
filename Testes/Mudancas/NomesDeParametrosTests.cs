using System;
using System.Linq;
using System.Reflection;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Mudancas
{
    // C-16 da auditoria: um nome por conceito nos parâmetros das oito classes públicas. `taxa`, `prazo` e
    // `valorDeFace` viraram `taxaPorPeriodo`, `numeroPeriodos` e `valorFace`; o teste impede a volta.
    public class NomesDeParametrosTests
    {
        private static readonly Type[] Classes =
        {
            typeof(MatematicaFinanceira), typeof(Bancario), typeof(Contabil), typeof(IndicadoresFinanceiros),
            typeof(AnaliseInvestimentos), typeof(Acoes), typeof(RendaFixa), typeof(MercadoFinanceiro), typeof(CalendarioAnbima),
        };

        // `TaxaEquivalente(taxa, ...)`: aqui `taxa` é a taxa de origem, e o nome diz o que ela é.
        private static bool Excecao(MethodInfo m, ParameterInfo p) => m.Name == nameof(MatematicaFinanceira.TaxaEquivalente) && p.Name == "taxa";

        [Theory]
        [InlineData("taxa")]
        [InlineData("prazo")]
        [InlineData("valorDeFace")]
        public void NenhumMetodoPublicoUsaONomeAntigo(string nome)
        {
            var usos = Classes
                .SelectMany(c => c.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                .SelectMany(m => m.GetParameters().Where(p => p.Name == nome && !Excecao(m, p)).Select(p => $"{m.DeclaringType!.Name}.{m.Name}"))
                .ToList();
            Assert.Empty(usos);
        }

        [Fact]
        public void OsNomesNovosAparecemNosParamName()
        {
            Assert.Equal("numeroPeriodos", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.ValorFuturoCapitalizacaoContinua(100m, 0.05m, -1m)).ParamName);
            Assert.Equal("taxaPorPeriodo", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TempoDuplicacaoCapitalizacaoContinua(0m)).ParamName);
            Assert.Equal("valorFace", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TaxaEfetivaDeAntecipacao(0m, 100m, 30m)).ParamName);
            Assert.Equal("numeroPeriodos", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TaxaZeroCupom(1000m, 900m, 0m)).ParamName);
        }
    }
}
