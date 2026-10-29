using System;
using FormulasFinanceiras;
using FormulasFinanceiras.Internos;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Funções sem regra legal: taxa de série, WACC, taxa ao vencimento exata, duration e convexidade,
    // risco e retorno, e indicadores de valuation. Os valores esperados vêm de exemplos públicos
    // (Excel) e do título de 3 anos dos livros-texto de renda fixa, ou são contas de cabeça.
    public class TaxaValuationERiscoTests
    {
        // ---- Raiz quadrada em decimal ----------------------------------------------------

        [Fact]
        public void RaizQuadrada_TemOsDigitosDoDecimal()
        {
            Assert.Equal(1.41421356237309504880168872m, Math.Round(MatematicaDecimal.RaizQuadrada(2m), 26));
            Assert.Equal(0.02m, MatematicaDecimal.RaizQuadrada(0.0004m));
            Assert.Equal(0m, MatematicaDecimal.RaizQuadrada(0m));
            Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaDecimal.RaizQuadrada(-1m));
        }

        // ---- Taxa de série uniforme (TAXA do Excel) ---------------------------------------

        [Fact]
        public void TaxaSerie_ExemploDaFuncaoTaxaDoExcel()
        {
            // TAXA(48; -200; 8000): 0,77% ao mês, 9,24% ao ano (× 12), no exemplo da Microsoft.
            var taxa = MatematicaFinanceira.TaxaSeriePorValorPresente(8000m, 200m, 48m);
            Assert.Equal(0.0077m, Math.Round(taxa, 4));
            Assert.Equal(0.0924m, Math.Round(taxa * 12, 4));
        }

        [Theory]
        [InlineData("1000", "0.01", "12")]
        [InlineData("250000", "0.0089", "360")]
        [InlineData("1000", "-0.02", "6")]
        [InlineData("1000", "2.5", "3")]
        [InlineData("1000", "0.015", "7.5")]
        public void TaxaSerie_RecuperaATaxaDaParcela(string valorPresente, string taxa, string periodos)
        {
            var vp = decimal.Parse(valorPresente, System.Globalization.CultureInfo.InvariantCulture);
            var i = decimal.Parse(taxa, System.Globalization.CultureInfo.InvariantCulture);
            var n = decimal.Parse(periodos, System.Globalization.CultureInfo.InvariantCulture);
            var parcela = MatematicaFinanceira.PagamentoPorValorPresente(vp, i, n);
            Assert.Equal(i, Math.Round(MatematicaFinanceira.TaxaSeriePorValorPresente(vp, parcela, n), 12));
        }

        [Fact]
        public void TaxaSerie_SemJurosEZeroExato()
        {
            Assert.Equal(0m, MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 250m, 4m));
            // 4 parcelas de 240 (960) pagam 1000: a taxa é negativa, e é a que zera 1000 = 240 × (1 − (1 + i)^−4) / i.
            var taxa = MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 240m, 4m);
            Assert.True(taxa < 0m && taxa > -1m);
            var valorPresente = 240.0 * (1 - Math.Pow(1 + (double)taxa, -4)) / (double)taxa;
            Assert.InRange(valorPresente, 1000 - 1e-9, 1000 + 1e-9);
        }

        // C-02 da auditoria: com 0 < n < 1 a raiz fica acima do limite inicial da bisseção.
        [Fact]
        public void TaxaSerie_ComMenosDeUmPeriodo_ResolveOValorFinal()
        {
            // 100 × (1 + i)^−0,5 = 1  →  1 + i = 100² = 10.000.
            Assert.Equal(9999m, Math.Round(MatematicaFinanceira.TaxaSeriePorValorPresente(1m, 0m, 0.5m, valorFuturo: 100m), 6));
            // 10 × (1 + i)^−0,9 = 1  →  i = 10^(1/0,9) − 1.
            var esperado = (decimal)(Math.Pow(10, 1 / 0.9) - 1);
            Assert.Equal(esperado, MatematicaFinanceira.TaxaSeriePorValorPresente(1m, 0m, 0.9m, valorFuturo: 10m), 8);
        }

        [Fact]
        public void TaxaSerie_ComMenosDeUmPeriodo_DevolveATaxaQueZeraOResiduo()
        {
            var taxa = MatematicaFinanceira.TaxaSeriePorValorPresente(1m, 3m, 0.5m, valorFuturo: 100m);
            var valorPresente = MatematicaFinanceira.ValorPresente(100m, taxa, 0.5m)
                + 3m * (1 - MatematicaFinanceira.ValorPresente(1m, taxa, 0.5m)) / taxa;
            Assert.Equal(1m, valorPresente, 8);
        }

        [Fact]
        public void TaxaSerie_ValidaEntradas()
        {
            Assert.Equal("valorPresente", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(0m, 100m, 12m)).ParamName);
            Assert.Equal("pagamento", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, -100m, 12m)).ParamName);
            Assert.Equal("numeroPeriodos", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 100m, 0m)).ParamName);
        }

        // ---- WACC ---------------------------------------------------------------------------

        [Fact]
        public void WACC_PonderaPeloValorEDescontaOImpostoDaDivida()
        {
            Assert.Equal(0.1164m, AnaliseInvestimentos.WACC(600m, 400m, 0.15m, 0.10m, 0.34m));
            // Sem dívida, é o custo do capital próprio; sem capital próprio, o custo da dívida após o imposto.
            Assert.Equal(0.15m, AnaliseInvestimentos.WACC(1000m, 0m, 0.15m, 0.10m, 0.34m));
            Assert.Equal(0.066m, AnaliseInvestimentos.WACC(0m, 1000m, 0.15m, 0.10m, 0.34m));
        }

        [Fact]
        public void WACC_ValidaEntradas()
        {
            Assert.Equal("valorCapitalProprio", Assert.Throws<ArgumentOutOfRangeException>(() => AnaliseInvestimentos.WACC(-1m, 400m, 0.15m, 0.10m, 0.34m)).ParamName);
            Assert.Equal("valorDivida", Assert.Throws<ArgumentOutOfRangeException>(() => AnaliseInvestimentos.WACC(600m, -1m, 0.15m, 0.10m, 0.34m)).ParamName);
            Assert.Equal("valorDivida", Assert.Throws<ArgumentException>(() => AnaliseInvestimentos.WACC(0m, 0m, 0.15m, 0.10m, 0.34m)).ParamName);
        }

        // ---- Taxa ao vencimento exata -------------------------------------------------------

        [Theory]
        [InlineData("10", "100", "0.12", 3)]
        [InlineData("10", "100", "0.08", 3)]
        [InlineData("0", "1000", "0.10", 5)]
        [InlineData("48.80885", "1000", "0.065", 20)]
        [InlineData("5", "0", "0.05", 10)]
        public void TaxaAoVencimento_RecuperaATaxaDoPreco(string cupom, string face, string taxa, int periodos)
        {
            var c = decimal.Parse(cupom, System.Globalization.CultureInfo.InvariantCulture);
            var f = decimal.Parse(face, System.Globalization.CultureInfo.InvariantCulture);
            var y = decimal.Parse(taxa, System.Globalization.CultureInfo.InvariantCulture);
            var preco = MatematicaFinanceira.ValorPresenteSerieUniforme(c, y, periodos) + RendaFixa.PrecoZeroCupom(f, y, periodos);
            Assert.Equal(y, Math.Round(RendaFixa.TaxaAoVencimento(c, f, preco, periodos), 12));
        }

        [Fact]
        public void TaxaAoVencimento_AoParEATaxaDoCupom()
        {
            Assert.Equal(0.10m, Math.Round(RendaFixa.TaxaAoVencimento(10m, 100m, 100m, 3), 12));
            // Abaixo do par, a taxa supera o cupom; acima, fica abaixo.
            Assert.True(RendaFixa.TaxaAoVencimento(10m, 100m, 95m, 3) > 0.10m);
            Assert.True(RendaFixa.TaxaAoVencimento(10m, 100m, 105m, 3) < 0.10m);
        }

        [Fact]
        public void TaxaAoVencimento_ValidaEntradas()
        {
            Assert.Equal("cupomPorPeriodo", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TaxaAoVencimento(-1m, 100m, 100m, 3)).ParamName);
            Assert.Equal("valorFace", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TaxaAoVencimento(10m, -1m, 100m, 3)).ParamName);
            Assert.Equal("preco", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TaxaAoVencimento(10m, 100m, 0m, 3)).ParamName);
            Assert.Equal("numeroPeriodos", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TaxaAoVencimento(10m, 100m, 100m, 0)).ParamName);
            Assert.Equal("valorFace", Assert.Throws<ArgumentException>(() => RendaFixa.TaxaAoVencimento(0m, 0m, 100m, 3)).ParamName);
        }

        // ---- Duration e convexidade ----------------------------------------------------------

        // Título de 3 anos, cupom anual de 10, face 100, taxa de 10%: preço 100. Exemplo clássico dos
        // livros-texto (duration de Macaulay ≈ 2,7355 anos), conferido aqui com 40 dígitos.
        private static readonly decimal[] TituloTresAnos = { 10m, 10m, 110m };

        [Fact]
        public void Duration_TituloDeTresAnosDoLivroTexto()
        {
            var macaulay = RendaFixa.DurationMacaulay(TituloTresAnos, 0.10m);
            Assert.Equal(2.735537190082644628099m, Math.Round(macaulay, 21));
            Assert.Equal(2.486851990984222389181m, Math.Round(RendaFixa.DurationModificada(macaulay, 0.10m), 21));
            Assert.Equal(8.756232497780206270064m, Math.Round(RendaFixa.Convexidade(TituloTresAnos, 0.10m), 21));
        }

        [Fact]
        public void Duration_DeZeroCupomEOPrazo()
        {
            Assert.Equal(5m, RendaFixa.DurationMacaulay(new[] { 0m, 0m, 0m, 0m, 1000m }, 0.07m));
            // Convexidade de zero-cupom: n(n + 1) / (1 + y)².
            Assert.Equal(Math.Round(30m / 1.07m / 1.07m, 20), Math.Round(RendaFixa.Convexidade(new[] { 0m, 0m, 0m, 0m, 1000m }, 0.07m), 20));
        }

        [Fact]
        public void Duration_EstimaAVariacaoDoPreco()
        {
            // Com duration e convexidade, o erro da estimativa para 1 ponto percentual fica abaixo de 0,01%.
            var precoBase = AnaliseInvestimentos.VPL(0m, TituloTresAnos, 0.10m);
            var precoNovo = AnaliseInvestimentos.VPL(0m, TituloTresAnos, 0.11m);
            var dmod = RendaFixa.DurationModificada(RendaFixa.DurationMacaulay(TituloTresAnos, 0.10m), 0.10m);
            var estimada = RendaFixa.VariacaoPrecoEstimada(dmod, RendaFixa.Convexidade(TituloTresAnos, 0.10m), 0.01m);
            Assert.InRange(estimada - (precoNovo / precoBase - 1), -0.0001m, 0.0001m);
            Assert.Equal(-0.02m, RendaFixa.VariacaoPrecoEstimada(2m, 0m, 0.01m));
        }

        [Fact]
        public void Duration_ValidaEntradas()
        {
            Assert.Equal("fluxos", Assert.Throws<ArgumentException>(() => RendaFixa.DurationMacaulay(ReadOnlySpan<decimal>.Empty, 0.1m)).ParamName);
            Assert.Equal("fluxos", Assert.Throws<ArgumentException>(() => RendaFixa.Convexidade(new[] { 10m, -11m }, 0.1m)).ParamName);
            Assert.Equal("taxaPorPeriodo", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.DurationMacaulay(TituloTresAnos, -1m)).ParamName);
            Assert.Equal("taxaPorPeriodo", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.DurationModificada(2m, -1m)).ParamName);
            // Taxa perto de −100%: o desconto estoura o decimal em vez de dividir por zero.
            Assert.Throws<OverflowException>(() => RendaFixa.DurationMacaulay(new decimal[40], -0.999999m));
        }

        // ---- Risco e retorno -------------------------------------------------------------------

        [Fact]
        public void Volatilidade_EODesvioPadraoAmostral()
        {
            Assert.Equal(0.02m, MercadoFinanceiro.Volatilidade(new[] { 0.02m, 0.04m, 0.06m }));
            // DESVPAD.A(1; 2; 3; 4; 5) = √2,5.
            Assert.Equal(1.58113883008418966599944677m, Math.Round(MercadoFinanceiro.Volatilidade(new[] { 1m, 2m, 3m, 4m, 5m }), 26));
            Assert.Equal(0m, MercadoFinanceiro.Volatilidade(new[] { 0.01m, 0.01m }));
            Assert.Equal("retornos", Assert.Throws<ArgumentException>(() => MercadoFinanceiro.Volatilidade(new[] { 0.01m })).ParamName);
        }

        [Fact]
        public void Volatilidade_AnualizaPelaRaizDosPeriodos()
        {
            Assert.Equal(0.04m, MercadoFinanceiro.AnualizarVolatilidade(0.02m, 4m));
            Assert.Equal(0.034641016151377545870548927m, Math.Round(MercadoFinanceiro.AnualizarVolatilidade(0.01m, 12m), 27));
            Assert.Equal("volatilidadePorPeriodo", Assert.Throws<ArgumentOutOfRangeException>(() => MercadoFinanceiro.AnualizarVolatilidade(-0.01m, 12m)).ParamName);
            Assert.Equal("periodosPorAno", Assert.Throws<ArgumentOutOfRangeException>(() => MercadoFinanceiro.AnualizarVolatilidade(0.01m, 0m)).ParamName);
        }

        [Fact]
        public void IndiceSharpe_ExcessoSobreAVolatilidade()
        {
            Assert.Equal(0.25m, MercadoFinanceiro.IndiceSharpe(0.15m, 0.10m, 0.20m));
            Assert.Equal(-0.5m, MercadoFinanceiro.IndiceSharpe(0.05m, 0.10m, 0.10m));
            Assert.Equal("volatilidade", Assert.Throws<ArgumentOutOfRangeException>(() => MercadoFinanceiro.IndiceSharpe(0.15m, 0.10m, 0m)).ParamName);
        }

        [Fact]
        public void Beta_EAInclinacaoDosRetornos()
        {
            // Ativo = 1,5 × mercado + 1%: beta 1,5 (a constante não muda a inclinação).
            var mercado = new[] { 0.03m, -0.01m, 0.02m, 0.05m, -0.04m };
            var ativo = Array.ConvertAll(mercado, r => 1.5m * r + 0.01m);
            Assert.Equal(1.5m, Math.Round(Acoes.Beta(ativo, mercado), 20));
            Assert.Equal(1m, Math.Round(Acoes.Beta(mercado, mercado), 20));
            // INCLINAÇÃO({1; 3; 2}; {1; 2; 3}) = 0,5.
            Assert.Equal(0.5m, Acoes.Beta(new[] { 1m, 3m, 2m }, new[] { 1m, 2m, 3m }));
        }

        [Fact]
        public void Beta_ValidaEntradas()
        {
            Assert.Equal("retornosAtivo", Assert.Throws<ArgumentException>(() => Acoes.Beta(new[] { 0.01m }, new[] { 0.01m })).ParamName);
            Assert.Equal("retornosMercado", Assert.Throws<ArgumentException>(() => Acoes.Beta(new[] { 0.01m, 0.02m }, new[] { 0.01m, 0.02m, 0.03m })).ParamName);
            Assert.Equal("retornosMercado", Assert.Throws<ArgumentException>(() => Acoes.Beta(new[] { 0.01m, 0.02m }, new[] { 0.01m, 0.01m })).ParamName);
        }

        // ---- Valuation -----------------------------------------------------------------------

        [Fact]
        public void ValorDaFirma_EMultiploSobreEBITDA()
        {
            Assert.Equal(1300m, Acoes.ValorDaFirma(1000m, 400m, 100m));
            Assert.Equal(900m, Acoes.ValorDaFirma(1000m, 0m, 100m));
            Assert.Equal(5m, Acoes.ValorDaFirmaSobreEBITDA(1300m, 260m));
            Assert.Equal("ebitda", Assert.Throws<ArgumentOutOfRangeException>(() => Acoes.ValorDaFirmaSobreEBITDA(1300m, 0m)).ParamName);
        }

        [Fact]
        public void DividaLiquida_ESobreEBITDA()
        {
            Assert.Equal(300m, IndicadoresFinanceiros.DividaLiquida(400m, 100m));
            Assert.Equal(-50m, IndicadoresFinanceiros.DividaLiquida(100m, 150m));
            Assert.Equal(2.5m, IndicadoresFinanceiros.DividaLiquidaSobreEBITDA(300m, 120m));
            Assert.Equal("ebitda", Assert.Throws<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.DividaLiquidaSobreEBITDA(300m, 0m)).ParamName);
        }

        [Fact]
        public void ValorEconomicoAgregado_EONopatMenosOCustoDoCapital()
        {
            Assert.Equal(420m, IndicadoresFinanceiros.ValorEconomicoAgregado(1000m, 0.34m, 2000m, 0.12m));
            // Zero quando o ROIC é igual ao custo de capital.
            var roic = IndicadoresFinanceiros.ROIC(1000m, 0.34m, 2000m);
            Assert.Equal(0m, IndicadoresFinanceiros.ValorEconomicoAgregado(1000m, 0.34m, 2000m, roic));
        }
    }
}
