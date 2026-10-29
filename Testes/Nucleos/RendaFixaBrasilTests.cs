using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // CDI, Tesouro Direto e IR regressivo. CDI pelas regras do Caderno de Fórmulas CDBs-DIs da B3
    // (28/06/2021, item 6.1); títulos públicos pelos exemplos da Metodologia de Cálculo dos Títulos
    // Públicos Federais Ofertados nos Leilões Primários (STN, Tabela 3 e exemplos com liquidação em
    // 21/05/2008); alíquotas da Lei 11.033/2004, art. 1º; IOF regressivo pelo Decreto 6.306/2007, art. 32
    // e anexo. Ver docs/PARAMETROS-REGULATORIOS.md, itens 3, 5, 6 e 10.
    public class RendaFixaBrasilTests
    {
        // ---- CDI ----

        [Fact]
        public void FatorDiarioDI_TaxaDiariaArredondadaEm8Casas()
        {
            // TDI = (1 + DI/100)^(1/252) − 1, arredondada em 8 casas.
            Assert.Equal(1.00050788m, RendaFixa.FatorDiarioDI(0.1365m));
            Assert.Equal(1.00039270m, RendaFixa.FatorDiarioDI(0.1040m));
        }

        [Fact]
        public void FatorAcumuladoCDI_UmAnoA10PorCentoPelasRegrasDaB3()
        {
            // Com a TDI em 8 casas, 252 dias a 10% não dão exatamente 1,10.
            var taxas = new decimal[252];
            Array.Fill(taxas, 0.10m);
            Assert.Equal(1.10000096m, RendaFixa.FatorAcumuladoCDI(taxas));
        }

        [Fact]
        public void FatorAcumuladoCDI_PercentualIncideNaTaxaDiaria()
        {
            var taxas = new[] { 0.1365m, 0.1365m, 0.1315m, 0.1040m };
            Assert.Equal(1.00190018m, RendaFixa.FatorAcumuladoCDI(taxas));
            Assert.Equal(1.00209034m, RendaFixa.FatorAcumuladoCDI(taxas, 1.10m));
            Assert.Equal(1m, RendaFixa.FatorAcumuladoCDI(taxas, 0m));
            Assert.Equal(1m, RendaFixa.FatorAcumuladoCDI(ReadOnlySpan<decimal>.Empty));
        }

        [Fact]
        public void CDI_Validacao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.FatorDiarioDI(-1m));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.FatorAcumuladoCDI(new[] { 0.1m }, -0.1m));
        }

        // ---- Tesouro: exemplos da STN ----

        private static readonly int[] DiasUteisNTNB = { 61, 190, 314, 439, 564 };
        private static readonly int[] DiasUteisNTNF = { 28, 159, 281, 409, 532, 660, 784, 911, 1036, 1162, 1285, 1415 };

        [Fact]
        public void PrecoLTN_ExemploDaSTN() =>
            Assert.Equal(753.315323m, RendaFixa.PrecoLTN(1000m, 0.1436m, 532));

        [Fact]
        public void TaxaLTN_ExemploDaSTN() =>
            Assert.Equal(0.1436m, RendaFixa.TaxaLTN(1000m, 753.315323m, 532));

        [Fact]
        public void PrecoLTN_TruncaATaxaNaSextaCasaPercentual() =>
            // 14,36000099% vira 14,360000%.
            Assert.Equal(RendaFixa.PrecoLTN(1000m, 0.1436m, 532), RendaFixa.PrecoLTN(1000m, 0.1436000099m, 532));

        [Fact]
        public void PrecoLTN_UmAnoADezPorCento() =>
            Assert.Equal(909.090909m, RendaFixa.PrecoLTN(1000m, 0.10m, 252));

        [Fact]
        public void CotacaoLFT_ExemploDaSTN() =>
            Assert.Equal(100.1158m, RendaFixa.CotacaoLFT(-0.0002m, 1459));

        [Fact]
        public void VnaProjetadoLFT_ExemploDaSTN() =>
            Assert.Equal(3451.215345m, RendaFixa.VnaProjetadoLFT(3449.694215m, 0.1175m));

        [Fact]
        public void PrecoLFT_ExemploDaSTN() =>
            Assert.Equal(3455.211852m, RendaFixa.PrecoLFT(3451.215345m, -0.0002m, 1459));

        [Fact]
        public void PrecoLFT_SemAgioEhOVna() =>
            Assert.Equal(15000m, RendaFixa.PrecoLFT(15000m, 0m, 300));

        [Fact]
        public void VnaProjetadoNTNB_ExemploDaSTN() =>
            // Pró-rata em dias corridos: de 15/05/2008 a 21/05/2008 (6) sobre 15/05 a 15/06 (31).
            Assert.Equal(1728.461136m, RendaFixa.VnaProjetadoNTNB(1726.926459m, 0.0046m, 6, 31));

        [Fact]
        public void CotacaoNTNB_ExemploDaSTN() =>
            Assert.Equal(97.0813m, RendaFixa.CotacaoNTNB(0.0829m, DiasUteisNTNB));

        [Fact]
        public void PrecoNTNB_ExemploDaSTN() =>
            Assert.Equal(1678.012540m, RendaFixa.PrecoNTNB(1728.461136m, 0.0829m, DiasUteisNTNB));

        [Fact]
        public void PrecoNTNF_ExemploDaSTN() =>
            Assert.Equal(903.075616m, RendaFixa.PrecoNTNF(1000m, 0.1366m, DiasUteisNTNF));

        [Fact]
        public void CupomPagoTesouro_ExemplosDaSTN()
        {
            // Fator (1 + taxa)^0,5 − 1 arredondado em 8 casas; valor do cupom truncado em 6.
            Assert.Equal(48.808850m, RendaFixa.CupomPagoTesouro(1000m, RendaFixa.TaxaCupomNTNF));
            Assert.Equal(51.053144m, RendaFixa.CupomPagoTesouro(1726.926459m, RendaFixa.TaxaCupomNTNB));
        }

        [Fact]
        public void CupomSemestral_ValorContinuo()
        {
            // Sem as regras da STN: o cupom pago pela STN é 48,808850 (ver CupomPagoTesouro).
            Assert.Equal(48.808848m, Math.Round(RendaFixa.CupomSemestral(1000m, RendaFixa.TaxaCupomNTNF), 6));
            Assert.Equal(2.956301m, Math.Round(RendaFixa.CupomSemestral(100m, RendaFixa.TaxaCupomNTNB), 6));
        }

        [Fact]
        public void PrecoNTNF_QuaseAoParQuandoATaxaIgualaOCupom()
        {
            // O cupom do fluxo é 48,80885 (A-5), um pouco acima do contínuo; o PU fica perto de 1.000.
            var preco = RendaFixa.PrecoNTNF(1000m, 0.10m, new[] { 126, 252, 378, 504 });
            Assert.InRange(preco, 1000m - 1e-5m, 1000m + 1e-5m);
        }

        [Fact]
        public void PrecoTituloComCupons_ValorContinuoAoPar()
        {
            var preco = RendaFixa.PrecoTituloComCupons(4500m, 0.06m, 0.06m, new[] { 126, 252 });
            Assert.InRange(preco, 4500m - 1e-9m, 4500m + 1e-9m);
        }

        [Fact]
        public void PrecoTituloComCupons_MaiorTaxaMenorPreco()
        {
            var fluxos = new[] { 126, 252, 378 };
            Assert.True(RendaFixa.PrecoNTNF(1000m, 0.12m, fluxos) < RendaFixa.PrecoNTNF(1000m, 0.10m, fluxos));
            Assert.True(RendaFixa.PrecoNTNB(4500m, 0.08m, fluxos) < RendaFixa.PrecoNTNB(4500m, 0.06m, fluxos));
        }

        [Fact]
        public void Tesouro_Validacao()
        {
            Assert.Throws<ArgumentException>(() => RendaFixa.PrecoNTNF(1000m, 0.1m, ReadOnlySpan<int>.Empty));
            Assert.Throws<ArgumentException>(() => RendaFixa.PrecoNTNF(1000m, 0.1m, new[] { 252, 126 }));
            Assert.Throws<ArgumentException>(() => RendaFixa.CotacaoNTNB(0.06m, ReadOnlySpan<int>.Empty));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.PrecoLTN(1000m, 0.1m, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.PrecoLTN(1000m, -1m, 10));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TaxaLTN(1000m, 0m, 10));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TaxaLTN(1000m, 900m, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.CotacaoLFT(0.1m, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.VnaProjetadoLFT(1000m, -1m));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.VnaProjetadoNTNB(1000m, 0.004m, -1, 31));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.VnaProjetadoNTNB(1000m, 0.004m, 6, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.VnaProjetadoNTNB(1000m, 0.004m, 32, 31));
        }

        // ---- IR regressivo ----

        [Theory]
        [InlineData(0, "0.225"), InlineData(180, "0.225"), InlineData(181, "0.20"), InlineData(360, "0.20")]
        [InlineData(361, "0.175"), InlineData(720, "0.175"), InlineData(721, "0.15"), InlineData(5000, "0.15")]
        public void AliquotaIRRegressivo_Fronteiras(int dias, string esperada) =>
            Assert.Equal(decimal.Parse(esperada, System.Globalization.CultureInfo.InvariantCulture), RendaFixa.AliquotaIRRegressivo(dias));

        [Fact]
        public void AliquotaIRRegressivo_RejeitaPrazoNegativo() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.AliquotaIRRegressivo(-1));

        [Fact]
        public void DiasParaIR_SubtraiAsDatasSemMaisUm()
        {
            Assert.Equal(180, RendaFixa.DiasParaIR(new DateOnly(2025, 1, 1), new DateOnly(2025, 6, 30)));
            Assert.Equal(0, RendaFixa.DiasParaIR(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 1)));
            Assert.Throws<ArgumentException>(() => RendaFixa.DiasParaIR(new DateOnly(2025, 2, 1), new DateOnly(2025, 1, 1)));
        }

        [Fact]
        public void ImpostoDeRenda()
        {
            Assert.Equal(200m, RendaFixa.ImpostoDeRendaRegressivo(1000m, 181));
            Assert.Equal(800m, RendaFixa.RendimentoLiquidoRegressivo(1000m, 181));
            Assert.Equal(0m, RendaFixa.ImpostoDeRendaRegressivo(-50m, 10));
            Assert.Equal(-50m, RendaFixa.RendimentoLiquidoRegressivo(-50m, 10));
        }

        // ---- IOF regressivo (Decreto 6.306/2007, art. 32 e anexo) ----

        [Fact]
        public void AliquotaIOFRegressivo_TabelaDoAnexo()
        {
            // Anexo do Decreto 6.306/2007, "Nº de dias / % limite do rendimento", do dia 1 ao 29; 0% no 30º.
            int[] tabela = [96, 93, 90, 86, 83, 80, 76, 73, 70, 66, 63, 60, 56, 53, 50, 46, 43, 40, 36, 33, 30, 26, 23, 20, 16, 13, 10, 6, 3];
            for (var dia = 1; dia <= 29; dia++)
                Assert.Equal(tabela[dia - 1] / 100m, RendaFixa.AliquotaIOFRegressivo(dia));
            Assert.Equal(0m, RendaFixa.AliquotaIOFRegressivo(30));
            Assert.Equal(0m, RendaFixa.AliquotaIOFRegressivo(5000));
        }

        [Fact]
        public void AliquotaIOFRegressivo_RejeitaPrazoForaDaTabela()
        {
            // O anexo começa no dia 1: resgate no mesmo dia não está na tabela.
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.AliquotaIOFRegressivo(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.AliquotaIOFRegressivo(-1));
        }

        [Fact]
        public void IOFRegressivo_LimitadoAoPercentualDoRendimento()
        {
            // 10 dias: 1% × 10 × 11.000 = 1.100, limitado a 66% do rendimento de 1.000 = 660.
            Assert.Equal(660m, RendaFixa.IOFRegressivo(10000m, 11000m, 10));
            Assert.Equal(30m, RendaFixa.IOFRegressivo(10000m, 11000m, 29));
            Assert.Equal(0m, RendaFixa.IOFRegressivo(10000m, 11000m, 30));
        }

        [Fact]
        public void IOFRegressivo_LimitadoAUmPorCentoAoDiaSobreOResgate()
        {
            // 1 dia: 96% do rendimento de 100 = 96, mas 1% × 1 × 200 = 2.
            Assert.Equal(2m, RendaFixa.IOFRegressivo(100m, 200m, 1));
        }

        [Fact]
        public void IOFRegressivo_SemRendimentoNaoHaImposto() =>
            Assert.Equal(0m, RendaFixa.IOFRegressivo(1000m, 900m, 5));

        [Fact]
        public void IOFRegressivo_Validacao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.IOFRegressivo(-1m, 100m, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.IOFRegressivo(100m, -1m, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.IOFRegressivo(100m, 110m, 0));
        }

        [Fact]
        public void TributarResgate_IRSobreORendimentoLiquidoDoIOF()
        {
            // IN RFB 1.585/2015, art. 46, §1º: base do IR = alienação líquida do IOF − valor aplicado.
            var r = RendaFixa.TributarResgate(10000m, 11000m, 10);
            Assert.Equal(1000m, r.RendimentoBruto);
            Assert.Equal(660m, r.IOF);
            Assert.Equal(76.5m, r.IR);        // (1.000 − 660) × 22,5%
            Assert.Equal(263.5m, r.RendimentoLiquido);

            r = RendaFixa.TributarResgate(10000m, 11000m, 29);
            Assert.Equal(30m, r.IOF);
            Assert.Equal(218.25m, r.IR);      // 970 × 22,5%
            Assert.Equal(751.75m, r.RendimentoLiquido);
        }

        [Fact]
        public void TributarResgate_SemIOFDesdeO30oDia()
        {
            var r = RendaFixa.TributarResgate(10000m, 11000m, 30);
            Assert.Equal(0m, r.IOF);
            Assert.Equal(225m, r.IR);
            Assert.Equal(775m, r.RendimentoLiquido);

            r = RendaFixa.TributarResgate(10000m, 11000m, 181);
            Assert.Equal(0m, r.IOF);
            Assert.Equal(200m, r.IR);
        }

        [Fact]
        public void TributarResgate_ComPrejuizoNaoHaImposto()
        {
            var r = RendaFixa.TributarResgate(1000m, 900m, 5);
            Assert.Equal(-100m, r.RendimentoBruto);
            Assert.Equal(0m, r.IOF);
            Assert.Equal(0m, r.IR);
            Assert.Equal(-100m, r.RendimentoLiquido);
        }

        // C-13 da auditoria: resgate no mesmo dia sem rendimento não tem o que tributar.
        [Theory]
        [InlineData(1000, 1000)]
        [InlineData(1000, 900)]
        public void TributarResgate_NoMesmoDiaSemRendimento_NaoTemImposto(int aplicado, int resgate)
        {
            var r = RendaFixa.TributarResgate(aplicado, resgate, 0);
            Assert.Equal(resgate - aplicado, r.RendimentoBruto);
            Assert.Equal(0m, r.IOF);
            Assert.Equal(0m, r.IR);
            Assert.Equal(resgate - aplicado, r.RendimentoLiquido);
            Assert.Equal(0m, RendaFixa.IOFRegressivo(aplicado, resgate, 0));
        }

        [Fact]
        public void TributarResgate_NoMesmoDiaComRendimento_ContinuaForaDaTabelaDoDecreto()
        {
            // O anexo do Decreto 6.306 começa no dia 1: com rendimento, 0 dia segue sem alíquota definida.
            Assert.Equal("diasCorridos", Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TributarResgate(1000m, 1100m, 0)).ParamName);
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.TributarResgate(1000m, 1000m, -1));
        }

        [Fact]
        public void CompararCdbELci_EmUmAno()
        {
            // 365 dias: alíquota de 17,5%. CDB 12% a.a. rende 12% × 82,5% = 9,9% líquido; a LCI de 10% vence.
            var r = RendaFixa.CompararCdbELci(0.12m, 0.10m, 365);
            Assert.Equal(0.175m, r.AliquotaIR);
            Assert.InRange(r.RendimentoLiquidoCdb, 0.099m - 1e-12m, 0.099m + 1e-12m);
            Assert.InRange(r.RendimentoLiquidoLci, 0.10m - 1e-12m, 0.10m + 1e-12m);
            // Empate: 10% / (1 − 17,5%) = 12,1212...% a.a.
            Assert.InRange(r.TaxaAnualCdbEquivalente, (0.10m / 0.825m) - 1e-12m, (0.10m / 0.825m) + 1e-12m);
        }

        [Fact]
        public void CompararCdbELci_NaTaxaEquivalenteOsLiquidosEmpatam()
        {
            var r = RendaFixa.CompararCdbELci(0.12m, 0.09m, 500);
            var empate = RendaFixa.CompararCdbELci(r.TaxaAnualCdbEquivalente, 0.09m, 500);
            Assert.InRange(empate.RendimentoLiquidoCdb - empate.RendimentoLiquidoLci, -1e-12m, 1e-12m);
        }

        [Fact]
        public void CompararCdbELci_Validacao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.CompararCdbELci(0.1m, 0.1m, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => RendaFixa.CompararCdbELci(-1m, 0.1m, 100));
        }
    }

    internal static class MatematicaDecimalHelper
    {
        public static decimal Elevar(decimal @base, int expoente)
        {
            var r = 1m;
            for (var i = 0; i < expoente; i++)
                r *= @base;
            return r;
        }
    }
}
