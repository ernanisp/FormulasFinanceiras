using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // CET, IOF, boleto em atraso e recebíveis. As alíquotas de IOF dos testes são entradas de teste,
    // não valores assumidos pela biblioteca (que não tem padrão).
    public class CreditoRegulatorioTests
    {
        private const decimal Diaria = 0.000082m;
        private const decimal Adicional = 0.0038m;

        [Fact]
        public void CET_DeUmEmprestimoDeUmAno()
        {
            var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) };
            Assert.Equal(0.10m, Bancario.CET(new[] { 1000m, -1100m }, datas, MidpointRounding.AwayFromZero));
        }

        [Fact]
        public void CET_ArredondaEmQuatroCasasDaFracao()
        {
            var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) };
            // 1234,5678 / 1000 − 1 = 23,45678% a.a. → 23,46%.
            Assert.Equal(0.2346m, Bancario.CET(new[] { 1000m, -1234.5678m }, datas, MidpointRounding.AwayFromZero));
        }

        [Theory]
        [InlineData(MidpointRounding.ToEven, "0.1234")]
        [InlineData(MidpointRounding.AwayFromZero, "0.1235")]
        public void CET_ModoDeArredondamentoMudaOEmpateExato(MidpointRounding modo, string esperado)
        {
            var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) };
            // 1123,45 / 1000 − 1 = 12,345% a.a., exatamente no meio entre 12,34% e 12,35%.
            Assert.Equal(decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture),
                Bancario.CET(new[] { 1000m, -1123.45m }, datas, modo));
        }

        // C-06 da auditoria: CET com várias parcelas e valor de referência independente.
        [Fact]
        public void CET_ComVariasParcelas_BateComOExemploDoExcel()
        {
            // Exemplo da função XIRR (Microsoft Support, "Função XIRR"): valores −10.000, 2.750, 4.250,
            // 3.250 e 2.750 em 01/01/2008, 01/03/2008, 30/10/2008, 15/02/2009 e 01/04/2009 dão 0,373362535
            // (37,34%). Aqui o sinal é o do crédito (recebe 10.000 e paga as parcelas), com a base de
            // 365 dias do CET e o arredondamento em 4 casas da fração.
            var fluxos = new[] { 10000m, -2750m, -4250m, -3250m, -2750m };
            var datas = new[]
            {
                new DateOnly(2008, 1, 1), new DateOnly(2008, 3, 1), new DateOnly(2008, 10, 30),
                new DateOnly(2009, 2, 15), new DateOnly(2009, 4, 1),
            };
            Assert.Equal(0.3734m, Bancario.CET(fluxos, datas, MidpointRounding.AwayFromZero));
        }

        [Fact]
        public void CET_DeDuasParcelasAnuais_BateComASolucaoAlgebrica()
        {
            // Recebe 1000 e paga 600 em 365 dias e 600 em 730: 1000 = 600·x + 600·x², com x = 1/(1 + r).
            // x = (−600 + √(600² + 4·600·1000)) / (2·600); a raiz sai de uma equação do 2º grau, sem
            // iteração, e r = 1/x − 1.
            var x = (-600.0 + Math.Sqrt(600.0 * 600.0 + 4 * 600.0 * 1000.0)) / 1200.0;
            var esperado = Math.Round(1 / x - 1, 4, MidpointRounding.AwayFromZero);
            var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1) };
            Assert.Equal((decimal)esperado, Bancario.CET(new[] { 1000m, -600m, -600m }, datas, MidpointRounding.AwayFromZero));
            Assert.Equal(0.1307m, (decimal)esperado);
        }

        [Fact]
        public void CET_TarifaAumentaOCusto()
        {
            var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) };
            var semTarifa = Bancario.CET(new[] { 1000m, -1100m }, datas, MidpointRounding.AwayFromZero);
            var comTarifa = Bancario.CET(new[] { 990m, -1100m }, datas, MidpointRounding.AwayFromZero);
            // 1100 / 1000 − 1 = 10% e 1100 / 990 − 1 = 11,1111…% (um ano de 365 dias).
            Assert.Equal(0.1000m, semTarifa);
            Assert.Equal(0.1111m, comTarifa);
        }

        [Fact]
        public void IOFCredito_PrazoCurto()
        {
            // 10.000 × (0,000082 × 30 + 0,0038) = 10.000 × 0,00626 = 62,60
            Assert.Equal(62.6m, Bancario.IOFCredito(10000m, 30, Diaria, Adicional));
        }

        [Fact]
        public void IOFCredito_LimitaOPrazoEmTrezentosESessentaECincoDias()
        {
            Assert.Equal(Bancario.IOFCredito(10000m, 365, Diaria, Adicional), Bancario.IOFCredito(10000m, 1000, Diaria, Adicional));
            Assert.Equal(10000m * ((Diaria * 365) + Adicional), Bancario.IOFCredito(10000m, 400, Diaria, Adicional));
        }

        [Fact]
        public void IOFCredito_SemAliquotasNaoCobra() =>
            Assert.Equal(0m, Bancario.IOFCredito(10000m, 100, 0m, 0m));

        [Fact]
        public void IOFCreditoParcelado_SomaPorParcela()
        {
            // 5.000 × 0,000082 × 30 + 5.000 × 0,000082 × 60 + 10.000 × 0,0038 = 12,3 + 24,6 + 38 = 74,9
            var iof = Bancario.IOFCreditoParcelado(new[] { 5000m, 5000m }, new[] { 30, 60 }, Diaria, Adicional);
            Assert.Equal(74.9m, iof);
        }

        [Fact]
        public void IOFCreditoParcelado_UmaParcelaIgualaPagamentoUnico() =>
            Assert.Equal(Bancario.IOFCredito(8000m, 45, Diaria, Adicional),
                Bancario.IOFCreditoParcelado(new[] { 8000m }, new[] { 45 }, Diaria, Adicional));

        [Fact]
        public void IOF_Validacao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.IOFCredito(-1m, 10, Diaria, Adicional));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.IOFCredito(1m, -1, Diaria, Adicional));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.IOFCredito(1m, 1, -Diaria, Adicional));
            Assert.Throws<ArgumentException>(() => Bancario.IOFCreditoParcelado(new[] { 1m }, new[] { 1, 2 }, Diaria, Adicional));
        }

        [Fact]
        public void Boleto_SemAtrasoNaoMuda() =>
            Assert.Equal(1000m, Bancario.ValorBoletoEmAtraso(1000m, 0, 0.02m, 0.01m));

        [Fact]
        public void Boleto_MultaMaisJurosProRata()
        {
            // 1.000 + 2% de multa (20) + 1% a.m. pro rata por 10 dias (3,3333...)
            var valor = Bancario.ValorBoletoEmAtraso(1000m, 10, 0.02m, 0.01m);
            Assert.Equal(1023.3333m, Math.Round(valor, 4));
        }

        [Fact]
        public void Boleto_Validacao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.ValorBoletoEmAtraso(1000m, -1, 0.02m, 0.01m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.ValorBoletoEmAtraso(1000m, 1, -0.02m, 0.01m));
        }

        [Fact]
        public void Antecipacao_DescontaACompostoEDescontaTarifa()
        {
            var liquido = Bancario.AntecipacaoDeRecebiveis(new[] { 1000m, 2000m }, new[] { 30, 60 }, 0.02m, 10m);
            // 1000 / 1,02 + 2000 / 1,02² − 10, calculado fora do código (Python, Decimal de 40 dígitos).
            const decimal esperado = 2892.729719338715878508266052m;
            Assert.InRange(liquido, esperado - 1e-9m, esperado + 1e-9m);
        }

        [Fact]
        public void Antecipacao_ComFatorDeDescontoQueZera_LancaOverflowComMensagemEmPortugues()
        {
            // 1 − 99,9% a.m. por 10.800 dias (360 meses): o fator 0,001^360 arredonda para zero no decimal.
            var ex = Assert.Throws<OverflowException>(() =>
                Bancario.AntecipacaoDeRecebiveis(new[] { 100m }, new[] { 10_800 }, -0.999m));
            Assert.Contains("intervalo representável", ex.Message);
        }

        [Fact]
        public void Antecipacao_VencimentoHojeNaoDesconta() =>
            Assert.Equal(1000m, Bancario.AntecipacaoDeRecebiveis(new[] { 1000m }, new[] { 0 }, 0.05m));

        [Fact]
        public void TaxaEfetivaDeAntecipacao_RecuperaATaxaMensal()
        {
            var liquido = Bancario.AntecipacaoDeRecebiveis(new[] { 1000m }, new[] { 45 }, 0.03m);
            var taxa = Bancario.TaxaEfetivaDeAntecipacao(1000m, liquido, 45);
            Assert.InRange(taxa, 0.03m - 1e-12m, 0.03m + 1e-12m);
        }

        [Fact]
        public void Antecipacao_Validacao()
        {
            Assert.Throws<ArgumentException>(() => Bancario.AntecipacaoDeRecebiveis(new[] { 1m }, new[] { 1, 2 }, 0.01m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.AntecipacaoDeRecebiveis(new[] { 1m }, new[] { -1 }, 0.01m));
            Assert.Throws<ArgumentOutOfRangeException>(() => Bancario.TaxaEfetivaDeAntecipacao(0m, 1m, 1m));
        }
    }
}
