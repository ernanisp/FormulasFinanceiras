using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using FormulasFinanceiras;
using FormulasFinanceiras.Internos;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Anexo III da IN RFB 1.700/2017 e bens usados (RIR/2018, art. 322). A tabela embutida é conferida
    // com o anexo oficial guardado em Referencia/Fontes, baixado do site de normas da Receita (idAto
    // 81268) em 29/10/2026. Conferência completa: Claude outputs/conferencia-depreciacao-2026-10-29.md.
    public class DepreciacaoRfbTests
    {
        private record LinhaOficial(string Codigo, int PrazoEmAnos, string Taxa, string Bens);

        private static string Fonte(string arquivo)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var bytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Referencia", "Fontes", arquivo));
            return Encoding.GetEncoding(1252).GetString(bytes);
        }

        private static List<string> Celulas(string tr) =>
            Regex.Matches(tr, @"<t[dh][^>]*>(.*?)</t[dh]>", RegexOptions.Singleline | RegexOptions.IgnoreCase)
                .Select(m => Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(m.Groups[1].Value, "<[^>]+>", " ")), @"\s+", " ").Trim())
                .ToList();

        // Linhas com prazo do anexo oficial, na ordem publicada.
        private static readonly LinhaOficial[] Oficiais = Regex
            .Matches(Fonte("IN-RFB-1700-2017-AnexoIII.html"), "<tr.*?</tr>", RegexOptions.Singleline | RegexOptions.IgnoreCase)
            .Select(m => Celulas(m.Value))
            .Where(c => c.Count == 4 && c[2].All(char.IsDigit) && c[2].Length > 0)
            .Select(c => new LinhaOficial(Regex.Replace(c[0], @"\D", ""), int.Parse(c[2], CultureInfo.InvariantCulture), c[3], c[1].TrimStart('-').Trim()))
            .ToArray();

        // Linhas cuja taxa impressa no anexo compilado não é 1 / prazo, com o motivo e a fonte.
        // Cada exceção precisa continuar valendo: se a Receita corrigir o anexo, o teste avisa.
        private static readonly Dictionary<string, string> TaxasImpressasDivergentes = new()
        {
            // Retificação no DOU de 13/04/2017, seção 1, p. 53 (idAto 82103): "Leia-se: 8517 ... 5 | 20%".
            // O anexo compilado no site não aplicou a retificação.
            ["8517"] = "0%",
            // Taxa em branco desde a IN SRF 162/1998, Anexo I, e nunca corrigida. Prazo de 20 anos nas
            // duas normas; as outras embarcações de 20 anos (8901 a 8904, 8906) têm 5%.
            ["8905"] = "%",
        };

        // ---- Tabela embutida × anexo oficial ----

        [Fact]
        public void AnexoOficialTem220LinhasComPrazo() => Assert.Equal(220, Oficiais.Length);

        [Fact]
        public void TabelaEmbutidaBateComOAnexoOficial()
        {
            var comNcm = Oficiais.Where(o => o.Codigo.Length > 0).ToArray();
            Assert.Equal(comNcm.Length, AnexoIIIDepreciacao.Linhas.Length);
            for (var i = 0; i < comNcm.Length; i++)
            {
                var (oficial, embutida) = (comNcm[i], AnexoIIIDepreciacao.Linhas[i]);
                Assert.Equal(oficial.Codigo, embutida.Codigo);
                Assert.Equal(oficial.PrazoEmAnos, embutida.PrazoEmAnos);
                Assert.Equal(oficial.Bens, embutida.Bens);
            }
        }

        [Fact]
        public void InstalacoesEEdificacoesBatemComAsLinhasSemNcm()
        {
            var semNcm = Oficiais.Where(o => o.Codigo.Length == 0).ToDictionary(o => o.Bens, o => o.PrazoEmAnos);
            Assert.Equal(Contabil.PrazoVidaUtilFiscalInstalacoes, semNcm["INSTALAÇÕES"]);
            Assert.Equal(Contabil.PrazoVidaUtilFiscalEdificacoes, semNcm["EDIFICAÇÕES"]);
        }

        [Fact]
        public void TaxaImpressaEhUmSobreOPrazo_ExcetoAsDivergenciasRegistradas()
        {
            var divergentes = new List<string>();
            foreach (var linha in Oficiais)
            {
                var numero = linha.Taxa.Replace("%", "").Replace(" ", "").Replace(',', '.');
                var bate = decimal.TryParse(numero, NumberStyles.Number, CultureInfo.InvariantCulture, out var taxa)
                           && Math.Abs(taxa / 100 - 1m / linha.PrazoEmAnos) < 0.0005m;
                if (!bate)
                    divergentes.Add(linha.Codigo);
            }
            Assert.Equal(TaxasImpressasDivergentes.Keys.Order(), divergentes.Order());
            foreach (var (codigo, impressa) in TaxasImpressasDivergentes)
                Assert.Equal(impressa, Oficiais.Single(o => o.Codigo == codigo).Taxa);
        }

        [Fact]
        public void RetificacaoDe2017CorrigeO8517Para20PorCento()
        {
            var celulas = Regex.Matches(Fonte("IN-RFB-1700-2017-Retificacao-LeiaSe.html"), "<tr.*?</tr>", RegexOptions.Singleline | RegexOptions.IgnoreCase)
                .SelectMany(m => Celulas(m.Value)).Select(c => c.Trim('“', '”', ' ')).ToList();
            Assert.Equal("8517", celulas[0]);
            Assert.Equal("5", celulas[2]);
            Assert.Equal("20%", celulas[3]);
            Assert.Equal(0.2m, Contabil.TaxaDepreciacaoFiscal("8517"));
        }

        // ---- Consulta por NCM ----

        [Theory]
        [InlineData("8471", 5)]           // posição exata
        [InlineData("8471.30.12", 5)]     // NCM completo, com pontos
        [InlineData("84713012", 5)]       // NCM completo, só dígitos
        [InlineData("8704.21.10", 4)]     // caminhões
        [InlineData("8429", 4)]
        [InlineData("8480", 3)]
        [InlineData("9403", 10)]
        [InlineData("9406", 25)]          // construções pré-fabricadas
        [InlineData("5701.10.11", 5)]     // capítulo 57 inteiro
        [InlineData("3923.10.00", 5)]     // subposição de 6 dígitos
        [InlineData("8524.31", 3)]        // subposição de 5 dígitos (8524.3)
        [InlineData("8479.89.99", 10)]
        [InlineData("8479.10", 4)]
        [InlineData("8905", 20)]
        public void PrazoVidaUtilFiscal_PeloCodigoMaisEspecifico(string ncm, int anos) =>
            Assert.Equal(anos, Contabil.PrazoVidaUtilFiscal(ncm));

        [Theory]
        [InlineData("8471", 0.2)]
        [InlineData("8704", 0.25)]
        [InlineData("8905", 0.05)]       // calculada pelo prazo: a taxa impressa está em branco
        [InlineData("9406", 0.04)]
        public void TaxaDepreciacaoFiscal_EhUmSobreOPrazo(string ncm, double taxa) =>
            Assert.Equal((decimal)taxa, Contabil.TaxaDepreciacaoFiscal(ncm));

        [Fact]
        public void TaxaDepreciacaoFiscal_TresAnosEhUmTercoExato() =>
            Assert.Equal(1m / 3, Contabil.TaxaDepreciacaoFiscal("8480"));

        [Theory]
        [InlineData("3926.90")]           // duas linhas com prazos diferentes (2 e 5 anos)
        [InlineData("3926.90.00")]
        public void PrazoVidaUtilFiscal_CodigoAmbiguoLanca(string ncm)
        {
            var e = Assert.Throws<ArgumentException>(() => Contabil.PrazoVidaUtilFiscal(ncm));
            Assert.Equal("ncm", e.ParamName);
            Assert.Contains("Correias", e.Message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("9999")]              // fora do anexo
        [InlineData("8479")]              // o anexo só traz subposições de 8479
        [InlineData("3926")]
        [InlineData("")]
        [InlineData("84")]                // menos de 4 dígitos
        [InlineData("847130120")]         // mais de 8 dígitos
        [InlineData("84A1")]
        [InlineData("   ")]
        public void PrazoVidaUtilFiscal_NcmInvalidoOuAusenteLanca(string ncm)
        {
            var e = Assert.Throws<ArgumentException>(() => Contabil.PrazoVidaUtilFiscal(ncm));
            Assert.Equal("ncm", e.ParamName);
        }

        [Fact]
        public void PrazoVidaUtilFiscal_NuloLanca()
        {
            Assert.Throws<ArgumentNullException>(() => Contabil.PrazoVidaUtilFiscal(null!));
            Assert.Throws<ArgumentNullException>(() => Contabil.TaxaDepreciacaoFiscal(null!));
        }

        // ---- Bens usados (RIR/2018, art. 322) ----

        [Theory]
        [InlineData(10, 3, 7)]            // restante (7) > metade (5)
        [InlineData(10, 8, 5)]            // metade (5) > restante (2)
        [InlineData(10, 5, 5)]            // empate
        [InlineData(10, 15, 5)]           // já passou da vida útil: fica a metade
        [InlineData(5, 0, 5)]             // sem uso: a vida útil do bem novo
        [InlineData(25, 2.5, 22.5)]
        public void VidaUtilBemUsado_MaiorEntreMetadeERestante(double novo, double uso, double esperado) =>
            Assert.Equal((decimal)esperado, Contabil.VidaUtilBemUsado((decimal)novo, (decimal)uso));

        [Fact]
        public void VidaUtilBemUsado_Validacao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.VidaUtilBemUsado(0m, 1m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.VidaUtilBemUsado(-1m, 1m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Contabil.VidaUtilBemUsado(10m, -1m));
        }
    }
}
