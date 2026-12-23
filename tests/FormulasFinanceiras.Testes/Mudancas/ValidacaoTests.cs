using System;
using System.Collections.Generic;
using FormulasFinanceiras;
using FormulasFinanceiras.Compatibilidade;
using Xunit;

namespace UnitTest_FinancialFormulas.Mudancas
{
    // Mudança de resultado (c), decisão 4 do docs/interno/analise.md: entradas que davam resultado errado
    // em silêncio, ou uma exceção genérica (DivideByZeroException, OverflowException,
    // NullReferenceException, InvalidCastException), passam a lançar ArgumentException (ou
    // derivada) com mensagem em pt-BR e o nome do parâmetro.
    //
    // O valor antigo de cada caso está no comentário; a fonte da regra é a própria definição da
    // fórmula (ex.: uma taxa composta de −150% faz 1 + i < 0, e (1 + i)^n deixa de ter sentido).
    // As regras completas estão em docs/mudancas-de-resultado.md.
    public class ValidacaoTests
    {
        private static T Lanca<T>(Func<decimal> chamada, string parametro, string trechoMensagem) where T : ArgumentException
        {
            var erro = Assert.Throws<T>(() => chamada());
            Assert.Equal(parametro, erro.ParamName);
            Assert.Contains(trechoMensagem, erro.Message);
            return erro;
        }

        // ---- Divisor zero: antes DivideByZeroException -----------------------------------

        [Fact]
        public void DivisorZero_LancaArgumentOutOfRange()
        {
            // O nome antigo (currentAssets, currentLiabilities) delega para o núcleo, e a exceção aponta o
            // parâmetro do núcleo (passivoCirculante), que não existe na assinatura chamada. O teste fixa os
            // dois lados: o núcleo, que é a API recomendada, e o nome antigo, que mantém esse comportamento.
            Lanca<ArgumentOutOfRangeException>(() => IndicadoresFinanceiros.IndiceLiquidezCorrente(1, 0), "passivoCirculante", "não pode ser zero");
            Lanca<ArgumentOutOfRangeException>(() => CorporateFormulas.CalcCurrentRatio(1, 0), "passivoCirculante", "não pode ser zero");
            Lanca<ArgumentOutOfRangeException>(() => FinancialFormulas.CalcReturnOnEquity(100, 0), "patrimonioLiquido", "não pode ser zero");
            Lanca<ArgumentOutOfRangeException>(() => BankingFormulas.CalcAnnualPercentageYield(0.12m, 0), "capitalizacoesPorPeriodo", "maior que zero");
        }

        [Fact]
        public void DenominadorComposto_Zero_LancaArgumentException()
        {
            // 1 − alíquota = 0 (antes DivideByZeroException).
            Lanca<ArgumentOutOfRangeException>(() => StocksBondsFormulas.CalcTaxEquivalentYield(0.05m, 1), "aliquotaIR", "menor que 100%");
        }

        // ---- Taxa composta ≤ −100% -------------------------------------------------------

        [Fact]
        public void TaxaMenorOuIgualAMenos100_LancaArgumentOutOfRange()
        {
            // Antes: 25,00 em silêncio, porque (1 − 1,5)^2 = 0,25.
            Lanca<ArgumentOutOfRangeException>(() => GeneralFinanceFormulas.CalcFutureValue(100, -1.5m, 2), "taxaPorPeriodo", "maior que −100%");
            // Antes: OverflowException (divisão de 1 por 0^n em double).
            Lanca<ArgumentOutOfRangeException>(() => BankingFormulas.CalcLoanPayment(1000, -1, 10), "taxaPorPeriodo", "maior que −100%");
            // Antes: DivideByZeroException (1 + inflação = 0).
            Lanca<ArgumentOutOfRangeException>(() => FinancialMarketsFormulas.CalcRealRateOfReturn(0.1m, -1), "taxaInflacao", "maior que −100%");
        }

        // ---- Prazo e número de períodos --------------------------------------------------

        [Fact]
        public void NumeroPeriodosNegativo_LancaArgumentOutOfRange()
        {
            // Antes: −95,58 em silêncio (parcela negativa).
            Lanca<ArgumentOutOfRangeException>(() => BankingFormulas.CalcLoanPayment(1000, 0.01m, -10), "numeroParcelas", "maior que zero");
            // Antes: −200 em silêncio (juros negativos).
            Lanca<ArgumentOutOfRangeException>(() => BankingFormulas.CalcSimpleInterest(1000, 0.1m, -2), "numeroPeriodos", "não pode ser negativo");
            // Antes: 1480,24 em silêncio (VF com prazo negativo vira desconto).
            Lanca<ArgumentOutOfRangeException>(() => GeneralFinanceFormulas.CalcPresentValue(1000, 0.04m, -10), "numeroPeriodos", "não pode ser negativo");
        }

        // ---- Perpetuidades ---------------------------------------------------------------

        [Fact]
        public void PerpetuidadeCrescenteComCrescimentoMaiorQueATaxa_LancaArgumentOutOfRange()
        {
            // Antes: −5000 em silêncio (valor presente negativo).
            Lanca<ArgumentOutOfRangeException>(() => GeneralFinanceFormulas.CalcPresentValueOfGrowingPerpetuity(100, 0.05m, 0.07m), "taxaDesconto", "maior que a taxa de crescimento");
            Lanca<ArgumentOutOfRangeException>(() => StocksBondsFormulas.CalcStockPresentValueWithConstantGrowth(100, 0.05m, 0.05m), "taxaRetornoExigida", "maior que a taxa de crescimento");
        }

        [Fact]
        public void PerpetuidadeComTaxaNaoPositiva_LancaArgumentOutOfRange()
        {
            // Antes: −5000 em silêncio.
            Lanca<ArgumentOutOfRangeException>(() => GeneralFinanceFormulas.CalcPresentValueOfPerpetuity(100, -0.02m), "taxaDesconto", "maior que zero");
        }

        // ---- Coleções --------------------------------------------------------------------

        [Fact]
        public void ColecaoNula_LancaArgumentNull()
        {
            // Antes: NullReferenceException.
            var erro = Assert.Throws<ArgumentNullException>(() => CorporateFormulas.CalcNetPresentValue(1000, null, 0.1m));
            Assert.Equal("cashFlows", erro.ParamName);
        }

        [Fact]
        public void ColecaoComElementoNaoDecimal_LancaArgumentException()
        {
            // Antes: InvalidCastException.
            var erro = Assert.Throws<ArgumentException>(() => CorporateFormulas.CalcNetPresentValue(1000, new[] { 50, 60 }, 0.1m));
            Assert.Equal("cashFlows", erro.ParamName);
            Assert.Contains("decimal", erro.Message);
        }

        [Fact]
        public void MediaGeometricaVazia_LancaArgumentException()
        {
            // Antes: 0 em silêncio.
            Lanca<ArgumentException>(() => StocksBondsFormulas.CalcGeometricMeanReturn(Array.Empty<decimal>()), "retornosPorPeriodo", "vazia");
        }

        [Fact]
        public void RetornoAbaixoDeMenos100_LancaArgumentOutOfRange()
        {
            // Antes: OverflowException (raiz de número negativo).
            Lanca<ArgumentOutOfRangeException>(() => StocksBondsFormulas.CalcGeometricMeanReturn(new[] { -0.5m, -0.9m, 0.2m, -2m }), "retornosPorPeriodo", "−100%");
            // Antes: −1,5 em silêncio.
            Lanca<ArgumentOutOfRangeException>(() => StocksBondsFormulas.CalcHoldingPeriodReturn(new[] { -1.5m }), "retornosPorPeriodo", "−100%");
        }

        // ---- Logaritmo sem solução -------------------------------------------------------

        [Fact]
        public void PaybackQueNuncaFecha_LancaArgumentException()
        {
            // Antes: OverflowException ("Value was either too large or too small for a Decimal").
            Lanca<ArgumentException>(() => CorporateFormulas.CalcDiscountedPaybackPeriod(4000, 0.04m, 160), "fluxoPorPeriodo", "nunca se paga");
        }

        [Fact]
        public void SerieQueNaoQuitaOValorPresente_LancaArgumentException()
        {
            // 10000 · 10% = 1000 de juros por período contra pagamento de 500. Antes: OverflowException.
            Lanca<ArgumentException>(() => GeneralFinanceFormulas.CalcNumberOfPeriodsForPresentValueOfAnnuity(10_000, 0.1m, 500), "pagamento", "juros");
        }

        [Fact]
        public void TempoDeDuplicacaoComTaxaNaoPositiva_LancaArgumentOutOfRange()
        {
            // Antes: −34,31 em silêncio.
            Lanca<ArgumentOutOfRangeException>(() => GeneralFinanceFormulas.CalcDoublingTime(-0.02m), "taxaPorPeriodo", "maior que zero");
            // Antes: −36 em silêncio.
            Lanca<ArgumentOutOfRangeException>(() => GeneralFinanceFormulas.CalcRuleOf72(-0.02m), "taxaPorPeriodo", "maior que zero");
        }

        [Fact]
        public void TaxaZeroCupomComPrecoNegativo_LancaArgumentOutOfRange()
        {
            // Antes: 3 em silêncio, porque (1000 / −500)^2 − 1 = 3.
            Lanca<ArgumentOutOfRangeException>(() => StocksBondsFormulas.CalcZeroCouponBondYield(1000, -500, 0.5m), "preco", "maior que zero");
        }

        // ---- O que continua valendo ------------------------------------------------------

        [Fact]
        public void ValoresContabeisNegativos_ContinuamAceitos()
        {
            Assert.Equal(-400m, FinancialFormulas.CalcEquity(100, 500));
            Assert.Equal(-0.1m, FinancialFormulas.CalcReturnOnEquity(-100, 1000));
            Assert.Equal(-1m, StocksBondsFormulas.CalcHoldingPeriodReturn(new[] { -1m }));
            Assert.Equal(0m, StocksBondsFormulas.CalcHoldingPeriodReturn(Array.Empty<decimal>()));
        }
    }
}
