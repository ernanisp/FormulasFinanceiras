using System;
using FormulasFinanceiras;
using FormulasFinanceiras.Compatibilidade;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Comportamentos que só existem na API nova (ainda interna; pública na Fase 5). Os nomes
    // antigos continuam com o comportamento do 1.3.1 nesses pontos.
    public class ApiNovaTests
    {
        // ---- (d) Média ponderada normalizada, decisão 4 do docs/interno/analise.md ---------------

        [Fact]
        public void MediaPonderada_DividePelaSomaDosPesos()
        {
            // Exemplo do analise.md §2.2: (0,06·2 + 0,05·2 + 0,02·4) / (2 + 2 + 4) = 0,30 / 8 = 0,0375.
            var media = MatematicaFinanceira.MediaPonderada(new[] { 0.06m, 0.05m, 0.02m }, new[] { 2m, 2m, 4m });
            Assert.Equal(0.0375m, media);
        }

        [Fact]
        public void MediaPonderada_NomeAntigoMantemASomaDosProdutos()
        {
            var pares = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<decimal, decimal>>
            {
                new(0.06m, 2m), new(0.05m, 2m), new(0.02m, 4m),
            };
            Assert.Equal(0.30m, GeneralFinanceFormulas.CalcWeightedAverage(pares));
        }

        [Fact]
        public void MediaPonderada_ValidaEntradas()
        {
            Assert.Throws<ArgumentException>(() => MatematicaFinanceira.MediaPonderada(ReadOnlySpan<decimal>.Empty, ReadOnlySpan<decimal>.Empty));
            Assert.Throws<ArgumentException>(() => MatematicaFinanceira.MediaPonderada(new[] { 1m, 2m }, new[] { 1m }));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.MediaPonderada(new[] { 1m, 2m }, new[] { 1m, -1m }));
            Assert.Throws<ArgumentException>(() => MatematicaFinanceira.MediaPonderada(new[] { 1m, 2m }, new[] { 0m, 0m }));
        }

        // ---- PEG com crescimento em fração -----------------------------------------------

        [Fact]
        public void PEG_RecebeCrescimentoEmFracao()
        {
            // Convenção de mercado: P/L 15 e crescimento de 10% ao ano dão PEG 1,5 (analise.md §2.2).
            Assert.Equal(1.5m, Acoes.PEG(15m, 0.10m));
            // O nome antigo continua esperando pontos percentuais.
            Assert.Equal(1.5m, FinancialFormulas.CalcPegRatio(15m, 10m));
        }

        // ---- BaseDias --------------------------------------------------------------------

        [Theory]
        [InlineData(360, "90")]
        [InlineData(365, "91.25")]
        [InlineData(252, "63")]
        public void PrazoMedioRecebimento_UsaABaseDeDias(int diasPorAno, string esperado)
        {
            // Contas a receber de 250 sobre receita de 1000: um quarto do ano. Os valores do enum
            // são os próprios dias por ano (BaseDias é interno até a Fase 5).
            var prazo = IndicadoresFinanceiros.PrazoMedioRecebimento(250m, 1000m, (BaseDias)diasPorAno);
            Assert.Equal(decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture), prazo);
        }

        [Fact]
        public void BaseDias_PadraoEhCorridos365()
        {
            // 250 × 365 / 1000 e (1000 − 950) / 950 × 365 / 90, contas de cabeça (valores com 28 dígitos
            // conferidos em Python com Decimal), e não a comparação com o nome antigo, que chama o mesmo código.
            Assert.Equal(91.25m, IndicadoresFinanceiros.PrazoMedioRecebimento(250m, 1000m));
            Assert.Equal(91.25m, FinancialFormulas.CalcReceivablesConversionPeriod(250m, 1000m));
            Assert.InRange(RendaFixa.RentabilidadeAnualizadaSimples(1000m, 950m, 90m), 0.2134502923976608187134502923m - 1e-25m, 0.2134502923976608187134502923m + 1e-25m);
        }

        [Fact]
        public void BaseDias_ValorDesconhecido_LancaArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.PrazoMedioEstocagemPorGiro(4m, (BaseDias)100));
        }

        // ---- VPL sobre ReadOnlySpan<decimal> ---------------------------------------------

        [Fact]
        public void VPL_ComSpan_BateComOValorCalculadoPorFora()
        {
            decimal[] fluxos = { 35_000m, 55_000m, 45_000m, 20_000m, 5_000m };
            // −100.000 + Σ FCt / 1,04^t, somado em Python com Decimal de 40 dígitos.
            const decimal esperado = 45714.99336440493087669306989m;
            Assert.InRange(AnaliseInvestimentos.VPL(100_000m, fluxos, 0.04m), esperado - 1e-18m, esperado + 1e-18m);
            Assert.InRange(CorporateFormulas.CalcNetPresentValue(100_000m, fluxos, 0.04m), esperado - 1e-18m, esperado + 1e-18m);
        }

        [Fact]
        public void VPL_SemFluxos_DevolveMenosOInvestimento()
        {
            Assert.Equal(-1000m, AnaliseInvestimentos.VPL(1000m, ReadOnlySpan<decimal>.Empty, 0.1m));
        }

        // C-11 da auditoria: o fator de desconto acumulado estoura ou zera antes de dividir.
        [Theory]
        [InlineData("-0.99", 30)]
        [InlineData("10", 40)]
        public void VPL_ComFatorForaDoIntervalo_LancaOverflowComMensagemEmPortugues(string taxa, int quantidade)
        {
            var fluxos = new decimal[quantidade];
            Array.Fill(fluxos, 1m);
            var ex = Assert.Throws<OverflowException>(() =>
                AnaliseInvestimentos.VPL(0m, fluxos, decimal.Parse(taxa, System.Globalization.CultureInfo.InvariantCulture)));
            Assert.Contains("intervalo representável", ex.Message);
        }

        // ---- Parâmetros novos com padrão que preserva o resultado ------------------------

        [Fact]
        public void LPA_DeduzDividendosPreferenciais()
        {
            // CPC 41: o lucro atribuível aos ordinaristas desconta os dividendos preferenciais.
            Assert.Equal(9m, Acoes.LPA(1000m, 100m, dividendosPreferenciais: 100m));
            Assert.Equal(10m, Acoes.LPA(1000m, 100m));
            Assert.Equal(10m, StocksBondsFormulas.CalcEarningsPerShare(1000m, 100m));
        }

        [Fact]
        public void ReceitaLiquida_DeduzTributosSobreVendas()
        {
            // Lei 6.404/1976, art. 187, I: a receita líquida desconta os tributos sobre as vendas.
            Assert.Equal(750m, Contabil.ReceitaLiquida(1000m, 50m, tributosSobreVendas: 200m));
            Assert.Equal(950m, Contabil.ReceitaLiquida(1000m, 50m));
            Assert.Equal(950m, FinancialFormulas.CalcSalesRevenue(1000m, 50m));
        }
    }
}
