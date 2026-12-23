using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Juros, valor do dinheiro no tempo, séries de pagamentos, perpetuidades e taxas.
/// </summary>
/// <remarks>
/// Taxas sempre em fração (0,04 = 4%) e na mesma unidade de tempo do número de períodos.
/// Todos os cálculos usam <see cref="decimal"/>. As séries uniformes e antecipadas seguem a
/// convenção das funções PGTO, VF e VP do Excel; com taxa zero devolvem o limite quando a taxa tende a zero.
/// </remarks>
public static class MatematicaFinanceira
{
    private static decimal Fator(decimal taxa, decimal periodos) => MatematicaDecimal.Potencia(1 + taxa, periodos);

    #region Juros simples e compostos

    /// <summary>
    /// Calcula os juros produzidos por um capital no regime de juros simples.
    /// </summary>
    /// <remarks>
    /// J = C × i × n. Os juros incidem sempre sobre o capital inicial, sem capitalização.
    /// </remarks>
    /// <param name="capital">Capital aplicado ou emprestado, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo, em períodos da mesma unidade de tempo da taxa.</param>
    /// <returns>Juros do prazo inteiro, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// var juros = MatematicaFinanceira.JurosSimples(1000m, 0.02m, 3m); // 60
    /// </code>
    /// </example>
    public static decimal JurosSimples(decimal capital, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(numeroPeriodos);
        return capital * taxaPorPeriodo * numeroPeriodos;
    }

    /// <summary>
    /// Calcula a taxa por período de uma operação a juros simples.
    /// </summary>
    /// <remarks>
    /// i = J / (C × n).
    /// </remarks>
    /// <param name="capital">Capital aplicado ou emprestado, em moeda. Não pode ser zero.</param>
    /// <param name="juros">Juros produzidos no prazo inteiro, em moeda.</param>
    /// <param name="numeroPeriodos">Prazo, em períodos. Precisa ser maior que zero.</param>
    /// <returns>Taxa por período, em fração (0,02 = 2%), na unidade de tempo de <paramref name="numeroPeriodos"/>.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="capital"/> é zero ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var taxa = MatematicaFinanceira.TaxaJurosSimples(1000m, 60m, 3m); // 0,02
    /// </code>
    /// </example>
    public static decimal TaxaJurosSimples(decimal capital, decimal juros, decimal numeroPeriodos)
    {
        Validar.DiferenteDeZero(capital);
        Validar.MaiorQueZero(numeroPeriodos);
        return juros / (capital * numeroPeriodos);
    }

    /// <summary>
    /// Calcula o capital que, a juros simples, produz determinado valor de juros.
    /// </summary>
    /// <remarks>
    /// C = J / (i × n).
    /// </remarks>
    /// <param name="juros">Juros produzidos no prazo inteiro, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,02 = 2%). Não pode ser zero.</param>
    /// <param name="numeroPeriodos">Prazo, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero.</param>
    /// <returns>Capital, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é zero ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var capital = MatematicaFinanceira.CapitalJurosSimples(60m, 0.02m, 3m); // 1000
    /// </code>
    /// </example>
    public static decimal CapitalJurosSimples(decimal juros, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.DiferenteDeZero(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroPeriodos);
        return juros / (taxaPorPeriodo * numeroPeriodos);
    }

    /// <summary>
    /// Calcula o prazo necessário para um capital render determinado valor de juros simples.
    /// </summary>
    /// <remarks>
    /// n = J / (i × C).
    /// </remarks>
    /// <param name="capital">Capital aplicado ou emprestado, em moeda. Não pode ser zero.</param>
    /// <param name="juros">Juros desejados no prazo inteiro, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,02 = 2%). Não pode ser zero.</param>
    /// <returns>Prazo, em períodos da mesma unidade de tempo da taxa.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="capital"/> ou <paramref name="taxaPorPeriodo"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var prazo = MatematicaFinanceira.PrazoJurosSimples(1000m, 60m, 0.02m); // 3
    /// </code>
    /// </example>
    public static decimal PrazoJurosSimples(decimal capital, decimal juros, decimal taxaPorPeriodo)
    {
        Validar.DiferenteDeZero(capital);
        Validar.DiferenteDeZero(taxaPorPeriodo);
        return juros / (taxaPorPeriodo * capital);
    }

    /// <summary>
    /// Calcula os juros produzidos por um capital no regime de juros compostos.
    /// </summary>
    /// <remarks>
    /// J = C × ((1 + i)^n − 1). Os juros de cada período são incorporados ao capital (capitalização
    /// ao fim de cada período).
    /// </remarks>
    /// <param name="capital">Capital aplicado ou emprestado, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Prazo, em períodos da mesma unidade de tempo da taxa.</param>
    /// <returns>Juros do prazo inteiro, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var juros = MatematicaFinanceira.JurosCompostos(1000m, 0.1m, 2m); // 210
    /// </code>
    /// </example>
    public static decimal JurosCompostos(decimal capital, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        try
        {
            Validar.TaxaComposta(taxaPorPeriodo);
            Validar.NaoNegativo(numeroPeriodos);
            return capital * (Fator(taxaPorPeriodo, numeroPeriodos) - 1);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    #endregion

    #region Taxas

    /// <summary>
    /// Converte uma taxa nominal, capitalizada várias vezes no período, em taxa efetiva do período.
    /// </summary>
    /// <remarks>
    /// i_ef = (1 + i_nom / m)^m − 1, em que m é o número de capitalizações no período da taxa nominal.
    /// </remarks>
    /// <param name="taxaNominal">Taxa nominal do período, em fração (0,12 = 12% ao ano, por exemplo).</param>
    /// <param name="capitalizacoesPorPeriodo">Número de capitalizações dentro do período da taxa nominal (por exemplo, 12 para taxa anual capitalizada mensalmente). Precisa ser maior que zero.</param>
    /// <returns>Taxa efetiva do período, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="capitalizacoesPorPeriodo"/> é menor ou igual a zero, ou quando a taxa por subperíodo (<paramref name="taxaNominal"/> / <paramref name="capitalizacoesPorPeriodo"/>) é menor ou igual a −1.</exception>
    public static decimal TaxaNominalParaEfetiva(decimal taxaNominal, decimal capitalizacoesPorPeriodo)
    {
        Validar.MaiorQueZero(capitalizacoesPorPeriodo);
        var taxaPorSubperiodo = taxaNominal / capitalizacoesPorPeriodo;
        if (taxaPorSubperiodo <= -1)
            throw new ArgumentOutOfRangeException(nameof(taxaNominal), taxaNominal,
                $"A taxa por subperíodo ({nameof(taxaNominal)} / {nameof(capitalizacoesPorPeriodo)}) precisa ser maior que −100% (−1).");
        return MatematicaDecimal.Potencia(1 + taxaPorSubperiodo, capitalizacoesPorPeriodo) - 1;
    }

    /// <summary>
    /// Converte uma taxa efetiva do período em taxa nominal, capitalizada várias vezes no período.
    /// </summary>
    /// <remarks>
    /// i_nom = m × ((1 + i_ef)^(1/m) − 1), em que m é o número de capitalizações no período. Inverso de
    /// <see cref="TaxaNominalParaEfetiva"/>. Equivale à função NOMINAL do Excel, que trunca m para inteiro
    /// e exige taxa efetiva positiva; aqui m pode ser fracionário e a taxa pode ser negativa (acima de −100%).
    /// </remarks>
    /// <param name="taxaEfetiva">Taxa efetiva do período, em fração (0,053543 = 5,3543% ao ano, por exemplo). Precisa ser maior que −1 (−100%).</param>
    /// <param name="capitalizacoesPorPeriodo">Número de capitalizações dentro do período (por exemplo, 4 para taxa anual capitalizada trimestralmente). Precisa ser maior que zero.</param>
    /// <returns>Taxa nominal do período, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaEfetiva"/> é menor ou igual a −1, ou <paramref name="capitalizacoesPorPeriodo"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // Exemplo da função NOMINAL do Excel: 5,3543% efetivos com 4 capitalizações no ano
    /// var nominal = Math.Round(MatematicaFinanceira.TaxaEfetivaParaNominal(0.053543m, 4m), 8); // 0,05250032
    /// </code>
    /// </example>
    public static decimal TaxaEfetivaParaNominal(decimal taxaEfetiva, decimal capitalizacoesPorPeriodo)
    {
        Validar.TaxaComposta(taxaEfetiva);
        Validar.MaiorQueZero(capitalizacoesPorPeriodo);
        return capitalizacoesPorPeriodo * (Fator(taxaEfetiva, 1 / capitalizacoesPorPeriodo) - 1);
    }

    /// <summary>
    /// Calcula a taxa composta equivalente em outro prazo.
    /// </summary>
    /// <remarks>
    /// i_dest = (1 + i)^(n_dest / n_orig) − 1. Os dois prazos precisam estar na mesma unidade de
    /// tempo (por exemplo, dias): a taxa informada vale para <c>periodosOrigem</c> unidades e o
    /// resultado vale para <c>periodosDestino</c> unidades.
    /// </remarks>
    /// <param name="taxa">Taxa composta do prazo de origem, em fração (0,21 = 21%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="periodosOrigem">Tamanho do prazo ao qual a taxa informada se refere. Precisa ser maior que zero.</param>
    /// <param name="periodosDestino">Tamanho do prazo desejado, na mesma unidade de <paramref name="periodosOrigem"/>. Não pode ser negativo.</param>
    /// <returns>Taxa equivalente para o prazo de destino, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxa"/> é menor ou igual a −1, quando <paramref name="periodosOrigem"/> é menor ou igual a zero ou quando <paramref name="periodosDestino"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // 21% em 2 períodos equivale a 10% por período (1,21^(1/2) = 1,1)
    /// var taxa = MatematicaFinanceira.TaxaEquivalente(0.21m, 2m, 1m); // 0,1
    /// </code>
    /// </example>
    public static decimal TaxaEquivalente(decimal taxa, decimal periodosOrigem, decimal periodosDestino)
    {
        Validar.TaxaComposta(taxa);
        Validar.MaiorQueZero(periodosOrigem);
        Validar.NaoNegativo(periodosDestino);
        return Fator(taxa, periodosDestino / periodosOrigem) - 1;
    }

    /// <summary>
    /// Calcula a variação percentual entre dois valores, em fração.
    /// </summary>
    /// <remarks>
    /// Variação = (valor final − valor inicial) / valor inicial.
    /// </remarks>
    /// <param name="valorInicial">Valor de partida, em qualquer unidade. Não pode ser zero.</param>
    /// <param name="valorFinal">Valor de chegada, na mesma unidade de <paramref name="valorInicial"/>.</param>
    /// <returns>Variação em fração (0,2 = 20%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="valorInicial"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var variacao = MatematicaFinanceira.VariacaoPercentual(100m, 120m); // 0,2
    /// </code>
    /// </example>
    public static decimal VariacaoPercentual(decimal valorInicial, decimal valorFinal)
    {
        Validar.DiferenteDeZero(valorInicial);
        return (valorFinal - valorInicial) / valorInicial;
    }

    #endregion

    #region Taxa over

    // Convenção do mercado brasileiro (Assaf Neto): taxa nominal ao mês sobre 30 dias corridos,
    // capitalizada por dia útil. A taxa por dia útil é over/30.

    private const decimal DiasCorridosDoMesOver = 30m;

    /// <summary>
    /// Converte a taxa over mensal em taxa efetiva de um prazo em dias úteis.
    /// </summary>
    /// <remarks>
    /// i_ef = (1 + over / 30)^du − 1. Convenção do mercado brasileiro (Assaf Neto): taxa nominal ao
    /// mês sobre 30 dias corridos, capitalizada por dia útil.
    /// </remarks>
    /// <param name="taxaOverMensal">Taxa over ao mês, em fração (0,024 = 2,4% a.m. over).</param>
    /// <param name="diasUteis">Prazo, em dias úteis. Não pode ser negativo.</param>
    /// <returns>Taxa efetiva do prazo, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="diasUteis"/> é negativo ou quando a taxa por dia útil (<paramref name="taxaOverMensal"/> / 30) é menor ou igual a −1.</exception>
    /// <example>
    /// <code>
    /// var taxa = MatematicaFinanceira.TaxaOverParaEfetiva(0.024m, 1); // 0,0008
    /// </code>
    /// </example>
    public static decimal TaxaOverParaEfetiva(decimal taxaOverMensal, int diasUteis)
    {
        Validar.NaoNegativo(diasUteis);
        var taxaPorDiaUtil = taxaOverMensal / DiasCorridosDoMesOver;
        Validar.TaxaComposta(taxaPorDiaUtil, nameof(taxaOverMensal));
        return Fator(taxaPorDiaUtil, diasUteis) - 1;
    }

    /// <summary>
    /// Converte uma taxa efetiva de um prazo em dias úteis na taxa over mensal equivalente.
    /// </summary>
    /// <remarks>
    /// over = ((1 + i)^(1/du) − 1) × 30. Operação inversa de <see cref="TaxaOverParaEfetiva"/>.
    /// </remarks>
    /// <param name="taxaEfetiva">Taxa efetiva do prazo, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="diasUteis">Prazo ao qual a taxa efetiva se refere, em dias úteis. Precisa ser maior que zero.</param>
    /// <returns>Taxa over ao mês, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaEfetiva"/> é menor ou igual a −1 ou quando <paramref name="diasUteis"/> é menor ou igual a zero.</exception>
    public static decimal TaxaEfetivaParaOver(decimal taxaEfetiva, int diasUteis)
    {
        Validar.TaxaComposta(taxaEfetiva);
        Validar.MaiorQueZero(diasUteis);
        return (Fator(taxaEfetiva, 1m / diasUteis) - 1) * DiasCorridosDoMesOver;
    }

    #endregion

    #region Descontos (Assaf Neto)

    /// <summary>
    /// Calcula o desconto racional (por dentro) simples de um título.
    /// </summary>
    /// <remarks>
    /// D = N × i × n / (1 + i × n). O desconto incide sobre o valor atual (Assaf Neto).
    /// </remarks>
    /// <param name="valorNominal">Valor nominal (de face) do título, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor do desconto, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.ArgumentException">Quando 1 + <paramref name="taxaPorPeriodo"/> × <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var desconto = MatematicaFinanceira.DescontoRacionalSimples(1000m, 0.02m, 0m); // 0
    /// </code>
    /// </example>
    public static decimal DescontoRacionalSimples(decimal valorNominal, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(numeroPeriodos);
        var divisor = 1 + taxaPorPeriodo * numeroPeriodos;
        Validar.Argumento(divisor > 0, nameof(taxaPorPeriodo), "Com essa taxa e esse prazo, 1 + i·n precisa ser positivo.");
        return valorNominal * taxaPorPeriodo * numeroPeriodos / divisor;
    }

    /// <summary>
    /// Calcula o valor atual de um título no desconto racional simples.
    /// </summary>
    /// <remarks>
    /// A = N / (1 + i × n), calculado como N − D, com D de <see cref="DescontoRacionalSimples"/>.
    /// </remarks>
    /// <param name="valorNominal">Valor nominal (de face) do título, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor atual, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.ArgumentException">Quando 1 + <paramref name="taxaPorPeriodo"/> × <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // 1000 / (1 + 0,02 × 3) = 943,396...
    /// var atual = MatematicaFinanceira.ValorAtualRacionalSimples(1000m, 0.02m, 3m);
    /// </code>
    /// </example>
    public static decimal ValorAtualRacionalSimples(decimal valorNominal, decimal taxaPorPeriodo, decimal numeroPeriodos) =>
        valorNominal - DescontoRacionalSimples(valorNominal, taxaPorPeriodo, numeroPeriodos);

    /// <summary>
    /// Calcula o desconto comercial (bancário, por fora) simples de um título.
    /// </summary>
    /// <remarks>
    /// D = N × d × n. O desconto incide sobre o valor nominal (Assaf Neto).
    /// </remarks>
    /// <param name="valorNominal">Valor nominal (de face) do título, em moeda.</param>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor do desconto, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.ArgumentException">Quando <paramref name="taxaDesconto"/> × <paramref name="numeroPeriodos"/> é maior ou igual a 1 (o valor atual não seria positivo).</exception>
    /// <example>
    /// <code>
    /// var desconto = MatematicaFinanceira.DescontoComercialSimples(1000m, 0.02m, 3m); // 60
    /// </code>
    /// </example>
    public static decimal DescontoComercialSimples(decimal valorNominal, decimal taxaDesconto, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(numeroPeriodos);
        Validar.Argumento(taxaDesconto * numeroPeriodos < 1, nameof(taxaDesconto),
            "Com essa taxa de desconto e esse prazo, d·n precisa ser menor que 1; senão o valor atual não é positivo.");
        return valorNominal * taxaDesconto * numeroPeriodos;
    }

    /// <summary>
    /// Calcula o valor atual de um título no desconto comercial simples.
    /// </summary>
    /// <remarks>
    /// A = N × (1 − d × n).
    /// </remarks>
    /// <param name="valorNominal">Valor nominal (de face) do título, em moeda.</param>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor atual, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.ArgumentException">Quando <paramref name="taxaDesconto"/> × <paramref name="numeroPeriodos"/> é maior ou igual a 1.</exception>
    /// <example>
    /// <code>
    /// var atual = MatematicaFinanceira.ValorAtualComercialSimples(1000m, 0.02m, 3m); // 940
    /// </code>
    /// </example>
    public static decimal ValorAtualComercialSimples(decimal valorNominal, decimal taxaDesconto, decimal numeroPeriodos) =>
        valorNominal - DescontoComercialSimples(valorNominal, taxaDesconto, numeroPeriodos);

    /// <summary>
    /// Calcula a taxa efetiva por período embutida no desconto comercial simples.
    /// </summary>
    /// <remarks>
    /// i = d / (1 − d × n) (Assaf Neto).
    /// </remarks>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero.</param>
    /// <returns>Taxa efetiva por período, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <exception cref="System.ArgumentException">Quando <paramref name="taxaDesconto"/> × <paramref name="numeroPeriodos"/> é maior ou igual a 1.</exception>
    public static decimal TaxaEfetivaDescontoComercialSimples(decimal taxaDesconto, decimal numeroPeriodos)
    {
        Validar.MaiorQueZero(numeroPeriodos);
        Validar.Argumento(taxaDesconto * numeroPeriodos < 1, nameof(taxaDesconto),
            "Com essa taxa de desconto e esse prazo, d·n precisa ser menor que 1; senão o valor atual não é positivo.");
        return taxaDesconto / (1 - taxaDesconto * numeroPeriodos);
    }

    /// <summary>
    /// Calcula o desconto racional composto de um título.
    /// </summary>
    /// <remarks>
    /// D = N − N / (1 + i)^n, isto é, o valor nominal menos o seu valor presente.
    /// </remarks>
    /// <param name="valorNominal">Valor nominal (de face) do título, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,02 = 2%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor do desconto, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    /// <example>
    /// <code>
    /// var desconto = MatematicaFinanceira.DescontoRacionalComposto(1000m, 0.02m, 0m); // 0
    /// </code>
    /// </example>
    public static decimal DescontoRacionalComposto(decimal valorNominal, decimal taxaPorPeriodo, decimal numeroPeriodos) =>
        valorNominal - ValorPresente(valorNominal, taxaPorPeriodo, numeroPeriodos);

    /// <summary>
    /// Calcula o valor atual de um título no desconto comercial composto.
    /// </summary>
    /// <remarks>
    /// A = N × (1 − d)^n.
    /// </remarks>
    /// <param name="valorNominal">Valor nominal (de face) do título, em moeda.</param>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração, entre 0 e 1 (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor atual, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.ArgumentException">Quando <paramref name="taxaDesconto"/> está fora do intervalo de 0 a 1.</exception>
    /// <example>
    /// <code>
    /// var atual = MatematicaFinanceira.ValorAtualComercialComposto(1000m, 0.02m, 3m); // 941,192
    /// </code>
    /// </example>
    public static decimal ValorAtualComercialComposto(decimal valorNominal, decimal taxaDesconto, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(numeroPeriodos);
        Validar.Argumento(taxaDesconto >= 0 && taxaDesconto <= 1, nameof(taxaDesconto), "A taxa de desconto precisa estar entre 0 e 1 (0% a 100%).");
        return valorNominal * MatematicaDecimal.Potencia(1 - taxaDesconto, numeroPeriodos);
    }

    /// <summary>
    /// Calcula o desconto comercial composto de um título.
    /// </summary>
    /// <remarks>
    /// D = N − N × (1 − d)^n, isto é, o valor nominal menos o valor atual de <see cref="ValorAtualComercialComposto"/>.
    /// </remarks>
    /// <param name="valorNominal">Valor nominal (de face) do título, em moeda.</param>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração, entre 0 e 1 (0,02 = 2%).</param>
    /// <param name="numeroPeriodos">Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor do desconto, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.ArgumentException">Quando <paramref name="taxaDesconto"/> está fora do intervalo de 0 a 1.</exception>
    /// <example>
    /// <code>
    /// var desconto = MatematicaFinanceira.DescontoComercialComposto(1000m, 0.02m, 3m); // 58,808
    /// </code>
    /// </example>
    public static decimal DescontoComercialComposto(decimal valorNominal, decimal taxaDesconto, decimal numeroPeriodos) =>
        valorNominal - ValorAtualComercialComposto(valorNominal, taxaDesconto, numeroPeriodos);

    #endregion

    #region Valor presente e futuro de um valor único

    /// <summary>
    /// Calcula o valor futuro de um valor único aplicado a juros compostos.
    /// </summary>
    /// <remarks>
    /// VF = VP × (1 + i)^n. Equivale à função VF do Excel para um valor único, sem pagamentos periódicos.
    /// </remarks>
    /// <param name="valorPresente">Valor aplicado hoje, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor futuro ao fim do prazo, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var vf = MatematicaFinanceira.ValorFuturo(1000m, 0.1m, 2m); // 1210
    /// </code>
    /// </example>
    public static decimal ValorFuturo(decimal valorPresente, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        try
        {
            Validar.TaxaComposta(taxaPorPeriodo);
            Validar.NaoNegativo(numeroPeriodos);
            return valorPresente * Fator(taxaPorPeriodo, numeroPeriodos);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>
    /// Calcula o valor presente de um valor único a receber no futuro, a juros compostos.
    /// </summary>
    /// <remarks>
    /// VP = VF / (1 + i)^n. Equivale à função VP do Excel para um valor único, sem pagamentos periódicos.
    /// </remarks>
    /// <param name="valorFuturo">Valor a receber ao fim do prazo, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor presente, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    /// <example>
    /// <code>
    /// var vp = MatematicaFinanceira.ValorPresente(1210m, 0.1m, 2m); // 1000
    /// </code>
    /// </example>
    public static decimal ValorPresente(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return MatematicaDecimal.DividirPorFator(valorFuturo, Fator(taxaPorPeriodo, numeroPeriodos));
    }

    /// <summary>
    /// Calcula o fator de acumulação (valor futuro de 1) a juros compostos.
    /// </summary>
    /// <remarks>
    /// FVF = (1 + i)^n.
    /// </remarks>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Fator multiplicativo, sem unidade.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// var fator = MatematicaFinanceira.FatorValorFuturo(0.1m, 2m); // 1,21
    /// </code>
    /// </example>
    public static decimal FatorValorFuturo(decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return Fator(taxaPorPeriodo, numeroPeriodos);
    }

    /// <summary>
    /// Calcula o fator de desconto (valor presente de 1) a juros compostos.
    /// </summary>
    /// <remarks>
    /// FVP = 1 / (1 + i)^n.
    /// </remarks>
    /// <param name="taxaPorPeriodo">Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Fator multiplicativo, sem unidade.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    public static decimal FatorValorPresente(decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return MatematicaDecimal.DividirPorFator(1, Fator(taxaPorPeriodo, numeroPeriodos));
    }

    /// <summary>
    /// Calcula o número de períodos para um valor presente chegar a um valor futuro a juros compostos.
    /// </summary>
    /// <remarks>
    /// n = ln(VF / VP) / ln(1 + i). Equivale à função NPER do Excel para um valor único, sem pagamentos periódicos.
    /// </remarks>
    /// <param name="valorPresente">Valor aplicado hoje, em moeda. Não pode ser zero e precisa ter o mesmo sinal de <paramref name="valorFuturo"/>.</param>
    /// <param name="valorFuturo">Valor desejado ao fim do prazo, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 e diferente de zero.</param>
    /// <returns>Número de períodos, na unidade de tempo da taxa (pode ser fracionário).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="valorPresente"/> é zero, quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="taxaPorPeriodo"/> é zero.</exception>
    /// <exception cref="System.ArgumentException">Quando <paramref name="valorFuturo"/> e <paramref name="valorPresente"/> não têm o mesmo sinal ou <paramref name="valorFuturo"/> é zero.</exception>
    public static decimal NumeroPeriodos(decimal valorPresente, decimal valorFuturo, decimal taxaPorPeriodo)
    {
        Validar.DiferenteDeZero(valorPresente);
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.DiferenteDeZero(taxaPorPeriodo);
        Validar.Argumento(valorFuturo / valorPresente > 0, nameof(valorFuturo),
            $"'{nameof(valorPresente)}' e '{nameof(valorFuturo)}' precisam ser diferentes de zero e ter o mesmo sinal.");
        return MatematicaDecimal.Ln(valorFuturo / valorPresente) / MatematicaDecimal.Ln(1 + taxaPorPeriodo);
    }

    /// <summary>
    /// Calcula o valor futuro de um valor único com capitalização contínua.
    /// </summary>
    /// <remarks>
    /// VF = VP × e^(r × t).
    /// </remarks>
    /// <param name="valorPresente">Valor aplicado hoje, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa contínua, em fração por unidade de tempo (0,05 = 5%).</param>
    /// <param name="numeroPeriodos">Prazo, na mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor futuro ao fim do prazo, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    public static decimal ValorFuturoCapitalizacaoContinua(decimal valorPresente, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(numeroPeriodos);
        return valorPresente * MatematicaDecimal.Exp(taxaPorPeriodo * numeroPeriodos);
    }

    /// <summary>
    /// Calcula o valor presente de um valor único com capitalização contínua.
    /// </summary>
    /// <remarks>
    /// VP = VF / e^(r × t).
    /// </remarks>
    /// <param name="valorFuturo">Valor a receber ao fim do prazo, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa contínua, em fração por unidade de tempo (0,05 = 5%).</param>
    /// <param name="numeroPeriodos">Prazo, na mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor presente, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    public static decimal ValorPresenteCapitalizacaoContinua(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(numeroPeriodos);
        return MatematicaDecimal.DividirPorFator(valorFuturo, MatematicaDecimal.Exp(taxaPorPeriodo * numeroPeriodos));
    }

    #endregion

    #region Séries uniformes (postecipadas)

    // Com taxa zero, as séries devolvem o limite quando i → 0, como o Excel: "se taxa for 0,
    // então (pgto * nper) + vp + vf = 0" (ver tests/FormulasFinanceiras.Testes/Mudancas/TaxaZeroTests).

    /// <summary>
    /// Calcula o valor presente de uma série uniforme de pagamentos postecipados (ao fim de cada período).
    /// </summary>
    /// <remarks>
    /// VP = PMT × (1 − (1 + i)^(−n)) / i. Com taxa zero, VP = PMT × n. Convenção de fim de período,
    /// como a função VP do Excel com tipo 0.
    /// </remarks>
    /// <param name="pagamento">Valor de cada pagamento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor presente da série, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, VP = PMT × n
    /// var vp = MatematicaFinanceira.ValorPresenteSerieUniforme(100m, 0m, 5m); // 500
    /// </code>
    /// </example>
    public static decimal ValorPresenteSerieUniforme(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? pagamento * numeroPeriodos
            : pagamento * ((1 - Fator(taxaPorPeriodo, -numeroPeriodos)) / taxaPorPeriodo);
    }

    /// <summary>
    /// Calcula o valor futuro de uma série uniforme de pagamentos postecipados (ao fim de cada período).
    /// </summary>
    /// <remarks>
    /// VF = PMT × ((1 + i)^n − 1) / i. Com taxa zero, VF = PMT × n. Convenção de fim de período,
    /// como a função VF do Excel com tipo 0.
    /// </remarks>
    /// <param name="pagamento">Valor de cada pagamento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor futuro da série, no instante do último pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // 100 × 1,1 + 100 = 210
    /// var vf = MatematicaFinanceira.ValorFuturoSerieUniforme(100m, 0.1m, 2m); // 210
    /// </code>
    /// </example>
    public static decimal ValorFuturoSerieUniforme(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? pagamento * numeroPeriodos
            : pagamento * ((Fator(taxaPorPeriodo, numeroPeriodos) - 1) / taxaPorPeriodo);
    }

    /// <summary>
    /// Calcula o fator de valor presente de uma série uniforme postecipada (valor presente de pagamentos unitários).
    /// </summary>
    /// <remarks>
    /// FVPS = (1 − (1 + i)^(−n)) / i. Com taxa zero, FVPS = n.
    /// </remarks>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Fator multiplicativo, sem unidade.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// var fator = MatematicaFinanceira.FatorValorPresenteSerie(0m, 5m); // 5
    /// </code>
    /// </example>
    public static decimal FatorValorPresenteSerie(decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? numeroPeriodos
            : (1 - Fator(taxaPorPeriodo, -numeroPeriodos)) / taxaPorPeriodo;
    }

    /// <summary>
    /// Calcula o pagamento periódico postecipado que amortiza um valor presente.
    /// </summary>
    /// <remarks>
    /// PMT = VP × i / (1 − (1 + i)^(−n)). Com taxa zero, PMT = VP / n. Convenção de fim de período,
    /// como a função PGTO do Excel com tipo 0 (aqui o pagamento sai com sinal positivo).
    /// </remarks>
    /// <param name="valorPresente">Valor financiado ou a amortizar, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero.</param>
    /// <returns>Valor de cada pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, PMT = VP / n
    /// var pmt = MatematicaFinanceira.PagamentoPorValorPresente(1000m, 0m, 4m); // 250
    /// </code>
    /// </example>
    public static decimal PagamentoPorValorPresente(decimal valorPresente, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? valorPresente / numeroPeriodos
            : (taxaPorPeriodo * valorPresente) / (1 - Fator(taxaPorPeriodo, -numeroPeriodos));
    }

    /// <summary>
    /// Calcula o pagamento periódico postecipado necessário para acumular um valor futuro.
    /// </summary>
    /// <remarks>
    /// PMT = VF × i / ((1 + i)^n − 1). Com taxa zero, PMT = VF / n. Convenção de fim de período,
    /// como a função PGTO do Excel com tipo 0.
    /// </remarks>
    /// <param name="valorFuturo">Valor a acumular ao fim do prazo, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero.</param>
    /// <returns>Valor de cada pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, PMT = VF / n
    /// var pmt = MatematicaFinanceira.PagamentoPorValorFuturo(1000m, 0m, 4m); // 250
    /// </code>
    /// </example>
    public static decimal PagamentoPorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? valorFuturo / numeroPeriodos
            : (taxaPorPeriodo * valorFuturo) / (Fator(taxaPorPeriodo, numeroPeriodos) - 1);
    }

    /// <summary>
    /// Calcula o número de pagamentos postecipados necessários para acumular um valor futuro.
    /// </summary>
    /// <remarks>
    /// n = ln(1 + VF × i / PMT) / ln(1 + i). Com taxa zero, n = VF / PMT. Equivale à função NPER do Excel.
    /// </remarks>
    /// <param name="valorFuturo">Valor a acumular, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="pagamento">Valor de cada pagamento, em moeda. Não pode ser zero.</param>
    /// <returns>Número de períodos, na unidade de tempo da taxa (pode ser fracionário).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="pagamento"/> é zero.</exception>
    /// <exception cref="System.ArgumentException">Quando a taxa não é zero e 1 + <paramref name="valorFuturo"/> × <paramref name="taxaPorPeriodo"/> / <paramref name="pagamento"/> é menor ou igual a zero (nenhum prazo atinge o valor futuro).</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, n = VF / PMT
    /// var n = MatematicaFinanceira.NumeroPeriodosSeriePorValorFuturo(1000m, 0m, 100m); // 10
    /// </code>
    /// </example>
    public static decimal NumeroPeriodosSeriePorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal pagamento)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.DiferenteDeZero(pagamento);
        if (taxaPorPeriodo == 0)
            return valorFuturo / pagamento;
        Validar.Argumento(1 + (valorFuturo * taxaPorPeriodo) / pagamento > 0, nameof(pagamento),
            $"Não há número de períodos que leve '{nameof(pagamento)}' ao valor futuro com essa taxa (1 + VF·i/PMT ≤ 0).");
        return MatematicaDecimal.ParaDecimal(Math.Log(1 + (double)((valorFuturo * taxaPorPeriodo) / pagamento)))
               / MatematicaDecimal.Ln(1 + taxaPorPeriodo);
    }

    /// <summary>
    /// Calcula o número de pagamentos postecipados necessários para quitar um valor presente.
    /// </summary>
    /// <remarks>
    /// n = ln(1 / (1 − VP × i / PMT)) / ln(1 + i). Com taxa zero, n = VP / PMT. Equivale à função NPER do Excel.
    /// </remarks>
    /// <param name="valorPresente">Valor a quitar, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="pagamento">Valor de cada pagamento, em moeda. Não pode ser zero.</param>
    /// <returns>Número de períodos, na unidade de tempo da taxa (pode ser fracionário).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="pagamento"/> é zero.</exception>
    /// <exception cref="System.ArgumentException">Quando a taxa não é zero e 1 − <paramref name="valorPresente"/> × <paramref name="taxaPorPeriodo"/> / <paramref name="pagamento"/> é menor ou igual a zero (o pagamento não cobre os juros e a série nunca quita o valor).</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, n = VP / PMT
    /// var n = MatematicaFinanceira.NumeroPeriodosSeriePorValorPresente(1000m, 0m, 100m); // 10
    /// </code>
    /// </example>
    public static decimal NumeroPeriodosSeriePorValorPresente(decimal valorPresente, decimal taxaPorPeriodo, decimal pagamento)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.DiferenteDeZero(pagamento);
        if (taxaPorPeriodo == 0)
            return valorPresente / pagamento;
        Validar.Argumento(1 - (valorPresente * taxaPorPeriodo) / pagamento > 0, nameof(pagamento),
            $"O '{nameof(pagamento)}' não cobre os juros sobre o valor presente (VP·i ≥ PMT): a série nunca quita o valor.");
        return MatematicaDecimal.ParaDecimal(Math.Log(Math.Pow(1 - (double)((valorPresente * taxaPorPeriodo) / pagamento), -1)))
               / MatematicaDecimal.Ln(1 + taxaPorPeriodo);
    }

    /// <summary>
    /// Calcula a taxa por período de uma série uniforme de pagamentos postecipados que quita um valor
    /// presente: a taxa implícita de um financiamento.
    /// </summary>
    /// <remarks>
    /// <para>
    /// É a taxa i que resolve VP = PMT × (1 − (1 + i)^(−n)) / i + VF × (1 + i)^(−n); com pagamento
    /// antecipado, o termo dos pagamentos é multiplicado por (1 + i). Não tem fórmula fechada: sai por
    /// cálculo iterativo em double (~15 dígitos). Equivale à função TAXA do Excel,
    /// <c>TAXA(n; −PMT; VP; −VF; tipo)</c>: lá o pagamento e o valor futuro entram com sinal oposto ao do
    /// valor presente, e o tipo 1 corresponde a <paramref name="antecipado"/> verdadeiro.
    /// </para>
    /// <para>
    /// Cobre o caso de um financiamento: recebe-se VP e devolvem-se os pagamentos e o valor futuro
    /// (balão ou resíduo). Se PMT × n + VF = VP, a taxa é zero; se for menor, a taxa sai negativa. A taxa
    /// vem na unidade de tempo dos períodos (parcelas mensais dão taxa mensal); para anualizar, use
    /// <see cref="TaxaEquivalente"/>. Para fluxos irregulares, use <see cref="AnaliseInvestimentos.TIR"/>.
    /// </para>
    /// </remarks>
    /// <param name="valorPresente">Valor financiado, em moeda. Precisa ser maior que zero.</param>
    /// <param name="pagamento">Valor de cada pagamento, em moeda; não pode ser negativo.</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos. Precisa ser maior que zero; com pagamento antecipado, pelo menos 1.</param>
    /// <param name="valorFuturo">Valor pago junto com o último período (balão), em moeda; não pode ser negativo. Padrão 0.</param>
    /// <param name="antecipado">Verdadeiro quando os pagamentos são no início de cada período (tipo 1 do Excel). Padrão falso.</param>
    /// <returns>Taxa de juros por período, em fração (0,01 = 1%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// Quando <paramref name="valorPresente"/> ou <paramref name="numeroPeriodos"/> é menor ou igual a
    /// zero, ou <paramref name="pagamento"/> ou <paramref name="valorFuturo"/> é negativo.
    /// </exception>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="pagamento"/> e <paramref name="valorFuturo"/> são ambos zero; ou, com pagamento
    /// antecipado, <paramref name="numeroPeriodos"/> é menor que 1, <paramref name="valorPresente"/> não é
    /// maior que <paramref name="pagamento"/>, ou há um só pagamento e nenhum valor futuro (sem taxa definida); ou a busca
    /// não encontra uma taxa que zere o resíduo.
    /// </exception>
    /// <example>
    /// <code>
    /// // Exemplo da função TAXA do Excel: R$ 8.000 em 48 parcelas de R$ 200
    /// var taxa = Math.Round(MatematicaFinanceira.TaxaSeriePorValorPresente(8000m, 200m, 48m), 6); // 0,007701
    /// // Sem juros: 4 parcelas de 250 quitam 1000
    /// var semJuros = MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 250m, 4m); // 0
    /// // Com balão: 1100 quitados com 3 parcelas de 100 e 800 no fim, sem juros
    /// var comBalao = MatematicaFinanceira.TaxaSeriePorValorPresente(1100m, 100m, 3m, valorFuturo: 800m); // 0
    /// </code>
    /// </example>
    public static decimal TaxaSeriePorValorPresente(decimal valorPresente, decimal pagamento, decimal numeroPeriodos, decimal valorFuturo = 0, bool antecipado = false)
    {
        Validar.MaiorQueZero(valorPresente);
        Validar.NaoNegativo(pagamento);
        Validar.MaiorQueZero(numeroPeriodos);
        Validar.NaoNegativo(valorFuturo);
        Validar.Argumento(pagamento + valorFuturo > 0, nameof(pagamento),
            $"O '{nameof(pagamento)}' e o '{nameof(valorFuturo)}' não podem ser ambos zero.");
        if (antecipado)
        {
            Validar.Argumento(numeroPeriodos >= 1, nameof(numeroPeriodos),
                $"Com pagamento antecipado, o '{nameof(numeroPeriodos)}' precisa ser pelo menos 1.");
            Validar.Argumento(valorPresente > pagamento, nameof(valorPresente),
                $"Com pagamento antecipado, o '{nameof(valorPresente)}' precisa ser maior que o '{nameof(pagamento)}' pago no ato.");
            Validar.Argumento(numeroPeriodos > 1 || valorFuturo > 0, nameof(numeroPeriodos),
                $"Com um só pagamento antecipado e sem '{nameof(valorFuturo)}', não há prazo para a taxa.");
        }
        return TaxaDeSerie.Resolver(valorPresente, pagamento, valorFuturo, numeroPeriodos, antecipado);
    }

    // Limite de (e^(r·t) − 1)/(e^r − 1) quando r → 0: t.
    /// <summary>
    /// Calcula o valor futuro de uma série de pagamentos periódicos com capitalização contínua.
    /// </summary>
    /// <remarks>
    /// VF = PMT × (e^(r × t) − 1) / (e^r − 1), com um pagamento ao fim de cada unidade de tempo.
    /// Com taxa zero, VF = PMT × t (limite quando r tende a zero).
    /// </remarks>
    /// <param name="pagamento">Valor de cada pagamento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa contínua, em fração por unidade de tempo (0,05 = 5%).</param>
    /// <param name="numeroPeriodos">Prazo, na mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor futuro da série, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, VF = PMT × t
    /// var vf = MatematicaFinanceira.ValorFuturoSerieCapitalizacaoContinua(100m, 0m, 5m); // 500
    /// </code>
    /// </example>
    public static decimal ValorFuturoSerieCapitalizacaoContinua(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.NaoNegativo(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? pagamento * numeroPeriodos
            : pagamento * (MatematicaDecimal.ParaDecimal(Math.Exp((double)(taxaPorPeriodo * numeroPeriodos)) - 1) / (MatematicaDecimal.Exp(taxaPorPeriodo) - 1));
    }

    #endregion

    #region Séries antecipadas

    /// <summary>
    /// Calcula o valor presente de uma série uniforme de pagamentos antecipados (no início de cada período).
    /// </summary>
    /// <remarks>
    /// VP = PMT + PMT × (1 − (1 + i)^(−(n − 1))) / i. Com taxa zero, VP = PMT × n. Convenção de início
    /// de período, como a função VP do Excel com tipo 1.
    /// </remarks>
    /// <param name="pagamento">Valor de cada pagamento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor presente da série, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, VP = PMT × n
    /// var vp = MatematicaFinanceira.ValorPresenteSerieAntecipada(100m, 0m, 5m); // 500
    /// </code>
    /// </example>
    public static decimal ValorPresenteSerieAntecipada(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.NaoNegativo(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? pagamento * numeroPeriodos
            : pagamento + pagamento * ((1 - Fator(taxaPorPeriodo, -(numeroPeriodos - 1))) / taxaPorPeriodo);
    }

    /// <summary>
    /// Calcula o valor futuro de uma série uniforme de pagamentos antecipados (no início de cada período).
    /// </summary>
    /// <remarks>
    /// VF = (1 + i) × PMT × ((1 + i)^n − 1) / i. Com taxa zero, VF = PMT × n. Convenção de início
    /// de período, como a função VF do Excel com tipo 1.
    /// </remarks>
    /// <param name="pagamento">Valor de cada pagamento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo.</param>
    /// <returns>Valor futuro da série, ao fim do último período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // 1,1 × 100 × 2,1 = 231
    /// var vf = MatematicaFinanceira.ValorFuturoSerieAntecipada(100m, 0.1m, 2m); // 231
    /// </code>
    /// </example>
    public static decimal ValorFuturoSerieAntecipada(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        try
        {
            Validar.TaxaComposta(taxaPorPeriodo);
            Validar.NaoNegativo(numeroPeriodos);
            return taxaPorPeriodo == 0
                ? pagamento * numeroPeriodos
                : (1 + taxaPorPeriodo) * pagamento * ((Fator(taxaPorPeriodo, numeroPeriodos) - 1) / taxaPorPeriodo);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>
    /// Calcula o pagamento periódico antecipado que amortiza um valor presente.
    /// </summary>
    /// <remarks>
    /// PMT = VP × (i / (1 − (1 + i)^(−n))) × (1 / (1 + i)). Com taxa zero, PMT = VP / n. Convenção de
    /// início de período, como a função PGTO do Excel com tipo 1.
    /// </remarks>
    /// <param name="valorPresente">Valor financiado ou a amortizar, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero.</param>
    /// <returns>Valor de cada pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, PMT = VP / n
    /// var pmt = MatematicaFinanceira.PagamentoAntecipadoPorValorPresente(1000m, 0m, 4m); // 250
    /// </code>
    /// </example>
    public static decimal PagamentoAntecipadoPorValorPresente(decimal valorPresente, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? valorPresente / numeroPeriodos
            : valorPresente * (taxaPorPeriodo / (1 - Fator(taxaPorPeriodo, -numeroPeriodos))) * (1 / (1 + taxaPorPeriodo));
    }

    /// <summary>
    /// Calcula o pagamento periódico antecipado necessário para acumular um valor futuro.
    /// </summary>
    /// <remarks>
    /// PMT = VF × (i / ((1 + i)^n − 1)) × (1 / (1 + i)). Com taxa zero, PMT = VF / n. Convenção de
    /// início de período, como a função PGTO do Excel com tipo 1.
    /// </remarks>
    /// <param name="valorFuturo">Valor a acumular ao fim do prazo, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%).</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero.</param>
    /// <returns>Valor de cada pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a −1 ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // Com taxa zero, PMT = VF / n
    /// var pmt = MatematicaFinanceira.PagamentoAntecipadoPorValorFuturo(1000m, 0m, 4m); // 250
    /// </code>
    /// </example>
    public static decimal PagamentoAntecipadoPorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.MaiorQueZero(numeroPeriodos);
        return taxaPorPeriodo == 0
            ? valorFuturo / numeroPeriodos
            : valorFuturo * (taxaPorPeriodo / (Fator(taxaPorPeriodo, numeroPeriodos) - 1)) * (1 / (1 + taxaPorPeriodo));
    }

    #endregion

    #region Séries crescentes

    private static void ValidarSerieCrescente(decimal taxaPorPeriodo, decimal taxaCrescimento)
    {
        Validar.TaxaComposta(taxaPorPeriodo);
        Validar.TaxaComposta(taxaCrescimento);
    }

    /// <summary>
    /// Calcula o valor presente de uma série de pagamentos postecipados que crescem a taxa constante.
    /// </summary>
    /// <remarks>
    /// VP = P1 / (i − g) × (1 − ((1 + g) / (1 + i))^n), em que P1 é o primeiro pagamento, pago ao fim do
    /// primeiro período, e cada pagamento seguinte cresce à taxa g.
    /// Com g = i, VP = n × P1 / (1 + i) (limite quando g tende a i).
    /// </remarks>
    /// <param name="primeiroPagamento">Valor do primeiro pagamento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1.</param>
    /// <param name="taxaCrescimento">Taxa de crescimento dos pagamentos por período, em fração (0,05 = 5%). Precisa ser maior que −1.</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo das taxas. Não pode ser negativo.</param>
    /// <returns>Valor presente da série, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> ou <paramref name="taxaCrescimento"/> é menor ou igual a −1, ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    /// <example>
    /// <code>
    /// // Com um único pagamento, VP = P1 / (1 + i)
    /// var vp = MatematicaFinanceira.ValorPresenteSerieCrescente(110m, 0.1m, 0.05m, 1m); // 100
    /// </code>
    /// </example>
    public static decimal ValorPresenteSerieCrescente(decimal primeiroPagamento, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
    {
        ValidarSerieCrescente(taxaPorPeriodo, taxaCrescimento);
        Validar.NaoNegativo(numeroPeriodos);
        if (taxaCrescimento == taxaPorPeriodo)
            return numeroPeriodos * primeiroPagamento / (1 + taxaPorPeriodo);
        return (primeiroPagamento / (taxaPorPeriodo - taxaCrescimento))
               * (1 - MatematicaDecimal.Potencia((1 + taxaCrescimento) / (1 + taxaPorPeriodo), numeroPeriodos));
    }

    /// <summary>
    /// Calcula o valor futuro de uma série de pagamentos postecipados que crescem a taxa constante.
    /// </summary>
    /// <remarks>
    /// VF = P1 × ((1 + i)^n − (1 + g)^n) / (i − g), em que P1 é o primeiro pagamento, pago ao fim do
    /// primeiro período, e cada pagamento seguinte cresce à taxa g.
    /// Com g = i, VF = n × P1 × (1 + i)^(n − 1) (limite quando g tende a i).
    /// </remarks>
    /// <param name="primeiroPagamento">Valor do primeiro pagamento, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1.</param>
    /// <param name="taxaCrescimento">Taxa de crescimento dos pagamentos por período, em fração (0,05 = 5%). Precisa ser maior que −1.</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo das taxas. Não pode ser negativo.</param>
    /// <returns>Valor futuro da série, no instante do último pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> ou <paramref name="taxaCrescimento"/> é menor ou igual a −1, ou quando <paramref name="numeroPeriodos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    public static decimal ValorFuturoSerieCrescente(decimal primeiroPagamento, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
    {
        ValidarSerieCrescente(taxaPorPeriodo, taxaCrescimento);
        Validar.NaoNegativo(numeroPeriodos);
        if (taxaCrescimento == taxaPorPeriodo)
            return numeroPeriodos * primeiroPagamento * MatematicaDecimal.Potencia(1 + taxaPorPeriodo, numeroPeriodos - 1);
        return primeiroPagamento * ((Fator(taxaPorPeriodo, numeroPeriodos) - Fator(taxaCrescimento, numeroPeriodos)) / (taxaPorPeriodo - taxaCrescimento));
    }

    /// <summary>
    /// Calcula o primeiro pagamento de uma série crescente postecipada que amortiza um valor presente.
    /// </summary>
    /// <remarks>
    /// P1 = VP × (i − g) / (1 − ((1 + g) / (1 + i))^n). Inverso de <see cref="ValorPresenteSerieCrescente"/>.
    /// Com g = i, P1 = VP × (1 + i) / n.
    /// </remarks>
    /// <param name="valorPresente">Valor financiado ou a amortizar, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1.</param>
    /// <param name="taxaCrescimento">Taxa de crescimento dos pagamentos por período, em fração (0,05 = 5%). Precisa ser maior que −1.</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo das taxas. Precisa ser maior que zero.</param>
    /// <returns>Valor do primeiro pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> ou <paramref name="taxaCrescimento"/> é menor ou igual a −1, ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    public static decimal PrimeiroPagamentoSerieCrescentePorValorPresente(decimal valorPresente, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
    {
        ValidarSerieCrescente(taxaPorPeriodo, taxaCrescimento);
        Validar.MaiorQueZero(numeroPeriodos);
        if (taxaCrescimento == taxaPorPeriodo)
            return valorPresente * (1 + taxaPorPeriodo) / numeroPeriodos;
        return valorPresente * ((taxaPorPeriodo - taxaCrescimento)
                                / (1 - MatematicaDecimal.Potencia((1 + taxaCrescimento) / (1 + taxaPorPeriodo), numeroPeriodos)));
    }

    /// <summary>
    /// Calcula o primeiro pagamento de uma série crescente postecipada necessário para acumular um valor futuro.
    /// </summary>
    /// <remarks>
    /// P1 = VF × (i − g) / ((1 + i)^n − (1 + g)^n). Inverso de <see cref="ValorFuturoSerieCrescente"/>.
    /// Com g = i, P1 = VF / (n × (1 + i)^(n − 1)).
    /// </remarks>
    /// <param name="valorFuturo">Valor a acumular ao fim do prazo, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1.</param>
    /// <param name="taxaCrescimento">Taxa de crescimento dos pagamentos por período, em fração (0,05 = 5%). Precisa ser maior que −1.</param>
    /// <param name="numeroPeriodos">Quantidade de pagamentos, em períodos da mesma unidade de tempo das taxas. Precisa ser maior que zero.</param>
    /// <returns>Valor do primeiro pagamento, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> ou <paramref name="taxaCrescimento"/> é menor ou igual a −1, ou quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (por exemplo, taxa negativa ou muito alta com prazo longo).</exception>
    public static decimal PrimeiroPagamentoSerieCrescentePorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
    {
        ValidarSerieCrescente(taxaPorPeriodo, taxaCrescimento);
        Validar.MaiorQueZero(numeroPeriodos);
        if (taxaCrescimento == taxaPorPeriodo)
            return MatematicaDecimal.DividirPorFator(valorFuturo, numeroPeriodos * MatematicaDecimal.Potencia(1 + taxaPorPeriodo, numeroPeriodos - 1));
        return valorFuturo * ((taxaPorPeriodo - taxaCrescimento)
                              / (Fator(taxaPorPeriodo, numeroPeriodos) - Fator(taxaCrescimento, numeroPeriodos)));
    }

    #endregion

    #region Perpetuidades

    /// <summary>
    /// Calcula o valor presente de uma perpetuidade (fluxo constante e infinito).
    /// </summary>
    /// <remarks>
    /// VP = F / i, com o primeiro fluxo ao fim do primeiro período.
    /// </remarks>
    /// <param name="fluxoPorPeriodo">Fluxo recebido a cada período, em moeda.</param>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração (0,05 = 5%). Precisa ser maior que zero.</param>
    /// <returns>Valor presente da perpetuidade, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaDesconto"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var vp = MatematicaFinanceira.ValorPresentePerpetuidade(100m, 0.05m); // 2000
    /// </code>
    /// </example>
    public static decimal ValorPresentePerpetuidade(decimal fluxoPorPeriodo, decimal taxaDesconto)
    {
        Validar.MaiorQueZero(taxaDesconto);
        return fluxoPorPeriodo / taxaDesconto;
    }

    /// <summary>
    /// Calcula o valor presente de uma perpetuidade cujo fluxo cresce a taxa constante (modelo de Gordon).
    /// </summary>
    /// <remarks>
    /// VP = F1 / (i − g), com o primeiro fluxo F1 ao fim do primeiro período. Só converge se a taxa de
    /// desconto for maior que a taxa de crescimento.
    /// </remarks>
    /// <param name="primeiroFluxo">Primeiro fluxo, recebido ao fim do primeiro período, em moeda.</param>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que <paramref name="taxaCrescimento"/>.</param>
    /// <param name="taxaCrescimento">Taxa de crescimento do fluxo por período, em fração (0,05 = 5%). Precisa ser maior que −1 (−100%).</param>
    /// <returns>Valor presente da perpetuidade, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaCrescimento"/> é menor ou igual a −1 ou quando <paramref name="taxaDesconto"/> é menor ou igual a <paramref name="taxaCrescimento"/>.</exception>
    /// <example>
    /// <code>
    /// var vp = MatematicaFinanceira.ValorPresentePerpetuidadeCrescente(100m, 0.1m, 0.05m); // 2000
    /// </code>
    /// </example>
    public static decimal ValorPresentePerpetuidadeCrescente(decimal primeiroFluxo, decimal taxaDesconto, decimal taxaCrescimento)
    {
        Validar.TaxaComposta(taxaCrescimento);
        ValidarConvergencia(taxaDesconto, taxaCrescimento, nameof(taxaDesconto));
        return primeiroFluxo / (taxaDesconto - taxaCrescimento);
    }

    /// <summary>
    /// Verifica se a perpetuidade crescente converge, isto é, se a taxa de desconto supera o crescimento.
    /// </summary>
    /// <remarks>
    /// A condição de convergência é taxa de desconto &gt; taxa de crescimento.
    /// </remarks>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração (0,1 = 10%).</param>
    /// <param name="taxaCrescimento">Taxa de crescimento por período, em fração (0,05 = 5%).</param>
    /// <param name="parametro">Nome do parâmetro a informar na exceção, quando a verificação falhar.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaDesconto"/> é menor ou igual a <paramref name="taxaCrescimento"/>.</exception>
    internal static void ValidarConvergencia(decimal taxaDesconto, decimal taxaCrescimento, string parametro)
    {
        if (taxaDesconto <= taxaCrescimento)
            throw new ArgumentOutOfRangeException(parametro, taxaDesconto,
                $"A '{parametro}' precisa ser maior que a taxa de crescimento; senão a perpetuidade não converge.");
    }

    #endregion

    #region Tempo de duplicação

    /// <summary>
    /// Calcula o tempo para um capital dobrar a juros compostos.
    /// </summary>
    /// <remarks>
    /// n = ln(2) / ln(1 + i).
    /// </remarks>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que zero.</param>
    /// <returns>Tempo de duplicação, em períodos da mesma unidade de tempo da taxa (pode ser fracionário).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a zero.</exception>
    public static decimal TempoDuplicacao(decimal taxaPorPeriodo)
    {
        Validar.MaiorQueZero(taxaPorPeriodo);
        return MatematicaDecimal.Ln(2) / MatematicaDecimal.Ln(1 + taxaPorPeriodo);
    }

    /// <summary>
    /// Calcula o tempo para um capital dobrar com capitalização contínua.
    /// </summary>
    /// <remarks>
    /// t = ln(2) / r.
    /// </remarks>
    /// <param name="taxaPorPeriodo">Taxa contínua, em fração por unidade de tempo (0,05 = 5%). Precisa ser maior que zero.</param>
    /// <returns>Tempo de duplicação, na mesma unidade de tempo da taxa.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a zero.</exception>
    public static decimal TempoDuplicacaoCapitalizacaoContinua(decimal taxaPorPeriodo)
    {
        Validar.MaiorQueZero(taxaPorPeriodo);
        return MatematicaDecimal.Ln(2) / taxaPorPeriodo;
    }

    /// <summary>
    /// Calcula o tempo para um capital dobrar a juros simples.
    /// </summary>
    /// <remarks>
    /// n = 1 / i, pois os juros precisam igualar o capital (C × i × n = C).
    /// </remarks>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que zero.</param>
    /// <returns>Tempo de duplicação, em períodos da mesma unidade de tempo da taxa.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var periodos = MatematicaFinanceira.TempoDuplicacaoJurosSimples(0.1m); // 10
    /// </code>
    /// </example>
    public static decimal TempoDuplicacaoJurosSimples(decimal taxaPorPeriodo)
    {
        Validar.MaiorQueZero(taxaPorPeriodo);
        return 1 / taxaPorPeriodo;
    }

    /// <summary>
    /// Estima pela regra dos 72 o tempo para um capital dobrar.
    /// </summary>
    /// <remarks>
    /// n ≈ 72 / (taxa em %). É uma aproximação para juros compostos; para o valor exato use
    /// <see cref="TempoDuplicacao"/>.
    /// </remarks>
    /// <param name="taxaPorPeriodo">Taxa de juros por período, em fração (0,06 = 6%). Precisa ser maior que zero.</param>
    /// <returns>Tempo estimado de duplicação, em períodos da mesma unidade de tempo da taxa.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="taxaPorPeriodo"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var periodos = MatematicaFinanceira.RegraDos72(0.06m); // 12
    /// </code>
    /// </example>
    public static decimal RegraDos72(decimal taxaPorPeriodo)
    {
        Validar.MaiorQueZero(taxaPorPeriodo);
        return 72 / (taxaPorPeriodo * 100);
    }

    /// <summary>
    /// Estima pela regra dos 72 a taxa necessária para um capital dobrar em determinado prazo.
    /// </summary>
    /// <remarks>
    /// taxa ≈ (72 / n) / 100, em fração. É uma aproximação para juros compostos.
    /// </remarks>
    /// <param name="numeroPeriodos">Prazo desejado para dobrar o capital, em períodos. Precisa ser maior que zero.</param>
    /// <returns>Taxa estimada por período, em fração (0,06 = 6%), na unidade de tempo de <paramref name="numeroPeriodos"/>.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var taxa = MatematicaFinanceira.TaxaParaDobrarRegraDos72(12m); // 0,06
    /// </code>
    /// </example>
    public static decimal TaxaParaDobrarRegraDos72(decimal numeroPeriodos)
    {
        Validar.MaiorQueZero(numeroPeriodos);
        return (72 / numeroPeriodos) / 100;
    }

    #endregion

    #region Retornos de uma sequência de períodos

    /// <summary>
    /// Calcula o retorno acumulado de uma sequência de retornos periódicos.
    /// </summary>
    /// <remarks>
    /// R = ∏(1 + r_t) − 1, isto é, os retornos são compostos, não somados.
    /// </remarks>
    /// <param name="retornosPorPeriodo">Retornos de cada período, em fração (0,1 = 10%). Cada elemento precisa ser maior ou igual a −1 (−100%, perda total).</param>
    /// <returns>Retorno acumulado do conjunto de períodos, em fração. Uma sequência vazia resulta em 0.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando algum elemento de <paramref name="retornosPorPeriodo"/> é menor que −1.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // 1,1 × 0,9 − 1 = −0,01
    /// var acumulado = MatematicaFinanceira.RetornoAcumulado(new[] { 0.1m, -0.1m }); // -0,01
    /// </code>
    /// </example>
    public static decimal RetornoAcumulado(ReadOnlySpan<decimal> retornosPorPeriodo)
    {
        try
        {
            Validar.RetornosDePeriodo(retornosPorPeriodo, nameof(retornosPorPeriodo));
            var produto = 1m;
            foreach (var retorno in retornosPorPeriodo)
                produto *= 1 + retorno;
            return produto - 1;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>
    /// Calcula a média geométrica de uma sequência de retornos periódicos (retorno médio composto por período).
    /// </summary>
    /// <remarks>
    /// G = (∏(1 + r_t))^(1/n) − 1, em que n é a quantidade de retornos.
    /// </remarks>
    /// <param name="retornosPorPeriodo">Retornos de cada período, em fração (0,1 = 10%). Não pode ser vazia; cada elemento precisa ser maior ou igual a −1 (−100%).</param>
    /// <returns>Retorno médio por período, em fração.</returns>
    /// <exception cref="System.ArgumentException">Quando <paramref name="retornosPorPeriodo"/> é vazia.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando algum elemento de <paramref name="retornosPorPeriodo"/> é menor que −1.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    public static decimal MediaGeometricaRetornos(ReadOnlySpan<decimal> retornosPorPeriodo)
    {
        try
        {
            Validar.NaoVazia(retornosPorPeriodo, nameof(retornosPorPeriodo));
            Validar.RetornosDePeriodo(retornosPorPeriodo, nameof(retornosPorPeriodo));
            var produto = 1m;
            foreach (var retorno in retornosPorPeriodo)
                produto *= 1 + retorno;
            return MatematicaDecimal.Potencia(produto, decimal.Divide(1, retornosPorPeriodo.Length)) - 1;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    #endregion

    #region Médias

    /// <summary>
    /// Calcula a média ponderada de uma lista de valores.
    /// </summary>
    /// <remarks>
    /// M = Σ(valor_i × peso_i) / Σ(peso_i).
    /// </remarks>
    /// <param name="valores">Valores a ponderar, em qualquer unidade. Não pode ser vazia.</param>
    /// <param name="pesos">Peso de cada valor, sem unidade. Precisa ter o mesmo número de elementos de <paramref name="valores"/>, nenhum elemento negativo e soma maior que zero.</param>
    /// <returns>Média ponderada, na mesma unidade de <paramref name="valores"/>.</returns>
    /// <exception cref="System.ArgumentException">Quando <paramref name="valores"/> é vazia, quando <paramref name="valores"/> e <paramref name="pesos"/> têm tamanhos diferentes ou quando a soma dos pesos não é maior que zero.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">Quando algum elemento de <paramref name="pesos"/> é negativo.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // (10 × 1 + 20 × 3) / 4 = 17,5
    /// var media = MatematicaFinanceira.MediaPonderada(new[] { 10m, 20m }, new[] { 1m, 3m }); // 17,5
    /// </code>
    /// </example>
    public static decimal MediaPonderada(ReadOnlySpan<decimal> valores, ReadOnlySpan<decimal> pesos)
    {
        try
        {
            Validar.NaoVazia(valores, nameof(valores));
            Validar.Argumento(valores.Length == pesos.Length, nameof(pesos),
                $"'{nameof(valores)}' e '{nameof(pesos)}' precisam ter o mesmo número de elementos.");
            var somaPonderada = 0m;
            var somaPesos = 0m;
            for (var i = 0; i < valores.Length; i++)
            {
                if (pesos[i] < 0)
                    throw new ArgumentOutOfRangeException(nameof(pesos), pesos[i], $"Os '{nameof(pesos)}' não podem ser negativos.");
                somaPonderada += valores[i] * pesos[i];
                somaPesos += pesos[i];
            }
            Validar.Argumento(somaPesos > 0, nameof(pesos), $"A soma dos '{nameof(pesos)}' precisa ser maior que zero.");
            return somaPonderada / somaPesos;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    #endregion
}
