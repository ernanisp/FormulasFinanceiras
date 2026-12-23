using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTest_FinancialFormulas.Caracterizacao
{
    // Um caso do golden master reproduzido na biblioteca atual, com o que o 1.3.1 gravou e o que
    // a versão atual devolveu. Os argumentos ficam indexados pelo nome do parâmetro.
    public sealed class CasoReproduzido
    {
        public string Metodo { get; init; } = "";
        public IReadOnlyDictionary<string, object> Argumentos { get; init; } = new Dictionary<string, object>();
        public bool ViaDouble { get; init; }
        public decimal? ResultadoOriginal { get; init; }
        public string ExcecaoOriginal { get; init; }
        public decimal? ResultadoAtual { get; init; }
        public Exception ExcecaoAtual { get; init; }

        // Chama o mesmo método de novo trocando um argumento; null se lançar exceção.
        public Func<string, decimal, decimal?> Reavaliar { get; init; }

        public decimal Decimal(string parametro) => (decimal)Argumentos[parametro];
    }

    // Mudança de resultado aprovada: explica por que um caso deixou de ser igual ao 1.3.1 e diz
    // qual resultado novo é aceito. "Prova" aponta para os testes que demonstram, com fonte, que
    // o resultado novo é o correto.
    public sealed record Divergencia(string Id, string Decisao, string Motivo, string Prova, Func<CasoReproduzido, bool> Aceita);

    // Mudanças de resultado aprovadas (docs/interno/analise.md, §8, decisão 4). O golden master continua
    // sendo o comportamento do 1.3.1; um caso que diverge só passa se uma regra daqui aceitá-lo.
    // Nunca afrouxar uma regra para "fazer passar": uma divergência nova precisa de teste e fonte.
    public static class Divergencias
    {
        // Diferença máxima entre o valor do 1.3.1 e o novo para atribuí-la à potência exata. A via
        // double garante ~15 dígitos, mas cancelamentos como (1 + i)^n − 1 com i·n pequeno perdem
        // 2 ou 3 dígitos; 1e-9 relativo cobre isso com folga e ainda pega erro de fórmula.
        private const decimal DiferencaMaximaPotenciaExata = 1e-9m;

        // Métodos cujo resultado mudou por trocar Math.Pow pela potência exata. Lista fechada: uma
        // regressão numérica em outro método via double (diferença ≤ 1e-9) não pode passar por esta regra.
        // Hoje, só CalcAnnualPercentageYield tem caso que diverge por esse motivo.
        private static readonly HashSet<string> MetodosComPotenciaExata = new HashSet<string>
        {
            "CalcAnnualPercentageYield",
        };

        // Unificar duplicados muda no máximo o último dígito de um resultado com 28 casas.
        private const decimal DiferencaMaximaUltimaCasa = 1e-25m;

        private static readonly HashSet<string> PrazoMedioRecebimento = new HashSet<string>
        {
            "CalcAverageCollectionPeriod", "CalcReceivablesConversionPeriod",
        };

        // Taxa vizinha de zero e distância máxima até o limite, para conferir a continuidade.
        private const decimal TaxaQuaseZero = 0.00000001m;
        private const decimal ToleranciaContinuidade = 0.0001m;

        // Métodos de série uniforme que passam a aceitar taxa zero, com o nome do parâmetro da taxa.
        private static readonly Dictionary<string, string> TaxaDasSeries = new Dictionary<string, string>
        {
            ["CalcBalloonLoanPayment"] = "ratePerPeriod",
            ["CalcBalloonBalanceOfLoan"] = "ratePerPayment",
            ["CalcLoanPayment"] = "ratePerPeriod",
            ["CalcRemainingBalanceOnLoan"] = "ratePerPayment",
            ["CalcEquivalentAnnualAnnuity"] = "ratePerPeriod",
            ["CalcDiscountedPaybackPeriod"] = "rate",
            ["CalcFutureValueOfAnnuity"] = "ratePerPeriod",
            ["CalcFutureValueOfAnnuityWithContinuousCompounding"] = "rate",
            ["CalcNumberOfPeriodsForFutureValueOfAnnuity"] = "rate",
            ["CalcAnnuityPaymentPresentValue"] = "ratePerPeriod",
            ["CalcAnnuityPaymentFutureValue"] = "ratePerPeriod",
            ["CalcNumberOfPeriodsForPresentValueOfAnnuity"] = "rate",
            ["CalcPresentValueOfAnnuity"] = "ratePerPeriod",
            ["CalcPresentValueAnnuityFactor"] = "ratePerPeriod",
            ["CalcPresentValueOfAnnuityDue"] = "ratePerPeriod",
            ["CalcFutureValueOfAnnuityDue"] = "ratePerPeriod",
            ["CalcAnnuityDuePaymentUsingPresentValue"] = "ratePerPeriod",
            ["CalcAnnuityDuePaymentUsingFutureValue"] = "ratePerPeriod",
        };

        private static bool ContinuoNaTaxaZero(CasoReproduzido c)
        {
            if (!TaxaDasSeries.TryGetValue(c.Metodo, out var taxa) || c.Decimal(taxa) != 0)
                return false;
            if (c.ExcecaoOriginal == null || c.ResultadoAtual is not decimal atual)
                return false;
            if (c.Reavaliar(taxa, TaxaQuaseZero) is not decimal vizinho)
                return false;
            return Math.Abs(atual - vizinho) <= ToleranciaContinuidade * Math.Max(Math.Abs(atual), Math.Abs(vizinho));
        }

        // Exceções que o 1.3.1 lançava sem explicar a causa.
        private static readonly HashSet<string> ExcecoesGenericas = new HashSet<string>
        {
            typeof(DivideByZeroException).FullName,
            typeof(OverflowException).FullName,
            typeof(NullReferenceException).FullName,
            typeof(InvalidCastException).FullName,
        };

        // A exceção nova é ArgumentException (ou derivada) e diz qual parâmetro é inválido.
        private static bool ViraArgumentException(CasoReproduzido c) =>
            c.ExcecaoOriginal != null && ExcecoesGenericas.Contains(c.ExcecaoOriginal)
            && c.ExcecaoAtual is ArgumentException { ParamName: { Length: > 0 } };

        // A exceção nova precisa apontar um argumento que o caso realmente recebeu e que viola a
        // condição escrita na mensagem; assim uma validação errada (que rejeita valor válido) falha aqui.
        private static bool ValorViraExcecaoJustificada(CasoReproduzido c)
        {
            if (c.ResultadoOriginal == null || c.ExcecaoAtual is not ArgumentException erro)
                return false;

            if (erro is ArgumentOutOfRangeException { ActualValue: decimal valor } foraDoIntervalo)
            {
                var recebido = c.Argumentos.Values.Any(a => a is decimal d && d == valor || a is decimal[] lista && lista.Contains(valor));
                if (!recebido)
                    return false;
                // "Maior que zero" rejeitando exatamente 0 onde o 1.3.1 dava um valor, ou "não pode
                // ser zero" (o 1.3.1 nunca devolvia valor com divisor zero), seria validação demais.
                var mensagem = foraDoIntervalo.Message;
                if (mensagem.Contains("não pode ser zero")) return false;
                if (mensagem.Contains("não pode ser negativo")) return valor < 0;
                if (mensagem.Contains("maior que −100%")) return valor <= -1;
                if (mensagem.Contains("menores que −100%")) return valor < -1;
                if (mensagem.Contains("maior que a taxa de crescimento"))
                    return c.Argumentos.Values.OfType<decimal>().Count(outro => outro >= valor) >= 2;
                if (mensagem.Contains("menor que 100%")) return valor >= 1;
                if (mensagem.Contains("maior que zero")) return valor < 0;
                return false;
            }

            return erro.Message.Contains("não pode ser vazia")
                   && c.Argumentos.Values.Any(a => a is decimal[] lista && lista.Length == 0);
        }

        // Quantos casos do golden master cada regra explica hoje. Se uma mudança de código mover um caso
        // de "igual" para uma regra, ou de uma regra para outra, este número muda e o teste falha: a
        // contagem só se atualiza depois de conferir o caso (nunca para "fazer passar").
        public static readonly IReadOnlyDictionary<string, int> CasosEsperadosPorRegra = new Dictionary<string, int>
        {
            ["a-potencia-exata"] = 1,
            ["3-prazo-medio-recebimento-unificado"] = 3,
            ["b-taxa-zero-limite"] = 18,
            ["c-excecao-generica-vira-argument-exception"] = 123,
            ["c-resultado-silencioso-vira-excecao"] = 101,
        };

        public static readonly IReadOnlyList<Divergencia> Aprovadas = new[]
        {
            new Divergencia(
                Id: "a-potencia-exata",
                Decisao: "4(a)",
                Motivo: "Potência com expoente inteiro calculada em decimal, sem Math.Pow; o 1.3.1 tinha ~15 dígitos significativos.",
                Prova: "Precisao/PotenciaExataTests e Precisao/MatematicaDecimalTests (referência racional exata em BigInteger)",
                Aceita: c => c.ViaDouble
                             && MetodosComPotenciaExata.Contains(c.Metodo)
                             && c.ResultadoOriginal is decimal original
                             && c.ResultadoAtual is decimal atual
                             && Math.Abs(atual - original) <= DiferencaMaximaPotenciaExata * Math.Max(Math.Abs(original), Math.Abs(atual))),

            new Divergencia(
                Id: "3-prazo-medio-recebimento-unificado",
                Decisao: "3",
                Motivo: "CalcAverageCollectionPeriod(CR, vendas) e CalcReceivablesConversionPeriod passam a usar o mesmo núcleo, CR · 365 / vendas, com um só arredondamento; muda só a última casa.",
                Prova: "Precisao/UnificacaoDuplicadosTests (referência racional exata, 28 dígitos)",
                Aceita: c => PrazoMedioRecebimento.Contains(c.Metodo)
                             && (c.Argumentos.ContainsKey("annualCreditSales") || c.Argumentos.ContainsKey("netSales"))
                             && c.ResultadoOriginal is decimal original
                             && c.ResultadoAtual is decimal atual
                             && Math.Abs(atual - original) <= DiferencaMaximaUltimaCasa * Math.Max(Math.Abs(original), Math.Abs(atual))),

            new Divergencia(
                Id: "b-taxa-zero-limite",
                Decisao: "4(b)",
                Motivo: "Com taxa zero, as séries uniformes deixam de lançar DivideByZeroException e devolvem o limite quando i -> 0, como o Excel.",
                Prova: "Mudancas/TaxaZeroTests (equação do Excel para taxa 0 e continuidade); aqui, o valor novo precisa estar a menos de 0,01% da própria fórmula com taxa 1e-8",
                Aceita: ContinuoNaTaxaZero),

            new Divergencia(
                Id: "c-excecao-generica-vira-argument-exception",
                Decisao: "4(c)",
                Motivo: "Entradas inválidas que davam DivideByZeroException, OverflowException, NullReferenceException ou InvalidCastException passam a lançar ArgumentException (ou derivada) com mensagem em pt-BR e o nome do parâmetro.",
                Prova: "Mudancas/ValidacaoTests; nenhum resultado válido se perde, porque o 1.3.1 já lançava exceção",
                Aceita: ViraArgumentException),

            new Divergencia(
                Id: "c-resultado-silencioso-vira-excecao",
                Decisao: "4(c)",
                Motivo: "Entradas fora do domínio da fórmula (taxa composta ≤ −100%, prazo negativo, perpetuidade que não converge, taxa ≤ 0 onde precisa ser positiva, coleção vazia) davam um número sem sentido em silêncio; agora lançam exceção.",
                Prova: "Mudancas/ValidacaoTests; aqui, o valor apontado pela exceção precisa ser um argumento do caso e violar a condição da mensagem",
                Aceita: ValorViraExcecaoJustificada),
        };
    }
}
