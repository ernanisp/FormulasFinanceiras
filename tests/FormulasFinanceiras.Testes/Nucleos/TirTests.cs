using System;
using System.Linq;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // TIR, TIRM, XVPL e XTIR: funções novas da Fase 4, sem regra legal. Referência: exemplos da
    // documentação do Excel (TIR, MTIR, XVPL, XTIR).
    public class TirTests
    {
        [Fact]
        public void TIR_DevolveOJuroExato()
        {
            Assert.Equal(0.10m, Math.Round(AnaliseInvestimentos.TIR(new[] { -100m, 110m }), 12));
            Assert.Equal(0.10m, Math.Round(AnaliseInvestimentos.TIR(new[] { -1000m, 0m, 0m, 1331m }), 12));
        }

        [Fact]
        public void TIR_ExemploDoExcel()
        {
            var tir = AnaliseInvestimentos.TIR(new[] { -70000m, 12000m, 15000m, 18000m, 21000m, 26000m });
            Assert.InRange(tir, 0.0866m, 0.0867m);
            var tirSemUltimo = AnaliseInvestimentos.TIR(new[] { -70000m, 12000m, 15000m, 18000m, 21000m });
            Assert.InRange(tirSemUltimo, -0.0213m, -0.0212m);
        }

        // C-03 da auditoria: em fluxos longos o valor na grade vira ∞ − ∞ = NaN e Math.Sign(NaN) lança
        // ArithmeticException. Com chute fora do padrão, a TIR devolve uma raiz ou ArgumentException.
        [Theory]
        [InlineData(5.0)]
        [InlineData(-0.999)]
        [InlineData(0.1)]
        public void TIR_FluxosLongosComSinalFinalNegativo_NaoLancaArithmeticException(double chute)
        {
            var fluxos = new[] { -1000m }.Concat(Enumerable.Repeat(10m, 70)).Append(-5m).ToArray();
            ConferirRaizOuArgumentException(fluxos, (decimal)chute);
        }

        [Theory]
        [InlineData(-0.99)]
        [InlineData(50.0)]
        [InlineData(0.1)]
        public void TIR_FluxosLongosComTresParcelasPositivas_NaoLancaArithmeticException(double chute)
        {
            var fluxos = new[] { -100m }.Concat(Enumerable.Repeat(3m, 78)).Append(-50m).ToArray();
            ConferirRaizOuArgumentException(fluxos, (decimal)chute);
        }

        // Mesma família do C-11: com taxa de financiamento perto de −100% e muitos fluxos, o fator de
        // desconto arredonda para zero e a divisão lançava DivideByZeroException.
        [Fact]
        public void TIRM_ComFatorDeDescontoQueZera_LancaOverflowComMensagemEmPortugues()
        {
            var fluxos = new[] { -100m }.Concat(Enumerable.Repeat(3m, 78)).Append(-50m).ToArray();
            var ex = Assert.Throws<OverflowException>(() => AnaliseInvestimentos.TIRM(fluxos, -0.999m, 0.1m));
            Assert.Contains("intervalo representável", ex.Message);
        }

        [Fact]
        public void XVPL_ComFatorDeDescontoQueZera_LancaOverflowComMensagemEmPortugues()
        {
            var fluxos = Enumerable.Repeat(1m, 360).ToArray();
            var datas = Enumerable.Range(0, 360).Select(k => new DateOnly(2025, 1, 1).AddDays(30 * k)).ToArray();
            var ex = Assert.Throws<OverflowException>(() => AnaliseInvestimentos.XVPL(fluxos, datas, -0.999m));
            Assert.Contains("intervalo representável", ex.Message);
        }

        private static void ConferirRaizOuArgumentException(decimal[] fluxos, decimal chute)
        {
            decimal taxa;
            try
            {
                taxa = AnaliseInvestimentos.TIR(fluxos, chute);
            }
            catch (ArgumentException)
            {
                return;
            }
            // Valor presente em double, relativo à soma dos módulos dos termos.
            double soma = 0, escala = 0;
            for (var t = 0; t < fluxos.Length; t++)
            {
                var termo = (double)fluxos[t] * Math.Pow(1 + (double)taxa, -t);
                soma += termo;
                escala += Math.Abs(termo);
            }
            Assert.InRange(Math.Abs(soma) / escala, 0, 1e-6);
        }

        [Fact]
        public void TIR_SemRaizReal_LancaArgumentException()
        {
            // −100 + 50/(1 + r) − 100/(1 + r)² tem discriminante negativo: há troca de sinal nos fluxos,
            // mas nenhuma taxa zera o valor presente.
            var ex = Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.TIR(new[] { -100m, 50m, -100m }));
            Assert.Equal("fluxos", ex.ParamName);
        }

        [Fact]
        public void TIR_ZeraOVpl()
        {
            var fluxos = new[] { 800m, 1200m, 1500m, 1800m, 2400m };
            var tir = AnaliseInvestimentos.TIR(new[] { -5000m, 800m, 1200m, 1500m, 1800m, 2400m });
            var vpl = AnaliseInvestimentos.VPL(5000m, fluxos, tir);
            Assert.True(Math.Abs(vpl) < 0.000001m, $"VPL na TIR = {vpl}");
        }

        [Fact]
        public void TIR_ChuteRuimAindaConverge()
        {
            var tir = AnaliseInvestimentos.TIR(new[] { -100m, 110m }, chute: 50m);
            Assert.Equal(0.10m, Math.Round(tir, 12));
        }

        [Fact]
        public void TIR_TaxaNegativaEAlta()
        {
            Assert.Equal(-0.5m, Math.Round(AnaliseInvestimentos.TIR(new[] { -100m, 50m }), 12));
            Assert.Equal(9m, Math.Round(AnaliseInvestimentos.TIR(new[] { -10m, 100m }), 10));
        }

        [Fact]
        public void TIR_ValidaEntradas()
        {
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.TIR(new[] { 100m }));
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.TIR(new[] { 100m, 200m }));
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.TIR(new[] { -100m, -200m }));
        }

        [Fact]
        public void TIRM_ExemploDoExcel()
        {
            var tirm = AnaliseInvestimentos.TIRM(new[] { -120000m, 39000m, 30000m, 21000m, 37000m, 46000m }, 0.10m, 0.12m);
            Assert.InRange(tirm, 0.1260m, 0.1262m);
        }

        [Fact]
        public void TIRM_UmaSaidaEUmaEntrada_EIgualATIR()
        {
            Assert.Equal(0.10m, Math.Round(AnaliseInvestimentos.TIRM(new[] { -100m, 0m, 121m }, 0.3m, 0.4m), 12));
        }

        [Fact]
        public void TIRM_ValidaEntradas()
        {
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.TIRM(new[] { 1m, 2m }, 0.1m, 0.1m));
            Assert.Throws<ArgumentOutOfRangeException>(() => AnaliseInvestimentos.TIRM(new[] { -1m, 2m }, -1m, 0.1m));
        }

        private static readonly DateOnly[] DatasDoExcel =
        [
            new(2008, 1, 1), new(2008, 3, 1), new(2008, 10, 30), new(2009, 2, 15), new(2009, 4, 1),
        ];

        private static readonly decimal[] FluxosDoExcel = [-10000m, 2750m, 4250m, 3250m, 2750m];

        [Fact]
        public void XVPL_ExemploDoExcel()
        {
            var valor = AnaliseInvestimentos.XVPL(FluxosDoExcel, DatasDoExcel, 0.09m);
            Assert.InRange(valor, 2086.64m, 2086.66m);
        }

        [Fact]
        public void XTIR_ExemploDoExcel()
        {
            var taxa = AnaliseInvestimentos.XTIR(FluxosDoExcel, DatasDoExcel);
            Assert.InRange(taxa, 0.37336m, 0.37337m);
            Assert.True(Math.Abs(AnaliseInvestimentos.XVPL(FluxosDoExcel, DatasDoExcel, taxa)) < 0.000001m);
        }

        [Fact]
        public void XTIR_UmAnoExato_DevolveOJuro()
        {
            var taxa = AnaliseInvestimentos.XTIR(new[] { -100m, 108m }, [new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1)]);
            Assert.Equal(0.08m, Math.Round(taxa, 12));
        }

        [Fact]
        public void XVPL_XTIR_ValidamDatas()
        {
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.XVPL(new[] { -1m, 2m }, [new DateOnly(2025, 1, 1)], 0.1m));
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.XVPL(new[] { -1m, 2m }, [new DateOnly(2025, 1, 2), new DateOnly(2025, 1, 1)], 0.1m));
            Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.XTIR(new[] { 1m, 2m }, [new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1)]));
        }
    }
}
