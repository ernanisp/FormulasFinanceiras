using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Crédito e indicadores bancários: parcelas, tabelas Price e SAC, saldo devedor, LTV e comprometimento de renda.
/// </summary>
/// <remarks>
/// Valores em moeda, taxas em fração (0,01 = 1%) na mesma unidade de tempo dos períodos (por exemplo,
/// taxa mensal para parcelas mensais). As parcelas são de fim de período (postecipadas), salvo onde
/// dito o contrário. Os encargos regulatórios (CET, IOF, boleto em atraso e antecipação de
/// recebíveis) estão no mesmo tipo, em <c>Bancario.Regulatorio.cs</c>.
/// </remarks>
public static partial class Bancario
{
    /// <summary>Número máximo de parcelas das tabelas Price e SAC: 1.500.000.000.</summary>
    /// <remarks>Acima disso o cronograma não cabe na memória; o limite evita um <see cref="OutOfMemoryException"/> opaco.</remarks>
    public const int MaximoDeParcelas = 1_500_000_000;

    #region Parcelas e tabelas de amortização

    /// <summary>Calcula a parcela fixa de um financiamento pela tabela Price.</summary>
    /// <remarks>
    /// Parcela = PV × i / (1 − (1 + i)^−n). Parcelas iguais de fim de período; com taxa zero,
    /// Parcela = PV / n. É a fórmula do <c>PGTO</c> do Excel: aceita um valor financiado de qualquer
    /// sinal (a parcela sai com o mesmo sinal) e um número de parcelas fracionário. Já a
    /// <see cref="TabelaPrice"/> e a <see cref="TabelaSAC"/> rejeitam valor financiado menor ou igual a
    /// zero, porque um cronograma sem principal positivo não faz sentido.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado (PV), em moeda; aceita qualquer sinal.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas (n), na mesma unidade de tempo da taxa; precisa ser maior que zero.</param>
    /// <returns>O valor de cada parcela, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou <paramref name="numeroParcelas"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // taxa zero: 1200 / 4
    /// decimal parcela = Bancario.ParcelaPrice(1200m, 0m, 4m); // 300
    /// </code>
    /// </example>
    public static decimal ParcelaPrice(decimal valorFinanciado, decimal taxaPorPeriodo, decimal numeroParcelas)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroParcelas);
        return MatematicaFinanceira.PagamentoPorValorPresente(valorFinanciado, taxaPorPeriodo, numeroParcelas);
    }

    /// <summary>Gera o cronograma de um financiamento pela tabela Price (parcelas iguais, juros sobre o saldo).</summary>
    /// <remarks>
    /// Convenção adotada, na ordem: juros = arredondar(saldo × i); parcela fixa = arredondar(PMT), com
    /// PMT = PV × i / (1 − (1 + i)^−n); amortização = parcela − juros. A última parcela quita o saldo
    /// restante, o que absorve a diferença de centavos do arredondamento: com uma política que arredonda,
    /// a última parcela pode diferir da parcela fixa. Parcelas de fim de período.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado, em moeda; precisa ser maior que zero.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas, na mesma unidade de tempo da taxa; precisa ser maior que zero e no máximo <see cref="MaximoDeParcelas"/>.</param>
    /// <param name="politica">Política de arredondamento dos valores do cronograma; o padrão (<c>default</c>) não arredonda.</param>
    /// <returns>Uma linha por parcela, de 1 a <paramref name="numeroParcelas"/>, com parcela, juros, amortização e saldo devedor em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="valorFinanciado"/> é menor ou igual a zero, <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), <paramref name="numeroParcelas"/> é menor ou igual a zero, ou maior que <see cref="MaximoDeParcelas"/>.</exception>
    /// <exception cref="System.OverflowException">Um valor do cronograma não cabe em <see cref="decimal"/>.</exception>
    /// <example>
    /// <code>
    /// var centavos = PoliticaArredondamento.Arredondar(2, MidpointRounding.AwayFromZero);
    /// var tabela = Bancario.TabelaPrice(10000m, 0.01m, 12, centavos);
    /// // tabela[0]: Parcela 888,49, Juros 100,00, Amortizacao 788,49; saldo final 0
    /// </code>
    /// </example>
    public static IReadOnlyList<LinhaAmortizacao> TabelaPrice(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, PoliticaArredondamento politica = default)
    {
        try
        {
            Validar.MaiorQueZero(valorFinanciado);
            Validar.NaoMaiorQue(numeroParcelas, MaximoDeParcelas);
            var parcelaFixa = politica.Aplicar(ParcelaPrice(valorFinanciado, taxaPorPeriodo, numeroParcelas));
            var linhas = new List<LinhaAmortizacao>(numeroParcelas);
            var saldo = valorFinanciado;
            for (var k = 1; k <= numeroParcelas; k++)
            {
                var juros = politica.Aplicar(saldo * taxaPorPeriodo);
                // Com arredondamento grosseiro a amortização arredondada pode passar do que resta: o saldo para em zero.
                var amortizacao = k == numeroParcelas ? saldo : Math.Min(parcelaFixa - juros, saldo);
                saldo -= amortizacao;
                linhas.Add(new LinhaAmortizacao(k, juros + amortizacao, juros, amortizacao, saldo));
            }
            return linhas;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Gera o cronograma de um financiamento pelo SAC (amortização constante, parcelas decrescentes).</summary>
    /// <remarks>
    /// Amortização = arredondar(PV / n); juros = arredondar(saldo × i); parcela = amortização + juros.
    /// A última parcela amortiza o saldo restante, o que absorve a diferença de centavos. Parcelas de
    /// fim de período.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado, em moeda; precisa ser maior que zero.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas, na mesma unidade de tempo da taxa; precisa ser maior que zero e no máximo <see cref="MaximoDeParcelas"/>.</param>
    /// <param name="politica">Política de arredondamento dos valores do cronograma; o padrão (<c>default</c>) não arredonda.</param>
    /// <returns>Uma linha por parcela, de 1 a <paramref name="numeroParcelas"/>, com parcela, juros, amortização e saldo devedor em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="valorFinanciado"/> é menor ou igual a zero, <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), <paramref name="numeroParcelas"/> é menor ou igual a zero, ou maior que <see cref="MaximoDeParcelas"/>.</exception>
    /// <exception cref="System.OverflowException">Um valor do cronograma não cabe em <see cref="decimal"/>.</exception>
    /// <example>
    /// <code>
    /// var tabela = Bancario.TabelaSAC(1200m, 0.01m, 4);
    /// // Parcela: 312, 309, 306, 303 | Juros: 12, 9, 6, 3 | Amortizacao: 300 em todas
    /// </code>
    /// </example>
    public static IReadOnlyList<LinhaAmortizacao> TabelaSAC(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, PoliticaArredondamento politica = default)
    {
        try
        {
            Validar.MaiorQueZero(valorFinanciado);
            Validar.TaxaComposta(taxaPorPeriodo);
            Validar.MaiorQueZero(numeroParcelas);
            Validar.NaoMaiorQue(numeroParcelas, MaximoDeParcelas);
            var amortizacaoConstante = politica.Aplicar(valorFinanciado / numeroParcelas);
            var linhas = new List<LinhaAmortizacao>(numeroParcelas);
            var saldo = valorFinanciado;
            for (var k = 1; k <= numeroParcelas; k++)
            {
                var juros = politica.Aplicar(saldo * taxaPorPeriodo);
                var amortizacao = k == numeroParcelas ? saldo : Math.Min(amortizacaoConstante, saldo);
                saldo -= amortizacao;
                linhas.Add(new LinhaAmortizacao(k, juros + amortizacao, juros, amortizacao, saldo));
            }
            return linhas;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula a parcela de um financiamento com pagamento de balão no fim do prazo.</summary>
    /// <remarks>
    /// Parcela = (PV − Balão / (1 + i)^n) × i / (1 − (1 + i)^−n). Parcelas iguais de fim de período e
    /// balão pago no fim do período n, além da última parcela (equivale ao Excel
    /// <c>PGTO(i; n; −PV; Balão)</c>). Com taxa zero, Parcela = (PV − Balão) / n.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado (PV), em moeda.</param>
    /// <param name="valorBalao">Valor do balão, em moeda, pago no fim do período n.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas (n), na mesma unidade de tempo da taxa; precisa ser maior que zero.</param>
    /// <returns>O valor de cada parcela, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou <paramref name="numeroParcelas"/> é menor ou igual a zero.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    /// <example>
    /// <code>
    /// // taxa zero: (1000 − 200) / 4
    /// decimal parcela = Bancario.ParcelaComBalao(1000m, 200m, 0m, 4m); // 200
    /// </code>
    /// </example>
    public static decimal ParcelaComBalao(decimal valorFinanciado, decimal valorBalao, decimal taxaPorPeriodo, decimal numeroParcelas)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroParcelas);

        // Limite quando i → 0 (Excel: PGTO(0; n; −VP; VF) = (VP − VF)/n).
        if (taxaPorPeriodo == 0)
            return (valorFinanciado - valorBalao) / numeroParcelas;

        var valorPresenteParcelas = valorFinanciado - MatematicaDecimal.DividirPorFator(valorBalao, MatematicaDecimal.Potencia(1 + taxaPorPeriodo, numeroParcelas));
        var fatorParcela = taxaPorPeriodo / (1 - MatematicaDecimal.Potencia(1 + taxaPorPeriodo, -numeroParcelas));
        return valorPresenteParcelas * fatorParcela;
    }

    /// <summary>Calcula o saldo devedor de um financiamento depois de pagas algumas parcelas.</summary>
    /// <remarks>
    /// Saldo = PV × (1 + i)^k − Parcela × ((1 + i)^k − 1) / i. Parcelas de fim de período; com taxa
    /// zero, Saldo = PV − Parcela × k (equivale ao Excel <c>VF</c>). O resultado não é limitado a zero:
    /// pagar mais que o necessário gera saldo negativo.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado (PV), em moeda.</param>
    /// <param name="parcela">Valor de cada parcela paga, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="parcelasPagas">Número de parcelas já pagas (k), na mesma unidade de tempo da taxa; não pode ser negativo.</param>
    /// <returns>O saldo devedor depois de <paramref name="parcelasPagas"/> parcelas, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou <paramref name="parcelasPagas"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // taxa zero: 1200 − 300 × 1
    /// decimal saldo = Bancario.SaldoDevedor(1200m, 300m, 0m, 1m); // 900
    /// </code>
    /// </example>
    public static decimal SaldoDevedor(decimal valorFinanciado, decimal parcela, decimal taxaPorPeriodo, decimal parcelasPagas)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(parcelasPagas);

        // Limite quando i → 0 (Excel: VF(0; k; PGTO; −VP) = VP − PGTO·k).
        if (taxaPorPeriodo == 0)
            return valorFinanciado - parcela * parcelasPagas;

        var fator = MatematicaDecimal.Potencia(1 + taxaPorPeriodo, parcelasPagas);
        return valorFinanciado * fator - parcela * ((fator - 1) / taxaPorPeriodo);
    }

    /// <summary>Calcula os juros contidos numa parcela da tabela Price.</summary>
    /// <remarks>
    /// Juros da parcela k = saldo devedor depois de k − 1 parcelas × i, com a parcela de
    /// <see cref="ParcelaPrice"/> e o saldo de <see cref="SaldoDevedor"/>. Sem arredondamento: para o
    /// cronograma em centavos, use <see cref="TabelaPrice"/>. Equivale à função IPGTO do Excel com valor
    /// futuro zero e tipo 0, mas com sinal positivo.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado (PV), em moeda; precisa ser maior que zero.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas (n); precisa ser maior que zero.</param>
    /// <param name="parcela">Número da parcela, de 1 a <paramref name="numeroParcelas"/>.</param>
    /// <returns>Os juros da parcela, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorFinanciado"/> ou <paramref name="numeroParcelas"/> é menor ou igual a zero,
    /// <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou <paramref name="parcela"/> está
    /// fora de 1 a <paramref name="numeroParcelas"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// // Exemplo da função IPGTO do Excel: 8.000 a 10% ao ano em 3 parcelas anuais, juros da 3ª
    /// var juros = Math.Round(Bancario.JurosDaParcela(8000m, 0.10m, 3, 3), 2); // 292,45
    /// </code>
    /// </example>
    public static decimal JurosDaParcela(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcela)
    {
        ValidarIntervaloDeParcelas(valorFinanciado, taxaPorPeriodo, numeroParcelas, parcela, parcela);
        var prestacao = ParcelaPrice(valorFinanciado, taxaPorPeriodo, numeroParcelas);
        return SaldoDevedor(valorFinanciado, prestacao, taxaPorPeriodo, parcela - 1) * taxaPorPeriodo;
    }

    /// <summary>Calcula a amortização contida numa parcela da tabela Price.</summary>
    /// <remarks>
    /// Amortização da parcela k = parcela − juros da parcela k (<see cref="JurosDaParcela"/>). Sem
    /// arredondamento. Equivale à função PPGTO do Excel com valor futuro zero e tipo 0, mas com sinal
    /// positivo.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado (PV), em moeda; precisa ser maior que zero.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas (n); precisa ser maior que zero.</param>
    /// <param name="parcela">Número da parcela, de 1 a <paramref name="numeroParcelas"/>.</param>
    /// <returns>A amortização da parcela, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorFinanciado"/> ou <paramref name="numeroParcelas"/> é menor ou igual a zero,
    /// <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou <paramref name="parcela"/> está
    /// fora de 1 a <paramref name="numeroParcelas"/>.
    /// </exception>
    /// <example>
    /// <code>
    /// // Exemplo da função PPGTO do Excel: 200.000 a 8% ao ano em 10 parcelas anuais, amortização da 10ª
    /// var amortizacao = Math.Round(Bancario.AmortizacaoDaParcela(200000m, 0.08m, 10, 10), 2); // 27598,05
    /// </code>
    /// </example>
    public static decimal AmortizacaoDaParcela(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcela) =>
        ParcelaPrice(valorFinanciado, taxaPorPeriodo, numeroParcelas) - JurosDaParcela(valorFinanciado, taxaPorPeriodo, numeroParcelas, parcela);

    /// <summary>Soma os juros das parcelas de um intervalo da tabela Price.</summary>
    /// <remarks>
    /// Juros acumulados = parcela × (final − inicial + 1) − amortização acumulada
    /// (<see cref="AmortizacaoAcumulada"/>). Sem arredondamento. Serve, por exemplo, para os juros pagos
    /// num ano. Equivale à função PGTOJURACUM do Excel com tipo 0, mas com sinal positivo.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado (PV), em moeda; precisa ser maior que zero.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas (n); precisa ser maior que zero.</param>
    /// <param name="parcelaInicial">Primeira parcela do intervalo, de 1 a <paramref name="numeroParcelas"/>.</param>
    /// <param name="parcelaFinal">Última parcela do intervalo, de <paramref name="parcelaInicial"/> a <paramref name="numeroParcelas"/>.</param>
    /// <returns>A soma dos juros das parcelas do intervalo, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorFinanciado"/> ou <paramref name="numeroParcelas"/> é menor ou igual a zero,
    /// <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou as parcelas estão fora de 1 a
    /// <paramref name="numeroParcelas"/>.
    /// </exception>
    /// <exception cref="System.ArgumentException"><paramref name="parcelaInicial"/> é maior que <paramref name="parcelaFinal"/> (parâmetro <c>parcelaFinal</c>).</exception>
    /// <example>
    /// <code>
    /// // Exemplo da função PGTOJURACUM do Excel: 125.000 a 9% ao ano em 360 meses, juros do 2º ano
    /// var juros = Math.Round(Bancario.JurosAcumulados(125000m, 0.09m / 12, 360, 13, 24), 5); // 11135,23213
    /// </code>
    /// </example>
    public static decimal JurosAcumulados(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcelaInicial, int parcelaFinal)
    {
        var amortizacao = AmortizacaoAcumulada(valorFinanciado, taxaPorPeriodo, numeroParcelas, parcelaInicial, parcelaFinal);
        var prestacao = ParcelaPrice(valorFinanciado, taxaPorPeriodo, numeroParcelas);
        return prestacao * (parcelaFinal - parcelaInicial + 1) - amortizacao;
    }

    /// <summary>Soma as amortizações das parcelas de um intervalo da tabela Price.</summary>
    /// <remarks>
    /// Amortização acumulada = saldo devedor depois de inicial − 1 parcelas − saldo devedor depois de
    /// final parcelas (<see cref="SaldoDevedor"/>). Sem arredondamento. Equivale à função PGTOCAPACUM do
    /// Excel com tipo 0, mas com sinal positivo.
    /// </remarks>
    /// <param name="valorFinanciado">Valor financiado (PV), em moeda; precisa ser maior que zero.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1.</param>
    /// <param name="numeroParcelas">Número de parcelas (n); precisa ser maior que zero.</param>
    /// <param name="parcelaInicial">Primeira parcela do intervalo, de 1 a <paramref name="numeroParcelas"/>.</param>
    /// <param name="parcelaFinal">Última parcela do intervalo, de <paramref name="parcelaInicial"/> a <paramref name="numeroParcelas"/>.</param>
    /// <returns>A soma das amortizações das parcelas do intervalo, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="valorFinanciado"/> ou <paramref name="numeroParcelas"/> é menor ou igual a zero,
    /// <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou as parcelas estão fora de 1 a
    /// <paramref name="numeroParcelas"/>.
    /// </exception>
    /// <exception cref="System.ArgumentException"><paramref name="parcelaInicial"/> é maior que <paramref name="parcelaFinal"/> (parâmetro <c>parcelaFinal</c>).</exception>
    /// <example>
    /// <code>
    /// // Exemplo da função PGTOCAPACUM do Excel: 125.000 a 9% ao ano em 360 meses, amortização do 2º ano
    /// var amortizacao = Math.Round(Bancario.AmortizacaoAcumulada(125000m, 0.09m / 12, 360, 13, 24), 7); // 934,1071234
    /// </code>
    /// </example>
    public static decimal AmortizacaoAcumulada(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcelaInicial, int parcelaFinal)
    {
        ValidarIntervaloDeParcelas(valorFinanciado, taxaPorPeriodo, numeroParcelas, parcelaInicial, parcelaFinal);
        var prestacao = ParcelaPrice(valorFinanciado, taxaPorPeriodo, numeroParcelas);
        return SaldoDevedor(valorFinanciado, prestacao, taxaPorPeriodo, parcelaInicial - 1)
            - SaldoDevedor(valorFinanciado, prestacao, taxaPorPeriodo, parcelaFinal);
    }

    private static void ValidarIntervaloDeParcelas(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcelaInicial, int parcelaFinal,
        [CallerArgumentExpression(nameof(parcelaInicial))] string nomeInicial = "",
        [CallerArgumentExpression(nameof(parcelaFinal))] string nomeFinal = "")
    {
        Validar.MaiorQueZero(valorFinanciado);
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroParcelas);
        if (parcelaInicial < 1 || parcelaInicial > numeroParcelas)
            throw new ArgumentOutOfRangeException(nomeInicial, parcelaInicial, $"A '{nomeInicial}' precisa estar entre 1 e '{nameof(numeroParcelas)}'.");
        if (parcelaFinal < 1 || parcelaFinal > numeroParcelas)
            throw new ArgumentOutOfRangeException(nomeFinal, parcelaFinal, $"A '{nomeFinal}' precisa estar entre 1 e '{nameof(numeroParcelas)}'.");
        Validar.Argumento(parcelaInicial <= parcelaFinal, nomeFinal, $"A '{nomeInicial}' não pode ser maior que a '{nomeFinal}'.");
    }

    #endregion

    #region Indicadores bancários

    /// <summary>Calcula o comprometimento de renda: a fatia da renda bruta mensal tomada pelas parcelas.</summary>
    /// <remarks>Comprometimento = Parcelas mensais / Renda bruta mensal.</remarks>
    /// <param name="parcelasMensais">Soma das parcelas mensais de crédito, em moeda.</param>
    /// <param name="rendaBrutaMensal">Renda bruta mensal, em moeda; não pode ser zero.</param>
    /// <returns>O comprometimento, em fração da renda (0,3 = 30%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="rendaBrutaMensal"/> é zero.</exception>
    /// <example>
    /// <code>
    /// decimal comprometimento = Bancario.ComprometimentoDeRenda(1500m, 5000m); // 0,3
    /// </code>
    /// </example>
    public static decimal ComprometimentoDeRenda(decimal parcelasMensais, decimal rendaBrutaMensal)
    {
        Validar.DiferenteDeZero(rendaBrutaMensal);
        return parcelasMensais / rendaBrutaMensal;
    }

    /// <summary>Calcula o índice de empréstimos sobre depósitos (loan-to-deposit) de uma instituição.</summary>
    /// <remarks>Índice = Empréstimos / Depósitos.</remarks>
    /// <param name="emprestimos">Saldo da carteira de empréstimos, em moeda.</param>
    /// <param name="depositos">Saldo de depósitos, em moeda; não pode ser zero.</param>
    /// <returns>O índice, em fração (0,8 = 80%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="depositos"/> é zero.</exception>
    /// <example>
    /// <code>
    /// decimal indice = Bancario.EmprestimosSobreDepositos(800m, 1000m); // 0,8
    /// </code>
    /// </example>
    public static decimal EmprestimosSobreDepositos(decimal emprestimos, decimal depositos)
    {
        Validar.DiferenteDeZero(depositos);
        return emprestimos / depositos;
    }

    /// <summary>Calcula o LTV (loan-to-value): a razão entre o valor financiado e o valor da garantia.</summary>
    /// <remarks>LTV = Valor financiado / Valor da garantia.</remarks>
    /// <param name="valorFinanciado">Valor financiado, em moeda.</param>
    /// <param name="valorGarantia">Valor da garantia (por exemplo, o imóvel), em moeda; não pode ser zero.</param>
    /// <returns>O LTV, em fração (0,8 = 80%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="valorGarantia"/> é zero.</exception>
    /// <example>
    /// <code>
    /// decimal ltv = Bancario.LTV(80000m, 100000m); // 0,8
    /// </code>
    /// </example>
    public static decimal LTV(decimal valorFinanciado, decimal valorGarantia)
    {
        Validar.DiferenteDeZero(valorGarantia);
        return valorFinanciado / valorGarantia;
    }

    /// <summary>Calcula o índice de eficiência: despesas não financeiras em relação às receitas.</summary>
    /// <remarks>Índice = Despesas não financeiras / Receitas. Quanto menor, menos despesa por unidade de receita.</remarks>
    /// <param name="despesasNaoFinanceiras">Despesas não financeiras, em moeda.</param>
    /// <param name="receitas">Receitas do mesmo período, em moeda; não pode ser zero.</param>
    /// <returns>O índice de eficiência, em fração (0,6 = 60%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="receitas"/> é zero.</exception>
    /// <example>
    /// <code>
    /// decimal indice = Bancario.IndiceEficiencia(600m, 1000m); // 0,6
    /// </code>
    /// </example>
    public static decimal IndiceEficiencia(decimal despesasNaoFinanceiras, decimal receitas)
    {
        Validar.DiferenteDeZero(receitas);
        return despesasNaoFinanceiras / receitas;
    }

    /// <summary>Calcula o RAROC (retorno ajustado ao risco sobre o capital).</summary>
    /// <remarks>RAROC = Retorno esperado / Capital econômico.</remarks>
    /// <param name="retornoEsperado">Retorno esperado, em moeda.</param>
    /// <param name="capitalEconomico">Capital econômico alocado, em moeda; não pode ser zero.</param>
    /// <returns>O RAROC, em fração (0,25 = 25%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="capitalEconomico"/> é zero.</exception>
    /// <example>
    /// <code>
    /// decimal raroc = Bancario.RAROC(50m, 200m); // 0,25
    /// </code>
    /// </example>
    public static decimal RAROC(decimal retornoEsperado, decimal capitalEconomico)
    {
        Validar.DiferenteDeZero(capitalEconomico);
        return retornoEsperado / capitalEconomico;
    }

    #endregion
}
