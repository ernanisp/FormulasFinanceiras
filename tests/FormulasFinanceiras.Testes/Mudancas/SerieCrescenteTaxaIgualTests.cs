using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Mudancas
{
    // C-15 da auditoria: nas séries crescentes, i = g dividia por i − g e lançava ArgumentException,
    // embora o limite exista. Passa a devolver o limite (como a taxa zero das séries uniformes).
    //
    // Limites, com i = g (cada pagamento Pk = P1 × (1 + g)^(k−1)):
    //   VP = Σ Pk / (1 + i)^k            = n × P1 / (1 + i)
    //   VF = Σ Pk × (1 + i)^(n − k)      = n × P1 × (1 + i)^(n − 1)
    // e os dois primeiros pagamentos são as inversas dessas duas.
    public class SerieCrescenteTaxaIgualTests
    {
        // Com n fracionário a fórmula geral passa por Math.Pow (~15 dígitos) e perde precisão por
        // cancelamento perto de i = g: com 1e-12 o vizinho erra na quinta casa. Por isso o vizinho fica a 1e-6.
        private const decimal Epsilon = 1e-6m;

        [Fact]
        public void ValorPresente_ComTaxasIguais_DevolveOLimite()
        {
            // 5 × 110 / 1,1 = 500
            Assert.Equal(500m, MatematicaFinanceira.ValorPresenteSerieCrescente(110m, 0.1m, 0.1m, 5m));
            Assert.Equal(0m, MatematicaFinanceira.ValorPresenteSerieCrescente(110m, 0.1m, 0.1m, 0m));
        }

        [Fact]
        public void ValorFuturo_ComTaxasIguais_DevolveOLimite()
        {
            // 5 × 100 × 1,1^4 = 732,05
            Assert.Equal(732.05m, MatematicaFinanceira.ValorFuturoSerieCrescente(100m, 0.1m, 0.1m, 5m));
            Assert.Equal(0m, MatematicaFinanceira.ValorFuturoSerieCrescente(100m, 0.1m, 0.1m, 0m));
        }

        [Fact]
        public void PrimeiroPagamento_ComTaxasIguais_DevolveOLimite()
        {
            // inversas dos dois limites acima
            Assert.Equal(110m, MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorPresente(500m, 0.1m, 0.1m, 5m));
            Assert.Equal(100m, MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorFuturo(732.05m, 0.1m, 0.1m, 5m));
        }

        [Theory]
        [InlineData("0.1", "5")]
        [InlineData("-0.02", "12")]
        [InlineData("0.035", "2.5")]
        [InlineData("0", "7")]
        public void ComTaxasIguais_AsQuatroFuncoesSaoContinuas(string taxa, string periodos)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var i = decimal.Parse(taxa, inv);
            var n = decimal.Parse(periodos, inv);
            Continuo(g => MatematicaFinanceira.ValorPresenteSerieCrescente(123.45m, i, g, n), i);
            Continuo(g => MatematicaFinanceira.ValorFuturoSerieCrescente(123.45m, i, g, n), i);
            Continuo(g => MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorPresente(1000m, i, g, n), i);
            Continuo(g => MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorFuturo(1000m, i, g, n), i);
        }

        // O valor com g = i fica a menos de 0,01% dos valores com g = i ± Epsilon.
        private static void Continuo(Func<decimal, decimal> comCrescimento, decimal i)
        {
            var limite = comCrescimento(i);
            foreach (var vizinho in new[] { comCrescimento(i - Epsilon), comCrescimento(i + Epsilon) })
                Assert.InRange(vizinho, limite - Math.Abs(limite) * 1e-4m, limite + Math.Abs(limite) * 1e-4m);
        }
    }
}
