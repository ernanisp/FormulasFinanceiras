using System;
using System.Linq;
using CsCheck;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Propriedades
{
    // Propriedades que valem para qualquer entrada válida. Sem valor esperado de fonte externa: cada
    // uma compara a biblioteca com ela mesma (ida e volta, identidades, monotonicidade).
    // Determinístico: o CsCheck só fixa a semente da primeira iteração (as demais são sorteadas a cada
    // execução), então as entradas vêm de um PCG com semente fixa, e a falha se reproduz igual no CI.
    public class PropriedadesTests
    {
        private const ulong Semente = 0x5EED_F1A4;
        private const int Iteracoes = 300;

        private static Gen<decimal> Valor => Gen.Int[1, 10_000_000].Select(i => i / 100m);          // 0,01 a 100.000,00
        private static Gen<decimal> TaxaPositiva => Gen.Int[1, 3000].Select(i => i / 10000m);        // 0,01% a 30%
        private static Gen<decimal> TaxaQualquer => Gen.Int[-500, 3000].Select(i => i / 10000m);     // −5% a 30%
        private static Gen<int> Periodos => Gen.Int[1, 60];

        private static void Perto(decimal esperado, decimal obtido, decimal toleranciaRelativa = 1e-9m)
        {
            var limite = Math.Max(Math.Abs(esperado), 1m) * toleranciaRelativa;
            Assert.InRange(obtido, esperado - limite, esperado + limite);
        }

        private static void Verificar<T>(Gen<T> gen, Action<T> propriedade)
        {
            var pcg = new PCG(1, Semente);
            for (var i = 0; i < Iteracoes; i++)
            {
                var entrada = gen.Generate(pcg, null, out _);
                try
                {
                    propriedade(entrada);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Propriedade falhou na iteração {i} com a entrada {Check.Print(entrada)}.", ex);
                }
            }
        }

        #region Matemática financeira

        [Fact]
        public void ValorPresente_DoValorFuturo_VoltaAoInicial() =>
            Verificar(Gen.Select(Valor, TaxaQualquer, Periodos), t =>
            {
                var (vp, i, n) = t;
                Perto(vp, MatematicaFinanceira.ValorPresente(MatematicaFinanceira.ValorFuturo(vp, i, n), i, n));
            });

        [Fact]
        public void TaxaEquivalente_IdaEVolta() =>
            // A razão destino/origem fica em até 100: com taxa de 30%, 1,3^390 passa de 7,9 × 10^28 e a
            // função lança OverflowException (comportamento documentado, não falha da propriedade).
            Verificar(Gen.Select(TaxaQualquer, Gen.Int[1, 400], Gen.Int[1, 400]).Where(t => t.Item3 <= 100 * t.Item2), t =>
            {
                var (taxa, origem, destino) = t;
                var ida = MatematicaFinanceira.TaxaEquivalente(taxa, origem, destino);
                Perto(taxa, MatematicaFinanceira.TaxaEquivalente(ida, destino, origem), 1e-8m);
            });

        [Fact]
        public void TaxaSerie_DaParcela_VoltaATaxa() =>
            Verificar(Gen.Select(Valor, TaxaQualquer, Periodos), t =>
            {
                var (vp, i, n) = t;
                var parcela = MatematicaFinanceira.PagamentoPorValorPresente(vp, i, n);
                Perto(i, MatematicaFinanceira.TaxaSeriePorValorPresente(vp, parcela, n));
            });

        [Fact]
        public void TaxaSerie_DaParcela_VoltaATaxaComPeriodoFracionario() =>
            Verificar(Gen.Select(Valor, TaxaQualquer, Gen.Int[1, 120].Select(k => k / 10m)), t =>
            {
                var (vp, i, n) = t;
                var parcela = MatematicaFinanceira.PagamentoPorValorPresente(vp, i, n);
                Perto(i, MatematicaFinanceira.TaxaSeriePorValorPresente(vp, parcela, n));
            });

        [Fact]
        public void ValorFuturo_CresceComATaxaPositiva() =>
            Verificar(Gen.Select(Valor, TaxaPositiva, Periodos), t =>
            {
                var (vp, i, n) = t;
                Assert.True(MatematicaFinanceira.ValorFuturo(vp, i, n) > vp);
            });

        #endregion

        #region Amortização

        [Fact]
        public void TabelaPrice_AmortizaTodoOPrincipalEZeraOSaldo() =>
            Verificar(Gen.Select(Valor, TaxaPositiva, Periodos), t =>
            {
                var (principal, i, n) = t;
                var tabela = Bancario.TabelaPrice(principal, i, n);
                Assert.Equal(n, tabela.Count);
                Perto(principal, tabela.Sum(l => l.Amortizacao));
                Assert.InRange(tabela[^1].SaldoDevedor, -1e-6m, 1e-6m);
                Assert.All(tabela, l => Perto(tabela[0].Parcela, l.Parcela));
            });

        [Fact]
        public void TabelaSAC_TemAmortizacaoConstanteEParcelasDecrescentes() =>
            Verificar(Gen.Select(Valor, TaxaPositiva, Periodos), t =>
            {
                var (principal, i, n) = t;
                var tabela = Bancario.TabelaSAC(principal, i, n);
                Assert.All(tabela, l => Perto(principal / n, l.Amortizacao));
                for (var k = 1; k < tabela.Count; k++)
                    Assert.True(tabela[k].Parcela <= tabela[k - 1].Parcela);
                Assert.InRange(tabela[^1].SaldoDevedor, -1e-6m, 1e-6m);
            });

        [Fact]
        public void TabelaPrice_CobraJurosSobreOSaldoAnterior() =>
            Verificar(Gen.Select(Valor, TaxaPositiva, Gen.Int[2, 60]), t =>
            {
                var (principal, i, n) = t;
                var tabela = Bancario.TabelaPrice(principal, i, n);
                Perto(principal * i, tabela[0].Juros);
                for (var k = 1; k < n; k++)
                    Perto(tabela[k - 1].SaldoDevedor * i, tabela[k].Juros, 1e-8m);
            });

        #endregion

        #region TIR e XTIR

        // Investimento seguido de n parcelas iguais que devolvem de 110% a 300% do valor investido.
        private static Gen<decimal[]> FluxoConvencional =>
            Gen.Select(Valor, Gen.Int[2, 12], Gen.Int[10, 200]).Select(t =>
            {
                var (investimento, n, percentual) = t;
                var parcela = investimento * (1 + (percentual / 100m)) / n;
                return new[] { -investimento }.Concat(Enumerable.Repeat(parcela, n)).ToArray();
            });

        [Fact]
        public void VPL_NaTIR_EhZero() =>
            Verificar(FluxoConvencional, fluxo =>
            {
                var tir = AnaliseInvestimentos.TIR(fluxo);
                var vpl = AnaliseInvestimentos.VPL(-fluxo[0], fluxo.AsSpan(1), tir);
                Assert.InRange(vpl, -1e-6m * Math.Abs(fluxo[0]), 1e-6m * Math.Abs(fluxo[0]));
            });

        [Fact]
        public void XVPL_NaXTIR_EhZero() =>
            Verificar(Gen.Select(FluxoConvencional, Gen.Int[30, 400]), t =>
            {
                var (fluxo, passo) = t;
                var inicio = new DateOnly(2025, 1, 2);
                var datas = fluxo.Select((_, k) => inicio.AddDays(k * passo)).ToArray();
                var xtir = AnaliseInvestimentos.XTIR(fluxo, datas);
                Assert.InRange(AnaliseInvestimentos.XVPL(xtir, fluxo, datas), -1e-4m * Math.Abs(fluxo[0]), 1e-4m * Math.Abs(fluxo[0]));
            });

        #endregion

        #region Renda fixa e tributação

        [Fact]
        public void AliquotaIRRegressivo_NuncaCresceComOPrazo() =>
            Verificar(Gen.Int[0, 3000], dias =>
                Assert.True(RendaFixa.AliquotaIRRegressivo(dias + 1) <= RendaFixa.AliquotaIRRegressivo(dias)));

        [Fact]
        public void PrecoLTN_ETaxaLTN_SaoInversas() =>
            Verificar(Gen.Select(Gen.Int[100, 2500].Select(i => i / 10000m), Gen.Int[1, 2520]), t =>
            {
                var (taxa, du) = t;
                var preco = RendaFixa.PrecoLTN(1000m, taxa, du);
                Assert.True(preco <= 1000m);
                // O PU sai truncado em 6 casas e a taxa em 8 (STN): a volta erra no máximo o efeito
                // de 0,000001 no PU, ampliado por 252/du, mais 1e-8 do truncamento da taxa.
                var tolerancia = ((1 + taxa) * (252m / du) * (0.000001m / preco) * 1.1m) + 1e-8m;
                Assert.InRange(RendaFixa.TaxaLTN(1000m, preco, du), taxa - tolerancia, taxa + tolerancia);
            });

        [Fact]
        public void CdbNaTaxaEquivalente_EmpataComALci() =>
            Verificar(Gen.Select(Gen.Int[100, 2000].Select(i => i / 10000m), Gen.Int[1, 2000]), t =>
            {
                var (taxaLci, dias) = t;
                var r = RendaFixa.CompararCdbELci(taxaLci, taxaLci, dias);
                var empate = RendaFixa.CompararCdbELci(r.TaxaAnualCdbEquivalente, taxaLci, dias);
                Assert.InRange(empate.RendimentoLiquidoCdb - empate.RendimentoLiquidoLci, -1e-9m, 1e-9m);
                Assert.True(r.TaxaAnualCdbEquivalente > taxaLci);
            });

        [Fact]
        public void ImpostoDeRenda_NuncaNegativoENuncaPassaDoRendimento() =>
            Verificar(Gen.Select(Gen.Int[-100000, 100000].Select(i => i / 100m), Gen.Int[0, 3000]), t =>
            {
                var (bruto, dias) = t;
                var imposto = RendaFixa.ImpostoDeRendaRegressivo(bruto, dias);
                Assert.True(imposto >= 0);
                Assert.True(imposto <= Math.Max(bruto, 0));
                Assert.True(RendaFixa.RendimentoLiquidoRegressivo(bruto, dias) <= bruto || bruto <= 0);
            });

        [Fact]
        public void TributarResgate_ImpostosNuncaPassamDoRendimento() =>
            Verificar(Gen.Select(Valor, Gen.Int[-100000, 100000].Select(i => i / 100m), Gen.Int[1, 800]), t =>
            {
                var (aplicado, ganho, dias) = t;
                var resgate = Math.Max(aplicado + ganho, 0);
                var r = RendaFixa.TributarResgate(aplicado, resgate, dias);
                Assert.True(r.IOF >= 0 && r.IR >= 0);
                Assert.True(r.IOF + r.IR <= Math.Max(r.RendimentoBruto, 0));
                Assert.Equal(r.RendimentoBruto - r.IOF - r.IR, r.RendimentoLiquido);
                Assert.True(RendaFixa.AliquotaIOFRegressivo(dias + 1) <= RendaFixa.AliquotaIOFRegressivo(dias));
            });

        #endregion

        #region Crédito

        [Fact]
        public void IOFCredito_NaoDecrescComOPrazoELimitaEm365Dias() =>
            Verificar(Gen.Select(Valor, Gen.Int[0, 2000]), t =>
            {
                var (principal, dias) = t;
                var iof = Bancario.IOFCredito(principal, dias, 0.000082m, 0.0038m);
                Assert.True(Bancario.IOFCredito(principal, dias + 1, 0.000082m, 0.0038m) >= iof);
                Assert.Equal(Bancario.IOFCredito(principal, 365, 0.000082m, 0.0038m),
                    Bancario.IOFCredito(principal, 365 + dias, 0.000082m, 0.0038m));
            });

        [Fact]
        public void BoletoEmAtraso_CresceComOsDiasEFicaNoMinimoNoNominal() =>
            Verificar(Gen.Select(Valor, Gen.Int[0, 365]), t =>
            {
                var (nominal, dias) = t;
                var valor = Bancario.ValorBoletoEmAtraso(nominal, dias, 0.02m, 0.01m);
                Assert.True(valor >= nominal);
                Assert.True(Bancario.ValorBoletoEmAtraso(nominal, dias + 1, 0.02m, 0.01m) >= valor);
            });

        [Fact]
        public void Antecipacao_ComTaxaPositivaPagaMenosQueAFace() =>
            Verificar(Gen.Select(Valor, TaxaPositiva, Gen.Int[1, 720]), t =>
            {
                var (face, taxaMensal, dias) = t;
                var liquido = Bancario.AntecipacaoDeRecebiveis(new[] { face }, new[] { dias }, taxaMensal);
                Assert.True(liquido < face);
                Perto(taxaMensal, Bancario.TaxaEfetivaDeAntecipacao(face, liquido, dias), 1e-8m);
            });

        #endregion

        #region Calendário

        [Fact]
        public void DiasUteis_ContaOQueAdicionarDiasUteisAndou() =>
            Verificar(Gen.Select(Gen.Int[0, 1400], Gen.Int[0, 120]), t =>
            {
                var (deslocamento, n) = t;
                var partida = CalendarioAnbima.ProximoDiaUtil(new DateOnly(2025, 1, 2).AddDays(deslocamento));
                var chegada = CalendarioAnbima.AdicionarDiasUteis(partida, n);
                Assert.Equal(n, CalendarioAnbima.DiasUteis(partida, chegada));
                if (n > 0)
                    Assert.True(CalendarioAnbima.EhDiaUtil(chegada));
            });

        [Fact]
        public void DiasUteis_SomaPorPartes() =>
            Verificar(Gen.Select(Gen.Int[0, 600], Gen.Int[0, 300], Gen.Int[0, 300]), t =>
            {
                var (a, b, c) = t;
                var d0 = new DateOnly(2025, 1, 1).AddDays(a);
                var d1 = d0.AddDays(b);
                var d2 = d1.AddDays(c);
                Assert.Equal(CalendarioAnbima.DiasUteis(d0, d2),
                    CalendarioAnbima.DiasUteis(d0, d1) + CalendarioAnbima.DiasUteis(d1, d2));
            });

        #endregion

        #region Ampliação da auditoria (C-19)

        private static Gen<int> PeriodosLongos => Gen.Int[1, 360];
        private static Gen<decimal> TaxaMensalRealista => Gen.Int[1, 500].Select(i => i / 10000m);   // 0,01% a 5%
        private static readonly PoliticaArredondamento Centavos = PoliticaArredondamento.Arredondar(2, MidpointRounding.AwayFromZero);

        [Fact]
        public void Tabelas_AteTrezentosESessentaParcelas_AmortizamTudoESaldoNaoCresce() =>
            Verificar(Gen.Select(Valor, TaxaMensalRealista, PeriodosLongos), t =>
            {
                var (principal, i, n) = t;
                foreach (var tabela in new[] { Bancario.TabelaPrice(principal, i, n), Bancario.TabelaSAC(principal, i, n) })
                {
                    Assert.Equal(n, tabela.Count);
                    Perto(principal, tabela.Sum(l => l.Amortizacao));
                    Assert.InRange(tabela[^1].SaldoDevedor, -1e-6m, 1e-6m);
                    for (var k = 1; k < n; k++)
                        Assert.True(tabela[k].SaldoDevedor <= tabela[k - 1].SaldoDevedor + 1e-9m);
                }
            });

        [Fact]
        public void Tabelas_ComCentavos_NuncaDeixamSaldoNegativoEFecham() =>
            Verificar(Gen.Select(Valor, TaxaMensalRealista, PeriodosLongos), t =>
            {
                var (principal, i, n) = t;
                foreach (var tabela in new[] { Bancario.TabelaPrice(principal, i, n, Centavos), Bancario.TabelaSAC(principal, i, n, Centavos) })
                {
                    Assert.Equal(principal, tabela.Sum(l => l.Amortizacao));
                    Assert.Equal(0m, tabela[^1].SaldoDevedor);
                    Assert.All(tabela, l => Assert.True(l.SaldoDevedor >= 0m && l.Amortizacao >= 0m && l.Juros >= 0m));
                    Assert.All(tabela, l => Assert.Equal(Math.Round(l.Parcela, 2), l.Parcela));
                }
            });

        [Fact]
        public void TabelaPrice_ComCentavos_ParcelaIgualAParcelaPriceArredondada() =>
            Verificar(Gen.Select(Valor, TaxaMensalRealista, PeriodosLongos), t =>
            {
                var (principal, i, n) = t;
                var tabela = Bancario.TabelaPrice(principal, i, n, Centavos);
                var fixa = Math.Round(Bancario.ParcelaPrice(principal, i, n), 2, MidpointRounding.AwayFromZero);
                // Todas as parcelas, menos a última (que absorve o resíduo), são a parcela fixa arredondada;
                // a exceção é a que zera o saldo antes, com a amortização limitada ao que resta (C-12).
                var zerou = tabela.ToList().FindIndex(l => l.SaldoDevedor == 0m);
                var ate = zerou < 0 ? n - 1 : Math.Min(zerou, n - 1);
                for (var k = 0; k < ate; k++)
                    Assert.Equal(fixa, tabela[k].Parcela);
            });

        [Fact]
        public void TIRM_NaPropriaTIR_DevolveATIR() =>
            Verificar(FluxoConvencional, fluxo =>
            {
                var tir = AnaliseInvestimentos.TIR(fluxo);
                Perto(tir, AnaliseInvestimentos.TIRM(fluxo, tir, tir), 1e-6m);
            });

        [Fact]
        public void VPL_DecrescePelaTaxaNoFluxoConvencional() =>
            Verificar(Gen.Select(FluxoConvencional, Gen.Int[0, 3000], Gen.Int[1, 3000]), t =>
            {
                var (fluxo, baixa, aumento) = t;
                var menor = baixa / 10000m;
                var maior = (baixa + aumento) / 10000m;
                Assert.True(AnaliseInvestimentos.VPL(-fluxo[0], fluxo.AsSpan(1), menor)
                            > AnaliseInvestimentos.VPL(-fluxo[0], fluxo.AsSpan(1), maior));
            });

        [Fact]
        public void TaxaEfetiva_ENominal_SaoInversas() =>
            Verificar(Gen.Select(Gen.Int[1, 3000].Select(i => i / 10000m), Gen.Int[1, 365]), t =>
            {
                var (nominal, capitalizacoes) = t;
                var efetiva = MatematicaFinanceira.TaxaEfetivaDeNominal(nominal, capitalizacoes);
                Assert.True(efetiva >= nominal);
                Perto(nominal, MatematicaFinanceira.TaxaNominalDeEfetiva(efetiva, capitalizacoes), 1e-8m);
            });

        [Fact]
        public void TaxaOver_EEfetiva_SaoInversas() =>
            Verificar(Gen.Select(Gen.Int[1, 1000].Select(i => i / 10000m), Gen.Int[1, 504]), t =>
            {
                var (over, diasUteis) = t;
                var efetiva = MatematicaFinanceira.TaxaOverParaEfetiva(over, diasUteis);
                Perto(over, MatematicaFinanceira.TaxaEfetivaParaOver(efetiva, diasUteis), 1e-8m);
            });

        [Fact]
        public void FatorAcumuladoCDI_Compoe() =>
            Verificar(Gen.Select(TaxaDI.Array[1, 60], TaxaDI.Array[1, 60]), t =>
            {
                var (primeira, segunda) = t;
                var juntas = RendaFixa.FatorAcumuladoCDI(primeira.Concat(segunda).ToArray());
                var porPartes = RendaFixa.FatorAcumuladoCDI(primeira) * RendaFixa.FatorAcumuladoCDI(segunda);
                // Cada fator sai arredondado em 8 casas: a composição erra até 2 × 5e-9 mais o produto.
                Assert.InRange(Math.Abs(juntas - porPartes), 0m, 3e-8m);
            });

        private static Gen<decimal> TaxaDI => Gen.Int[500, 2500].Select(i => i / 10000m);   // 5% a 25% a.a.

        #endregion
    }
}
