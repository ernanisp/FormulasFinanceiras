using System;
using System.Collections.Generic;
using System.Linq;
using FormulasFinanceiras.Compatibilidade;
using UnitTest_FinancialFormulas.Referencia;
using Xunit;

namespace UnitTest_FinancialFormulas.Precisao
{
    // Decisão 3 do docs/interno/analise.md: um núcleo por fórmula. O prazo médio de recebimento tinha
    // duas implementações com arredondamentos diferentes:
    //   FinancialFormulas.CalcAverageCollectionPeriod(CR, vendas) = CR / (vendas / 365)
    //   FinancialFormulas.CalcReceivablesConversionPeriod(CR, vendas) = (CR / vendas) · 365
    // Cada uma arredonda duas vezes e erra a última casa em algum caso. O núcleo único usa
    // CR · 365 / vendas, com um só arredondamento.
    //
    // Fonte do valor correto: CR · 365 / vendas em aritmética racional exata. Exigimos 28 dígitos
    // significativos, o que só um resultado corretamente arredondado garante.
    public class UnificacaoDuplicadosTests
    {
        private const int DigitosExigidos = 28;

        public static TheoryData<string, string, string> Casos()
        {
            var dados = new TheoryData<string, string, string>();
            var entradas = new[] { ("1000", "1"), ("1000", "250000.55"), ("1000", "-500"), ("1000", "400"), ("123456.78", "987654.32") };
            foreach (var metodo in new[] { "CalcAverageCollectionPeriod", "CalcReceivablesConversionPeriod" })
                foreach (var (cr, vendas) in entradas)
                    dados.Add(metodo, cr, vendas);
            return dados;
        }

        [Theory]
        [MemberData(nameof(Casos))]
        public void PrazoMedioRecebimento_ArredondaUmaVezSo(string metodo, string contasReceber, string vendas)
        {
            var cr = decimal.Parse(contasReceber, System.Globalization.CultureInfo.InvariantCulture);
            var v = decimal.Parse(vendas, System.Globalization.CultureInfo.InvariantCulture);
            var obtido = metodo == "CalcAverageCollectionPeriod"
                ? FinancialFormulas.CalcAverageCollectionPeriod(cr, v)
                : FinancialFormulas.CalcReceivablesConversionPeriod(cr, v);
            var exato = (Racional)cr * 365 / v;
            Assert.True(exato.Aproxima(obtido, DigitosExigidos), $"{metodo}({contasReceber}; {vendas}): obtido {obtido}, exato {exato}");
        }
    }
}
