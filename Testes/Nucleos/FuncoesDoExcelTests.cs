using System;
using System.Linq;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Funções que correspondem às do Excel: IPGTO, PPGTO, PGTOJURACUM, PGTOCAPACUM, TAXA (com valor
    // futuro e tipo), NOMINAL, SDA, BDD, BDV, COVARIAÇÃO.A e CORREL. Os valores esperados são os dos
    // exemplos das páginas de ajuda da Microsoft (support.microsoft.com), conferidas em 29/10/2026; o
    // Excel devolve sinal negativo nos pagamentos, e aqui eles são positivos.
    public class FuncoesDoExcelTests
    {
        // ---- Juros e amortização de uma parcela (IPGTO e PPGTO) ---------------------------

        [Fact]
        public void JurosDaParcela_ExemplosDoIPGTO()
        {
            Assert.Equal(66.67m, Math.Round(Bancario.JurosDaParcela(8000m, 0.10m / 12, 36, 1), 2));
            Assert.Equal(292.45m, Math.Round(Bancario.JurosDaParcela(8000m, 0.10m, 3, 3), 2));
        }

        [Fact]
        public void AmortizacaoDaParcela_ExemplosDoPPGTO()
        {
            Assert.Equal(75.62m, Math.Round(Bancario.AmortizacaoDaParcela(2000m, 0.10m / 12, 24, 1), 2));
            Assert.Equal(27598.05m, Math.Round(Bancario.AmortizacaoDaParcela(200000m, 0.08m, 10, 10), 2));
        }

        [Theory]
        [InlineData("10000", "0.01", 12)]
        [InlineData("250000", "0.0089", 360)]
        [InlineData("1200", "0", 4)]
        [InlineData("5000", "-0.005", 10)]
        public void ParcelaAParcela_BateComATabelaPrice(string valor, string taxa, int n)
        {
            var pv = decimal.Parse(valor, System.Globalization.CultureInfo.InvariantCulture);
            var i = decimal.Parse(taxa, System.Globalization.CultureInfo.InvariantCulture);
            var tabela = Bancario.TabelaPrice(pv, i, n);
            foreach (var linha in tabela.Where(l => l.Numero < n))
            {
                Assert.Equal(linha.Juros, Bancario.JurosDaParcela(pv, i, n, linha.Numero), 10);
                Assert.Equal(linha.Amortizacao, Bancario.AmortizacaoDaParcela(pv, i, n, linha.Numero), 10);
            }
            // A soma de todas as amortizações quita o valor financiado.
            Assert.Equal(pv, Bancario.AmortizacaoAcumulada(pv, i, n, 1, n), 10);
        }

        // ---- Acumulados de um intervalo (PGTOJURACUM e PGTOCAPACUM) -----------------------

        [Fact]
        public void JurosAcumulados_ExemplosDoPGTOJURACUM()
        {
            Assert.Equal(11135.23213m, Math.Round(Bancario.JurosAcumulados(125000m, 0.09m / 12, 360, 13, 24), 5));
            Assert.Equal(937.5m, Bancario.JurosAcumulados(125000m, 0.09m / 12, 360, 1, 1), 20);
        }

        [Fact]
        public void AmortizacaoAcumulada_ExemplosDoPGTOCAPACUM()
        {
            Assert.Equal(934.1071234m, Math.Round(Bancario.AmortizacaoAcumulada(125000m, 0.09m / 12, 360, 13, 24), 7));
            Assert.Equal(68.27827118m, Math.Round(Bancario.AmortizacaoAcumulada(125000m, 0.09m / 12, 360, 1, 1), 8));
        }

        [Fact]
        public void Acumulados_SaoASomaDasParcelas()
        {
            var juros = Enumerable.Range(13, 12).Sum(k => Bancario.JurosDaParcela(125000m, 0.0075m, 360, k));
            var amortizacao = Enumerable.Range(13, 12).Sum(k => Bancario.AmortizacaoDaParcela(125000m, 0.0075m, 360, k));
            Assert.Equal(juros, Bancario.JurosAcumulados(125000m, 0.0075m, 360, 13, 24), 15);
            Assert.Equal(amortizacao, Bancario.AmortizacaoAcumulada(125000m, 0.0075m, 360, 13, 24), 15);
        }

        [Fact]
        public void Parcelas_ForaDoPrazo_LancamExcecao()
        {
            Assert.Equal("parcela", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.JurosDaParcela(1000m, 0.01m, 12, 0)).ParamName);
            Assert.Equal("parcela", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.AmortizacaoDaParcela(1000m, 0.01m, 12, 13)).ParamName);
            Assert.Equal("parcelaInicial", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.JurosAcumulados(1000m, 0.01m, 12, 0, 5)).ParamName);
            Assert.Equal("parcelaFinal", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.AmortizacaoAcumulada(1000m, 0.01m, 12, 1, 13)).ParamName);
            Assert.Equal("parcelaFinal", Assert.Throws<ArgumentException>(() => Bancario.JurosAcumulados(1000m, 0.01m, 12, 6, 5)).ParamName);
            Assert.Equal("valorFinanciado", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.JurosDaParcela(0m, 0.01m, 12, 1)).ParamName);
            Assert.Equal("numeroParcelas", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.JurosDaParcela(1000m, 0.01m, 0, 1)).ParamName);
        }

        // ---- TAXA com valor futuro e pagamento antecipado ---------------------------------

        [Theory]
        [InlineData("0.015", 24)]
        [InlineData("0", 12)]
        [InlineData("-0.01", 6)]
        [InlineData("0.3", 5)]
        public void TaxaSerie_ComBalao_RecuperaATaxa(string taxa, int n)
        {
            var i = decimal.Parse(taxa, System.Globalization.CultureInfo.InvariantCulture);
            var parcela = Bancario.ParcelaComBalao(10000m, 2000m, i, n);
            Assert.Equal(i, MatematicaFinanceira.TaxaSeriePorValorPresente(10000m, parcela, n, valorFuturo: 2000m), 12);
        }

        [Theory]
        [InlineData("0.02", 12)]
        [InlineData("0.005", 360)]
        [InlineData("-0.01", 6)]
        public void TaxaSerie_Antecipada_RecuperaATaxa(string taxa, int n)
        {
            var i = decimal.Parse(taxa, System.Globalization.CultureInfo.InvariantCulture);
            var parcela = MatematicaFinanceira.PagamentoAntecipadoPorValorPresente(10000m, i, n);
            Assert.Equal(i, MatematicaFinanceira.TaxaSeriePorValorPresente(10000m, parcela, n, antecipado: true), 12);
        }

        [Fact]
        public void TaxaSerie_SoComValorFuturo_EATaxaDoZeroCupom()
        {
            // Sem parcelas, a TAXA é a do título sem cupom: 1000 hoje, 1210 em 2 períodos = 10%.
            Assert.Equal(0.1m, MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 0m, 2m, valorFuturo: 1210m), 12);
            Assert.Equal(0.1m, MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 0m, 2m, 1210m, antecipado: true), 12);
        }

        [Fact]
        public void TaxaSerie_ArgumentosInvalidos()
        {
            Assert.Equal("pagamento", Assert.Throws<ArgumentException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 0m, 12m)).ParamName);
            Assert.Equal("valorFuturo", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 100m, 12m, -1m)).ParamName);
            Assert.Equal("valorPresente", Assert.Throws<ArgumentException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(100m, 100m, 12m, antecipado: true)).ParamName);
            Assert.Equal("numeroPeriodos", Assert.Throws<ArgumentException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 100m, 1m, antecipado: true)).ParamName);
            Assert.Equal("numeroPeriodos", Assert.Throws<ArgumentException>(() => MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 100m, 0.5m, 50m, antecipado: true)).ParamName);
        }

        // ---- NOMINAL ----------------------------------------------------------------------

        [Fact]
        public void TaxaNominal_ExemploDoNOMINAL()
        {
            Assert.Equal(0.05250032m, Math.Round(MatematicaFinanceira.TaxaEfetivaParaNominal(0.053543m, 4m), 8));
        }

        [Theory]
        [InlineData("0.12", "12")]
        [InlineData("0.0525", "4")]
        [InlineData("-0.05", "2")]
        [InlineData("0.10", "2.5")]
        public void TaxaNominal_EOInversoDaEfetiva(string nominal, string capitalizacoes)
        {
            var taxa = decimal.Parse(nominal, System.Globalization.CultureInfo.InvariantCulture);
            var m = decimal.Parse(capitalizacoes, System.Globalization.CultureInfo.InvariantCulture);
            var efetiva = MatematicaFinanceira.TaxaNominalParaEfetiva(taxa, m);
            Assert.Equal(taxa, MatematicaFinanceira.TaxaEfetivaParaNominal(efetiva, m), 14);
        }

        [Fact]
        public void TaxaNominal_ArgumentosInvalidos()
        {
            Assert.Equal("taxaEfetiva", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaEfetivaParaNominal(-1m, 4m)).ParamName);
            Assert.Equal("capitalizacoesPorPeriodo", Assert.Throws<ArgumentOutOfRangeException>(() => MatematicaFinanceira.TaxaEfetivaParaNominal(0.1m, 0m)).ParamName);
        }

        // ---- Soma dos dígitos (SDA) -------------------------------------------------------

        [Fact]
        public void SomaDosDigitos_ExemplosDoSDA()
        {
            Assert.Equal(4090.91m, Math.Round(Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 1m), 2));
            Assert.Equal(409.09m, Math.Round(Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 10m), 2));
        }

        [Fact]
        public void SomaDosDigitos_DepreciaAteOResidual()
        {
            var total = Enumerable.Range(1, 10).Sum(p => Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, p));
            Assert.Equal(22500m, total, 20);
        }

        [Fact]
        public void SomaDosDigitos_PeriodoForaDaVidaUtil_LancaExcecao()
        {
            Assert.Equal("periodo", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 11m)).ParamName);
            Assert.Equal("periodo", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 0m)).ParamName);
            Assert.Equal("vidaUtil", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 0m, 1m)).ParamName);
        }

        // ---- Saldo decrescente (BDD) ------------------------------------------------------

        [Fact]
        public void SaldoDecrescenteDuplo_ExemplosDoBDD()
        {
            Assert.Equal(1.32m, Math.Round(Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 3650m, 1), 2));
            Assert.Equal(40m, Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 120m, 1, 2m), 20);
            Assert.Equal(480m, Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 1, 2m));
            Assert.Equal(306m, Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 2, 1.5m));
            Assert.Equal(22.12m, Math.Round(Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 10), 2));
        }

        [Fact]
        public void SaldoDecrescenteDuplo_TaxaDe100PorCento_DepreciaTudoNoPrimeiroPeriodo()
        {
            Assert.Equal(2100m, Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 2m, 1));
            Assert.Equal(0m, Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 2m, 2));
        }

        [Fact]
        public void SaldoDecrescenteDuplo_ArgumentosInvalidos()
        {
            Assert.Equal("valorResidual", Assert.Throws<ArgumentException>(() => Contabil.DepreciacaoSaldoDecrescenteDuplo(100m, 300m, 10m, 1)).ParamName);
            Assert.Equal("periodo", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 11)).ParamName);
            Assert.Equal("periodo", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 0)).ParamName);
            Assert.Equal("fator", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 1, 0m)).ParamName);
            Assert.Equal("custoAquisicao", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSaldoDecrescenteDuplo(-1m, 0m, 10m, 1)).ParamName);
        }

        // ---- Saldo decrescente com troca para o linear (BDV) ------------------------------

        [Fact]
        public void TrocaParaLinear_ExemplosDoBDV()
        {
            Assert.Equal(1.32m, Math.Round(Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 300m, 3650, 1), 2));
            Assert.Equal(40m, Math.Round(Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 300m, 120, 1), 2));
            Assert.Equal(480m, Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 300m, 10, 1));
            // BDV(2400; 300; 120; 6; 18) soma os meses 7 a 18.
            Assert.Equal(396.31m, Math.Round(SomaBdv(2400m, 300m, 120, 7, 18, 2m), 2));
            Assert.Equal(311.81m, Math.Round(SomaBdv(2400m, 300m, 120, 7, 18, 1.5m), 2));
        }

        [Fact]
        public void TrocaParaLinear_TrocaNoSetimoAnoSemResidual()
        {
            Assert.Equal(157.2864m, Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 0m, 10, 6));
            for (var periodo = 7; periodo <= 10; periodo++)
                Assert.Equal(157.2864m, Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 0m, 10, periodo));
        }

        [Theory]
        [InlineData("2400", "300", 10, "2")]
        [InlineData("2400", "0", 10, "2")]
        [InlineData("10000", "1000", 7, "1.5")]
        [InlineData("50000", "0", 120, "2")]
        [InlineData("50000", "5000", 60, "3")]
        [InlineData("800", "100", 3, "2")]
        [InlineData("800", "100", 1, "2")]
        public void TrocaParaLinear_BateComOCalculoPeriodoAPeriodoEDepreciaAteOResidual(string custo, string residual, int vida, string fator)
        {
            var c = decimal.Parse(custo, System.Globalization.CultureInfo.InvariantCulture);
            var s = decimal.Parse(residual, System.Globalization.CultureInfo.InvariantCulture);
            var f = decimal.Parse(fator, System.Globalization.CultureInfo.InvariantCulture);
            var referencia = BdvPeriodoAPeriodo(c, s, vida, f);
            for (var periodo = 1; periodo <= vida; periodo++)
                Assert.Equal(referencia[periodo - 1], Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(c, s, vida, periodo, f), 12);
            Assert.Equal(c - s, SomaBdv(c, s, vida, 1, vida, f), 12);
        }

        [Fact]
        public void TrocaParaLinear_VidaUtilEnorme_NaoPercorreOsPeriodos()
        {
            var cota = Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(1000000m, 0m, 2_000_000_000, 2_000_000_000);
            // Com vida útil N = 2 × 10^9: o saldo cai a 2/N por período até a metade do prazo (fica em c·e^−1)
            // e daí segue linear, com (c·e^−1) / (N/2) por período. A tolerância cobre o erro de 1/N da
            // aproximação (1 − 2/N)^(N/2) ≈ e^−1.
            var esperado = 2.0 * 1_000_000.0 * Math.Exp(-1) / 2_000_000_000;
            Assert.InRange((double)cota, esperado * (1 - 1e-6), esperado * (1 + 1e-6));
        }

        [Fact]
        public void TrocaParaLinear_ArgumentosInvalidos()
        {
            Assert.Equal("valorResidual", Assert.Throws<ArgumentException>(() => Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(100m, 300m, 10, 1)).ParamName);
            Assert.Equal("periodo", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 300m, 10, 11)).ParamName);
            Assert.Equal("vidaUtil", Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 300m, 0, 1)).ParamName);
        }

        private static decimal SomaBdv(decimal custo, decimal residual, int vida, int de, int ate, decimal fator) =>
            Enumerable.Range(de, ate - de + 1).Sum(p => Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(custo, residual, vida, p, fator));

        // O algoritmo do BDV período a período (o mesmo laço do LibreOffice Calc, ScInterVDB): compara a
        // cota do BDD com a linear sobre o que falta e, quando a linear é maior, fica com ela até o fim.
        // A cota do BDD sai da definição do Excel (DDB), sem chamar a biblioteca: o menor entre
        // (custo − depreciado) × fator / vida e o que falta para chegar ao residual.
        private static decimal[] BdvPeriodoAPeriodo(decimal custo, decimal residual, int vida, decimal fator)
        {
            var cotas = new decimal[vida];
            var falta = custo - residual;
            var linear = false;
            decimal cotaLinear = 0;
            for (var i = 1; i <= vida; i++)
            {
                if (!linear)
                {
                    var depreciado = custo - residual - falta;
                    var bdd = Math.Min((custo - depreciado) * fator / vida, falta);
                    cotaLinear = falta / (vida - i + 1);
                    if (cotaLinear > bdd)
                        linear = true;
                    else
                    {
                        cotas[i - 1] = bdd;
                        falta -= bdd;
                        continue;
                    }
                }
                cotas[i - 1] = cotaLinear;
            }
            return cotas;
        }

        // ---- Covariância e correlação (COVARIAÇÃO.A e CORREL) -----------------------------

        [Fact]
        public void Covariancia_ExemploDoCOVARIACAOA()
        {
            Assert.Equal(9.666666667m, Math.Round(MercadoFinanceiro.Covariancia(new[] { 2m, 4m, 8m }, new[] { 5m, 11m, 12m }), 9));
        }

        [Fact]
        public void Correlacao_ExemploDoCORREL()
        {
            Assert.Equal(0.997054486m, Math.Round(MercadoFinanceiro.Correlacao(new[] { 3m, 2m, 4m, 5m, 6m }, new[] { 9m, 7m, 12m, 15m, 17m }), 9));
        }

        [Fact]
        public void Correlacao_RetaPerfeita_DaUmOuMenosUm()
        {
            Assert.Equal(1m, Math.Round(MercadoFinanceiro.Correlacao(new[] { 0.01m, 0.02m, 0.03m }, new[] { 0.02m, 0.04m, 0.06m }), 20));
            Assert.Equal(-1m, Math.Round(MercadoFinanceiro.Correlacao(new[] { 0.01m, 0.02m, 0.03m }, new[] { 0.03m, 0.02m, 0.01m }), 20));
        }

        [Fact]
        public void Covariancia_DividaPelaVariancia_EOBeta()
        {
            decimal[] ativo = { 0.012m, -0.03m, 0.025m, 0.004m, -0.011m };
            decimal[] mercado = { 0.01m, -0.02m, 0.015m, 0.002m, -0.006m };
            var varianciaMercado = MercadoFinanceiro.Covariancia(mercado, mercado);
            Assert.Equal(Acoes.Beta(ativo, mercado), MercadoFinanceiro.Covariancia(ativo, mercado) / varianciaMercado, 20);
        }

        [Fact]
        public void CovarianciaECorrelacao_ArgumentosInvalidos()
        {
            Assert.Equal("serieX", Assert.Throws<ArgumentException>(() => MercadoFinanceiro.Covariancia(new[] { 1m }, new[] { 1m })).ParamName);
            Assert.Equal("serieY", Assert.Throws<ArgumentException>(() => MercadoFinanceiro.Covariancia(new[] { 1m, 2m }, new[] { 1m })).ParamName);
            Assert.Equal("serieX", Assert.Throws<ArgumentException>(() => MercadoFinanceiro.Correlacao(new[] { 1m, 1m }, new[] { 1m, 2m })).ParamName);
            Assert.Equal("serieY", Assert.Throws<ArgumentException>(() => MercadoFinanceiro.Correlacao(new[] { 1m, 2m }, new[] { 3m, 3m })).ParamName);
        }
    }
}
