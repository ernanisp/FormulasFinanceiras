using System;
using System.Linq;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Tabelas Price e SAC: funções novas da Fase 4. O arredondamento é convenção, sem norma geral.
    public class TabelasAmortizacaoTests
    {
        private static readonly PoliticaArredondamento Centavos = PoliticaArredondamento.Arredondar(2, MidpointRounding.AwayFromZero);

        [Fact]
        public void Price_SemArredondamento_ParcelaIgualAPMTEQuitaOSaldo()
        {
            var tabela = Bancario.TabelaPrice(10000m, 0.01m, 12);
            Assert.Equal(12, tabela.Count);
            Assert.InRange(tabela[0].Parcela, 888.4878m, 888.4880m);
            Assert.InRange(tabela[0].Juros, 100m, 100m);
            Assert.Equal(0m, tabela[^1].SaldoDevedor);
            // Sem arredondamento sobra só o resíduo de 28 dígitos do decimal.
            Assert.InRange(tabela.Sum(l => l.Amortizacao), 10000m - 1e-20m, 10000m + 1e-20m);
        }

        [Fact]
        public void Price_ComCentavos_TudoEmDuasCasasESaldoFinalZero()
        {
            var tabela = Bancario.TabelaPrice(10000m, 0.01m, 12, Centavos);
            Assert.All(tabela, l =>
            {
                Assert.Equal(Math.Round(l.Parcela, 2), l.Parcela);
                Assert.Equal(Math.Round(l.Juros, 2), l.Juros);
                Assert.Equal(Math.Round(l.Amortizacao, 2), l.Amortizacao);
            });
            Assert.Equal(888.49m, tabela[0].Parcela);
            Assert.Equal(100.00m, tabela[0].Juros);
            Assert.Equal(788.49m, tabela[0].Amortizacao);
            Assert.Equal(0m, tabela[^1].SaldoDevedor);
            Assert.Equal(10000m, tabela.Sum(l => l.Amortizacao));
            // A última parcela absorve os centavos. Valores de uma simulação independente (Python, Decimal,
            // meio para cima): 12ª linha com juros 8,80, amortização 879,67 e parcela 888,47.
            Assert.Equal(8.80m, tabela[^1].Juros);
            Assert.Equal(879.67m, tabela[^1].Amortizacao);
            Assert.Equal(888.47m, tabela[^1].Parcela);
        }

        // C-12 da auditoria: PV/n arredondado para cima somado n−1 vezes passava do principal.
        [Theory]
        [InlineData("100", "0.01", 40, 0)]
        [InlineData("1", "0.01", 200, 2)]
        [InlineData("10", "0.02", 7, 0)]
        public void SAC_ComArredondamentoGrosseiro_NaoDeixaSaldoNegativo(string principal, string taxa, int parcelas, int casas)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var valor = decimal.Parse(principal, inv);
            var tabela = Bancario.TabelaSAC(valor, decimal.Parse(taxa, inv), parcelas,
                PoliticaArredondamento.Arredondar(casas, MidpointRounding.AwayFromZero));
            Assert.Equal(parcelas, tabela.Count);
            Assert.All(tabela, l => Assert.True(l.SaldoDevedor >= 0m, $"saldo negativo na parcela {l.Numero}: {l.SaldoDevedor}"));
            Assert.All(tabela, l => Assert.True(l.Amortizacao >= 0m, $"amortização negativa na parcela {l.Numero}"));
            Assert.Equal(valor, tabela.Sum(l => l.Amortizacao));
            Assert.Equal(0m, tabela[^1].SaldoDevedor);
        }

        [Theory]
        [InlineData("100", "0.01", 40, 0)]
        [InlineData("1", "0.01", 200, 2)]
        [InlineData("10", "0.02", 7, 0)]
        [InlineData("1", "0.5", 12, 0)]
        [InlineData("5", "0.001", 360, 2)]
        public void Price_ComArredondamentoGrosseiro_NaoDeixaSaldoNegativo(string principal, string taxa, int parcelas, int casas)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var valor = decimal.Parse(principal, inv);
            var tabela = Bancario.TabelaPrice(valor, decimal.Parse(taxa, inv), parcelas,
                PoliticaArredondamento.Arredondar(casas, MidpointRounding.AwayFromZero));
            Assert.All(tabela, l => Assert.True(l.SaldoDevedor >= 0m, $"saldo negativo na parcela {l.Numero}: {l.SaldoDevedor}"));
            Assert.Equal(valor, tabela.Sum(l => l.Amortizacao));
            Assert.Equal(0m, tabela[^1].SaldoDevedor);
        }

        // A-02 da etapa 2: sem limite, 2 bilhões de parcelas pré-alocavam a lista e lançavam OutOfMemoryException.
        [Theory]
        [InlineData(1_500_000_001)]
        [InlineData(int.MaxValue)]
        public void Tabelas_AcimaDoLimiteDeParcelas_LancamArgumentOutOfRange(int parcelas)
        {
            var price = Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaPrice(1000m, 0.01m, parcelas));
            var sac = Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaSAC(1000m, 0.01m, parcelas));
            Assert.Equal("numeroParcelas", price.ParamName);
            Assert.Equal("numeroParcelas", sac.ParamName);
            Assert.Contains("1.500.000.000", price.Message);
        }

        // C-16 (grupo F): a parcela é a fórmula do PGTO e aceita qualquer sinal; a tabela exige principal positivo.
        [Fact]
        public void ParcelaPrice_AceitaPrincipalNegativo_MasATabelaRejeita()
        {
            Assert.Equal(-300m, Bancario.ParcelaPrice(-1200m, 0m, 4m));
            Assert.Equal(0m, Bancario.ParcelaPrice(0m, 0.01m, 4m));
            Assert.Equal("valorFinanciado", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaPrice(-1200m, 0.01m, 4)).ParamName);
            Assert.Equal("valorFinanciado", Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaSAC(0m, 0.01m, 4)).ParamName);
        }

        [Fact]
        public void Price_TaxaZero_ParcelasIguaisAoValorDivididoPorN()
        {
            var tabela = Bancario.TabelaPrice(1200m, 0m, 4);
            Assert.All(tabela, l => Assert.Equal(300m, l.Parcela));
            Assert.All(tabela, l => Assert.Equal(0m, l.Juros));
        }

        [Fact]
        public void Price_UmaParcela_PagaValorMaisJuros()
        {
            var tabela = Bancario.TabelaPrice(1000m, 0.05m, 1);
            Assert.Single(tabela);
            Assert.Equal(1050m, tabela[0].Parcela);
            Assert.Equal(0m, tabela[0].SaldoDevedor);
        }

        [Fact]
        public void SAC_AmortizacaoConstanteEParcelasDecrescentes()
        {
            var tabela = Bancario.TabelaSAC(1200m, 0.01m, 4);
            Assert.Equal(new[] { 312m, 309m, 306m, 303m }, tabela.Select(l => l.Parcela).ToArray());
            Assert.Equal(new[] { 12m, 9m, 6m, 3m }, tabela.Select(l => l.Juros).ToArray());
            Assert.All(tabela, l => Assert.Equal(300m, l.Amortizacao));
            Assert.Equal(0m, tabela[^1].SaldoDevedor);
        }

        [Fact]
        public void SAC_ComCentavos_UltimaParcelaAbsorveOResto()
        {
            var tabela = Bancario.TabelaSAC(1000m, 0.01m, 3, Centavos);
            Assert.Equal(new[] { 333.33m, 333.33m, 333.34m }, tabela.Select(l => l.Amortizacao).ToArray());
            Assert.Equal(new[] { 10.00m, 6.67m, 3.33m }, tabela.Select(l => l.Juros).ToArray());
            Assert.Equal(0m, tabela[^1].SaldoDevedor);
            Assert.Equal(1000m, tabela.Sum(l => l.Amortizacao));
        }

        [Fact]
        public void Politica_ModoDeArredondamentoFazDiferenca()
        {
            var paraCima = PoliticaArredondamento.Arredondar(0, MidpointRounding.AwayFromZero);
            var paraPar = PoliticaArredondamento.Arredondar(0, MidpointRounding.ToEven);
            Assert.Equal(3m, paraCima.Aplicar(2.5m));
            Assert.Equal(2m, paraPar.Aplicar(2.5m));
            Assert.Equal(2.5m, PoliticaArredondamento.Nenhuma.Aplicar(2.5m));
        }

        [Fact]
        public void Politica_ValidaCasas()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => PoliticaArredondamento.Arredondar(-1, MidpointRounding.ToEven));
            Assert.Throws<ArgumentOutOfRangeException>(() => PoliticaArredondamento.Arredondar(29, MidpointRounding.ToEven));
        }

        [Fact]
        public void Tabelas_ValidamEntradas()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaPrice(0m, 0.01m, 12));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaPrice(1000m, -1m, 12));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaPrice(1000m, 0.01m, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaSAC(-5m, 0.01m, 12));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaSAC(1000m, -1m, 12));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TabelaSAC(1000m, 0.01m, 0));
        }
    }
}
