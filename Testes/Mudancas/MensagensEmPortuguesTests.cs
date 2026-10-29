using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Mudancas
{
    // C-14 da auditoria: as validações de dias e casas decimais usavam ArgumentOutOfRangeException.ThrowIf*,
    // cuja mensagem vem em inglês do framework. Passam a usar o Validar, com mensagem em português; o tipo
    // da exceção e o ParamName continuam os mesmos.
    public class MensagensEmPortuguesTests
    {
        public static TheoryData<string, string, Action> Casos() => new()
        {
            { "IOFCredito", "diasDoPrazo", () => Bancario.IOFCredito(1000m, -1, 0.000082m, 0.0038m) },
            { "IOFCreditoParcelado", "diasAteCadaParcela", () => Bancario.IOFCreditoParcelado(new[] { 100m }, new[] { -1 }, 0.000082m, 0.0038m) },
            { "ValorBoletoEmAtraso", "diasDeAtraso", () => Bancario.ValorBoletoEmAtraso(1000m, -1, 0.02m, 0.01m) },
            { "AntecipacaoDeRecebiveis", "diasAteVencimento", () => Bancario.AntecipacaoDeRecebiveis(new[] { 100m }, new[] { -1 }, 0.01m) },
            { "ValorPresenteDiasUteis", "diasUteis", () => RendaFixa.ValorPresenteDiasUteis(100m, 0.1m, -1) },
            { "PrecoLTN", "diasUteis", () => RendaFixa.PrecoLTN(1000m, 0.1m, -1) },
            { "TaxaLTN", "diasUteis", () => RendaFixa.TaxaLTN(1000m, 900m, -1) },
            { "CotacaoLFT", "diasUteis", () => RendaFixa.CotacaoLFT(0.0001m, -1) },
            { "VnaProjetadoNTNB(período)", "diasCorridosDoPeriodo", () => RendaFixa.VnaProjetadoNTNB(1000m, 0.005m, 0, 0) },
            { "VnaProjetadoNTNB(decorridos negativo)", "diasCorridosDecorridos", () => RendaFixa.VnaProjetadoNTNB(1000m, 0.005m, -1, 30) },
            { "VnaProjetadoNTNB(decorridos maior)", "diasCorridosDecorridos", () => RendaFixa.VnaProjetadoNTNB(1000m, 0.005m, 31, 30) },
            { "AliquotaIRRegressivo", "diasCorridos", () => RendaFixa.AliquotaIRRegressivo(-1) },
            { "AliquotaIOFRegressivo", "diasCorridos", () => RendaFixa.AliquotaIOFRegressivo(0) },
            { "IOFRegressivo", "diasCorridos", () => RendaFixa.IOFRegressivo(100m, 110m, -1) },
            { "Arredondar(casas negativas)", "casas", () => PoliticaArredondamento.Arredondar(-1, MidpointRounding.ToEven) },
            { "Arredondar(casas acima de 28)", "casas", () => PoliticaArredondamento.Arredondar(29, MidpointRounding.ToEven) },
            { "Arredondar(modo inválido)", "modo", () => PoliticaArredondamento.Arredondar(2, (MidpointRounding)99) },
        };

        [Theory]
        [MemberData(nameof(Casos))]
        public void ArgumentoForaDoIntervalo_LancaComMensagemEmPortugues(string nome, string parametro, Action chamada)
        {
            var erro = Assert.Throws<ArgumentOutOfRangeException>(chamada);
            Assert.True(parametro == erro.ParamName, $"{nome}: ParamName era '{erro.ParamName}'.");
            Assert.DoesNotContain(" must ", erro.Message);
            Assert.Contains(parametro, erro.Message);
        }
    }
}
