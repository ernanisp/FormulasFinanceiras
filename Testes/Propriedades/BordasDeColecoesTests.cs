#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Propriedades
{
    // Bordas das funções que recebem coleções (ReadOnlySpan), que o teste por reflexão não alcança:
    // coleção vazia, um elemento, valores extremos, fluxos longos e taxas perto de −100% e muito altas.
    // Chamadas diretas, sem reflexão. Regra: devolve um número, ou lança ArgumentException (e derivadas),
    // ou OverflowException com a mensagem em português da biblioteca (estouro do decimal com valores
    // extremos; achado A-01). Qualquer outra exceção é defeito
    // (foi assim que C-03 e C-11 passaram despercebidos).
    public class BordasDeColecoesTests
    {
        private static readonly decimal[][] Colecoes =
        {
            [],
            [1m],
            [-1m],
            [0m, 0m],
            [-1000m, 1100m],
            [1e20m, -1e20m],
            [-1e20m, 1e20m, 1e20m],
            [decimal.MaxValue, decimal.MaxValue],
            [-1000m, ..Enumerable.Repeat(10m, 70), -5m],
            [-100m, ..Enumerable.Repeat(3m, 78), -50m],
            [-1000m, ..Enumerable.Repeat(12m, 359)],
            [..Enumerable.Repeat(0.01m, 360)],
        };

        private static readonly decimal[] Taxas = { -0.999m, -0.5m, 0m, 0.1m, 1e3m };

        private static DateOnly[] Datas(int n) =>
            Enumerable.Range(0, n).Select(k => new DateOnly(2025, 1, 1).AddDays(30 * k)).ToArray();

        private static int[] Dias(int n) => Enumerable.Range(0, n).Select(k => 21 * k + 1).ToArray();

        private static readonly Dictionary<string, Func<decimal[], decimal, object?>> Funcoes = new()
        {
            ["VPL"] = (c, t) => AnaliseInvestimentos.VPL(1000m, c, t),
            ["VPL(investimento extremo)"] = (c, t) => AnaliseInvestimentos.VPL(1e20m, c, t),
            ["TIR"] = (c, t) => AnaliseInvestimentos.TIR(c, t),
            ["TIRM(financiamento)"] = (c, t) => AnaliseInvestimentos.TIRM(c, t, 0.1m),
            ["TIRM(reinvestimento)"] = (c, t) => AnaliseInvestimentos.TIRM(c, 0.1m, t),
            ["XVPL"] = (c, t) => AnaliseInvestimentos.XVPL(t, c, Datas(c.Length)),
            ["XTIR"] = (c, t) => AnaliseInvestimentos.XTIR(c, Datas(c.Length), t),
            ["Payback"] = (c, _) => AnaliseInvestimentos.Payback(c),
            ["PaybackDescontado"] = (c, t) => AnaliseInvestimentos.PaybackDescontado(c, t),
            ["CET"] = (c, _) => Bancario.CET(c, Datas(c.Length), MidpointRounding.AwayFromZero),
            ["IOFCreditoParcelado"] = (c, _) => Bancario.IOFCreditoParcelado(c, Dias(c.Length), 0.000082m, 0.0038m),
            ["AntecipacaoDeRecebiveis"] = (c, t) => Bancario.AntecipacaoDeRecebiveis(c, Dias(c.Length), t),
            ["RetornoAcumulado"] = (c, _) => MatematicaFinanceira.RetornoAcumulado(c),
            ["MediaGeometricaRetornos"] = (c, _) => MatematicaFinanceira.MediaGeometricaRetornos(c),
            ["MediaPonderada"] = (c, _) => MatematicaFinanceira.MediaPonderada(c, c),
            ["CorrigirPorVariacoes"] = (c, _) => MercadoFinanceiro.CorrigirPorVariacoes(100m, c),
            ["Volatilidade"] = (c, _) => MercadoFinanceiro.Volatilidade(c),
            ["Covariancia"] = (c, _) => MercadoFinanceiro.Covariancia(c, c.Reverse().ToArray()),
            ["Correlacao"] = (c, _) => MercadoFinanceiro.Correlacao(c, c.Reverse().ToArray()),
            ["Beta"] = (c, _) => Acoes.Beta(c, c.Reverse().ToArray()),
            ["FatorAcumuladoCDI"] = (c, t) => RendaFixa.FatorAcumuladoCDI(c, t),
            ["PrecoTituloComCupons"] = (c, t) => RendaFixa.PrecoTituloComCupons(1000m, 0.1m, t, Dias(c.Length)),
            ["PrecoNTNF"] = (c, t) => RendaFixa.PrecoNTNF(1000m, t, Dias(c.Length)),
            ["CotacaoNTNB"] = (c, t) => RendaFixa.CotacaoNTNB(t, Dias(c.Length)),
            ["PrecoNTNB"] = (c, t) => RendaFixa.PrecoNTNB(3000m, t, Dias(c.Length)),
            ["DurationMacaulay"] = (c, t) => RendaFixa.DurationMacaulay(c, t),
            ["Convexidade"] = (c, t) => RendaFixa.Convexidade(c, t),
            ["TabelaPrice"] = (c, t) => Bancario.TabelaPrice(c.Length == 0 ? 1m : Math.Min(Math.Abs(c[0]), 1e20m) + 1m, t, c.Length),
            ["TabelaSAC"] = (c, t) => Bancario.TabelaSAC(c.Length == 0 ? 1m : Math.Min(Math.Abs(c[0]), 1e20m) + 1m, t, c.Length),
        };

        public static TheoryData<string> Nomes()
        {
            var dados = new TheoryData<string>();
            foreach (var nome in Funcoes.Keys)
                dados.Add(nome);
            return dados;
        }

        [Theory]
        [MemberData(nameof(Nomes))]
        public void NaoVazaExcecaoDeImplementacao(string nome)
        {
            var proibidas = new List<string>();
            foreach (var colecao in Colecoes)
                foreach (var taxa in Taxas)
                {
                    try
                    {
                        Funcoes[nome](colecao, taxa);
                    }
                    catch (ArgumentException)
                    {
                    }
                    catch (OverflowException e) when (e.Message.StartsWith("O ", StringComparison.Ordinal))
                    {
                    }
                    catch (Exception e)
                    {
                        proibidas.Add($"{e.GetType().Name}: {e.Message} [{colecao.Length} valores, taxa {taxa}]");
                    }
                }
            Assert.True(proibidas.Count == 0, $"{nome}: {string.Join(" | ", proibidas.Distinct().Take(3))}");
        }

        [Fact]
        public void CobreOsMetodosComColecaoDoAchadoC04()
        {
            var esperados = new[]
            {
                "VPL", "TIR", "TIRM(financiamento)", "XVPL", "XTIR", "CET", "Payback", "PaybackDescontado",
                "FatorAcumuladoCDI", "IOFCreditoParcelado", "AntecipacaoDeRecebiveis", "DurationMacaulay", "Convexidade",
                "Volatilidade", "Beta", "Covariancia", "Correlacao", "TabelaPrice", "TabelaSAC",
            };
            Assert.All(esperados, nome => Assert.True(Funcoes.ContainsKey(nome), nome));
        }
    }
}
