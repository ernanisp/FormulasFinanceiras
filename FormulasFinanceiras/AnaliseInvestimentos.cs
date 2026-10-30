using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Avaliação de projetos e investimentos: VPL, TIR, payback, VAUE e fluxos de caixa livres.
/// </summary>
/// <remarks>
/// Os fluxos são valores em moeda, com a convenção de sinal do fluxo de caixa: saídas
/// (investimentos) negativas e entradas positivas. Os períodos são igualmente espaçados e o primeiro
/// fluxo de uma sequência está no período 0, salvo onde dito o contrário. As taxas são frações
/// (0,04 = 4%) na mesma unidade de tempo dos períodos.
/// </remarks>
public static class AnaliseInvestimentos
{
    #region Valor presente líquido

    /// <summary>Calcula o valor presente líquido de um projeto com investimento inicial e fluxos futuros.</summary>
    /// <remarks>
    /// VPL = −I + Σ FCt / (1 + k)^t, com t = 1 … n. Os fluxos são de fim de período: o primeiro fluxo
    /// de <paramref name="fluxos"/> está no período 1 e o investimento inicial está no período 0, sem
    /// desconto. Sem fluxos, o resultado é −<paramref name="investimentoInicial"/>.
    /// </remarks>
    /// <param name="investimentoInicial">Investimento no período 0, em moeda, informado como valor positivo (é subtraído).</param>
    /// <param name="fluxos">Fluxos de caixa dos períodos 1 a n, em moeda; entradas positivas e saídas negativas.</param>
    /// <param name="taxaDesconto">Taxa de desconto (k) por período, em fração (0,04 = 4%); precisa ser maior que −1.</param>
    /// <returns>O valor presente líquido, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaDesconto"/> é menor ou igual a −1 (−100%).</exception>
    /// <exception cref="System.OverflowException">O fator de desconto acumulado ou o resultado não cabe em <see cref="decimal"/> (taxa alta com muitos fluxos, ou taxa perto de −100%).</exception>
    /// <example>
    /// <code>
    /// // −100 + 110 / 1,1 = 0
    /// decimal vpl = AnaliseInvestimentos.VPL(100m, new[] { 110m }, 0.1m); // 0
    /// </code>
    /// </example>
    public static decimal VPL(decimal investimentoInicial, ReadOnlySpan<decimal> fluxos, decimal taxaDesconto)
    {
        Validar.TaxaComposta(taxaDesconto);

        // Fator de desconto acumulado período a período: (1 + i)^t = (1 + i)^(t−1) · (1 + i).
        // O fator pode estourar (taxa alta) ou arredondar para zero (taxa perto de −100%); nos dois casos
        // o decimal não representa o resultado.
        var fatorAcumulado = 1m;
        var somaDescontada = 0m;
        try
        {
            foreach (var fluxo in fluxos)
            {
                fatorAcumulado *= 1 + taxaDesconto;
                somaDescontada += fluxo / fatorAcumulado;
            }
        }
        catch (Exception ex) when (ex is OverflowException or DivideByZeroException)
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
        return -investimentoInicial + somaDescontada;
    }

    #endregion

    #region Taxa interna de retorno

    /// <summary>Calcula a taxa interna de retorno de fluxos em períodos igualmente espaçados (Excel <c>TIR</c>).</summary>
    /// <remarks>
    /// A TIR é a taxa r que zera o valor presente: 0 = Σ FCt / (1 + r)^t, com t = 0 … n. O primeiro
    /// fluxo está no período 0. Com mais de uma raiz (fluxos que trocam de sinal mais de
    /// uma vez), devolve a encontrada a partir do <paramref name="chute"/>, depois a menor da varredura.
    /// O cálculo iterativo usa double (~15 dígitos).
    /// </remarks>
    /// <param name="fluxos">Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores, com ao menos um positivo e um negativo.</param>
    /// <param name="chute">Estimativa inicial da taxa, em fração por período (0,1 = 10%).</param>
    /// <returns>A taxa interna de retorno por período, em fração (0,1 = 10%).</returns>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> tem menos de dois valores, não tem ao menos um positivo e um negativo, ou a taxa não converge para esses fluxos.</exception>
    /// <example>
    /// <code>
    /// decimal tir = Math.Round(AnaliseInvestimentos.TIR(new[] { -100m, 110m }), 12); // 0,10
    /// </code>
    /// </example>
    public static decimal TIR(ReadOnlySpan<decimal> fluxos, decimal chute = 0.1m)
    {
        ValidarFluxosDeSinaisOpostos(fluxos);
        var expoentes = new double[fluxos.Length];
        for (var t = 0; t < expoentes.Length; t++)
            expoentes[t] = t;
        return MatematicaDecimal.ParaDecimal(ResolverTaxa(ParaDouble(fluxos), expoentes, (double)chute));
    }

    /// <summary>Calcula a taxa interna de retorno modificada (Excel <c>MTIR</c>).</summary>
    /// <remarks>
    /// TIRM = (VF dos positivos / −VP dos negativos)^(1/n) − 1, com n = número de fluxos − 1.
    /// Desconta os fluxos negativos à <paramref name="taxaFinanciamento"/> até o período 0 e capitaliza
    /// os positivos à <paramref name="taxaReinvestimento"/> até o último período.
    /// </remarks>
    /// <param name="fluxos">Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores, com ao menos um positivo e um negativo.</param>
    /// <param name="taxaFinanciamento">Taxa por período, em fração (0,1 = 10%), que desconta os fluxos negativos; precisa ser maior que −1.</param>
    /// <param name="taxaReinvestimento">Taxa por período, em fração (0,12 = 12%), que capitaliza os fluxos positivos; precisa ser maior que −1.</param>
    /// <returns>A taxa interna de retorno modificada por período, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaFinanciamento"/> ou <paramref name="taxaReinvestimento"/> é menor ou igual a −1 (−100%).</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> tem menos de dois valores ou não tem ao menos um positivo e um negativo.</exception>
    /// <exception cref="System.OverflowException">Um fator de desconto ou de capitalização não cabe em <see cref="decimal"/> (taxa perto de −100% ou muito alta, com muitos fluxos).</exception>
    /// <example>
    /// <code>
    /// decimal tirm = Math.Round(AnaliseInvestimentos.TIRM(new[] { -100m, 0m, 121m }, 0.3m, 0.4m), 12); // 0,10
    /// </code>
    /// </example>
    public static decimal TIRM(ReadOnlySpan<decimal> fluxos, decimal taxaFinanciamento, decimal taxaReinvestimento)
    {
        Validar.TaxaComposta(taxaFinanciamento);
        Validar.TaxaComposta(taxaReinvestimento);
        ValidarFluxosDeSinaisOpostos(fluxos);

        var ultimo = fluxos.Length - 1;
        var valorFuturoPositivos = 0m;
        var valorPresenteNegativos = 0m;
        try
        {
            for (var t = 0; t <= ultimo; t++)
            {
                if (fluxos[t] > 0)
                    valorFuturoPositivos += fluxos[t] * MatematicaDecimal.Potencia(1 + taxaReinvestimento, ultimo - t);
                else if (fluxos[t] < 0)
                    valorPresenteNegativos += fluxos[t] / MatematicaDecimal.Potencia(1 + taxaFinanciamento, t);
            }
            return MatematicaDecimal.Potencia(valorFuturoPositivos / -valorPresenteNegativos, 1m / ultimo) - 1;
        }
        catch (DivideByZeroException ex)
        {
            // Fator de desconto que arredonda para zero (taxa de financiamento perto de −100%).
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula o valor presente líquido de fluxos em datas quaisquer, base de 365 dias corridos (Excel <c>XVPL</c>).</summary>
    /// <remarks>
    /// XVPL = Σ FCi / (1 + k)^((di − d0) / 365). O primeiro fluxo (na primeira data) não é descontado.
    /// Nenhuma data pode ser anterior à primeira.
    /// </remarks>
    /// <param name="fluxos">Fluxos de caixa, em moeda; entradas positivas e saídas negativas. Não pode ser vazio.</param>
    /// <param name="datas">Data de cada fluxo, na mesma ordem e com o mesmo tamanho de <paramref name="fluxos"/>.</param>
    /// <param name="taxaAnual">Taxa de desconto anual, em fração (0,09 = 9%); precisa ser maior que −1.</param>
    /// <returns>O valor presente líquido na primeira data, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaAnual"/> é menor ou igual a −1 (−100%).</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> é vazio, <paramref name="fluxos"/> e <paramref name="datas"/> têm tamanhos diferentes, ou alguma data é anterior à primeira.</exception>
    /// <exception cref="System.OverflowException">O fator de desconto não cabe em <see cref="decimal"/> (taxa perto de −100% com datas distantes).</exception>
    /// <example>
    /// <code>
    /// var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) }; // 365 dias
    /// decimal valor = AnaliseInvestimentos.XVPL(new[] { -100m, 110m }, datas, 0.1m); // 0
    /// </code>
    /// </example>
    public static decimal XVPL(ReadOnlySpan<decimal> fluxos, ReadOnlySpan<DateOnly> datas, decimal taxaAnual)
    {
        try
        {
            Validar.TaxaComposta(taxaAnual);
            var anos = AnosDesdeAPrimeiraData(fluxos, datas);
            var valor = 0m;
            for (var i = 0; i < fluxos.Length; i++)
                valor += MatematicaDecimal.DividirPorFator(fluxos[i], MatematicaDecimal.Potencia(1 + taxaAnual, anos[i]));
            return valor;
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula a taxa interna de retorno anual de fluxos em datas quaisquer, base de 365 dias corridos (Excel <c>XTIR</c>).</summary>
    /// <remarks>
    /// É a taxa anual r que zera 0 = Σ FCi / (1 + r)^((di − d0) / 365). O primeiro fluxo (na primeira data)
    /// não é descontado. Com mais de uma raiz, vale a regra de <see cref="TIR"/>. O cálculo iterativo
    /// usa double (~15 dígitos).
    /// </remarks>
    /// <param name="fluxos">Fluxos de caixa, em moeda; precisa ter ao menos dois valores, com ao menos um positivo e um negativo.</param>
    /// <param name="datas">Data de cada fluxo, na mesma ordem e com o mesmo tamanho de <paramref name="fluxos"/>.</param>
    /// <param name="chute">Estimativa inicial da taxa anual, em fração (0,1 = 10%).</param>
    /// <returns>A taxa interna de retorno anual, em fração (0,1 = 10%).</returns>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> tem menos de dois valores ou não tem ao menos um positivo e um negativo, os tamanhos de <paramref name="fluxos"/> e <paramref name="datas"/> diferem, alguma data é anterior à primeira, ou a taxa não converge para esses fluxos.</exception>
    /// <example>
    /// <code>
    /// var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) }; // 365 dias
    /// decimal taxa = Math.Round(AnaliseInvestimentos.XTIR(new[] { -100m, 108m }, datas), 12); // 0,08
    /// </code>
    /// </example>
    public static decimal XTIR(ReadOnlySpan<decimal> fluxos, ReadOnlySpan<DateOnly> datas, decimal chute = 0.1m)
    {
        ValidarFluxosDeSinaisOpostos(fluxos);
        var anos = AnosDesdeAPrimeiraData(fluxos, datas);
        var expoentes = new double[anos.Length];
        for (var i = 0; i < anos.Length; i++)
            expoentes[i] = (double)anos[i];
        return MatematicaDecimal.ParaDecimal(ResolverTaxa(ParaDouble(fluxos), expoentes, (double)chute));
    }

    private static void ValidarFluxosDeSinaisOpostos(ReadOnlySpan<decimal> fluxos)
    {
        Validar.Argumento(fluxos.Length >= 2, nameof(fluxos), $"Os '{nameof(fluxos)}' precisam ter pelo menos dois valores.");
        var temPositivo = false;
        var temNegativo = false;
        foreach (var fluxo in fluxos)
        {
            temPositivo |= fluxo > 0;
            temNegativo |= fluxo < 0;
        }
        Validar.Argumento(temPositivo && temNegativo, nameof(fluxos),
            $"Os '{nameof(fluxos)}' precisam ter ao menos um valor positivo e um negativo; senão a taxa interna de retorno não existe.");
    }

    private static decimal[] AnosDesdeAPrimeiraData(ReadOnlySpan<decimal> fluxos, ReadOnlySpan<DateOnly> datas)
    {
        Validar.Argumento(fluxos.Length > 0, nameof(fluxos), $"Os '{nameof(fluxos)}' não podem ser vazios.");
        Validar.Argumento(fluxos.Length == datas.Length, nameof(datas),
            $"'{nameof(fluxos)}' e '{nameof(datas)}' precisam ter o mesmo tamanho.");
        var anos = new decimal[datas.Length];
        for (var i = 0; i < datas.Length; i++)
        {
            var dias = datas[i].DayNumber - datas[0].DayNumber;
            Validar.Argumento(dias >= 0, nameof(datas), $"Nenhuma data pode ser anterior à primeira (posição {i}).");
            anos[i] = dias / 365m;
        }
        return anos;
    }

    private static double[] ParaDouble(ReadOnlySpan<decimal> valores)
    {
        var resultado = new double[valores.Length];
        for (var i = 0; i < resultado.Length; i++)
            resultado[i] = (double)valores[i];
        return resultado;
    }

    // Raiz de Σ f·(1 + r)^−e: Newton a partir do chute; se falhar, varredura por mudança de sinal e bisseção.
    private static double ResolverTaxa(double[] fluxos, double[] expoentes, double chute)
    {
        double Valor(double taxa)
        {
            var soma = 0.0;
            for (var i = 0; i < fluxos.Length; i++)
                soma += fluxos[i] * Math.Pow(1 + taxa, -expoentes[i]);
            return soma;
        }

        double Derivada(double taxa)
        {
            var soma = 0.0;
            for (var i = 0; i < fluxos.Length; i++)
                soma -= expoentes[i] * fluxos[i] * Math.Pow(1 + taxa, -expoentes[i] - 1);
            return soma;
        }

        var r = chute;
        for (var iteracao = 0; iteracao < 100 && r > -1; iteracao++)
        {
            var derivada = Derivada(r);
            if (derivada == 0 || double.IsNaN(derivada) || double.IsInfinity(derivada))
                break;
            var proxima = r - Valor(r) / derivada;
            if (double.IsNaN(proxima) || double.IsInfinity(proxima))
                break;
            if (Math.Abs(proxima - r) < 1e-14)
                return proxima;
            r = proxima;
        }

        double[] grade = [-0.999999, -0.99, -0.9, -0.5, -0.2, -0.1, 0, 0.05, 0.1, 0.25, 0.5, 1, 2, 5, 10, 100, 1e3, 1e4, 1e6];
        // Em fluxos longos o valor perto de −1 ou em taxas altas estoura para ∞ − ∞ = NaN: esses pontos
        // não servem de limite do intervalo e ficam de fora da varredura.
        double? anterior = null;
        var valorAnterior = 0.0;
        foreach (var atual in grade)
        {
            var valorAtual = Valor(atual);
            if (!double.IsFinite(valorAtual))
                continue;
            if (anterior is { } pontoAnterior)
            {
                if (valorAnterior == 0)
                    return pontoAnterior;
                if (Math.Sign(valorAnterior) != Math.Sign(valorAtual))
                {
                    double baixo = pontoAnterior, alto = atual, valorBaixo = valorAnterior;
                    var finito = true;
                    for (var i = 0; i < 200 && finito; i++)
                    {
                        var meio = (baixo + alto) / 2;
                        var valorMeio = Valor(meio);
                        if (!double.IsFinite(valorMeio))
                        {
                            finito = false;
                        }
                        else if (Math.Sign(valorMeio) == Math.Sign(valorBaixo))
                        {
                            baixo = meio;
                            valorBaixo = valorMeio;
                        }
                        else
                        {
                            alto = meio;
                        }
                    }
                    if (finito)
                        return (baixo + alto) / 2;
                }
            }
            anterior = atual;
            valorAnterior = valorAtual;
        }
        throw new ArgumentException("A taxa interna de retorno não converge para esses fluxos.", nameof(fluxos));
    }

    #endregion

    #region Payback

    /// <summary>Calcula o payback simples de fluxos irregulares, em períodos, com interpolação linear.</summary>
    /// <remarks>
    /// É o tempo até o fluxo acumulado deixar de ser negativo. O primeiro fluxo (período 0) é o
    /// investimento. Dentro do período t em que o acumulado passa a ser não negativo, interpola
    /// linearmente: Payback = (t − 1) + |acumulado em t − 1| / FCt. Se o primeiro fluxo já é maior ou
    /// igual a zero, devolve 0. Devolve <c>null</c> se o acumulado nunca fica não negativo.
    /// </remarks>
    /// <param name="fluxos">Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores.</param>
    /// <returns>O payback em número de períodos (fracionário), ou <c>null</c> se o projeto nunca se paga.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> tem menos de dois valores.</exception>
    /// <example>
    /// <code>
    /// // acumulado: −1000, −700, −300, +200 → 2 + 300 / 500
    /// decimal? payback = AnaliseInvestimentos.Payback(new[] { -1000m, 300m, 400m, 500m }); // 2,6
    /// decimal? nunca = AnaliseInvestimentos.Payback(new[] { -1000m, 100m, 100m });         // null
    /// </code>
    /// </example>
    public static decimal? Payback(ReadOnlySpan<decimal> fluxos) => PaybackAcumulado(fluxos, 0m);

    /// <summary>Calcula o payback descontado de fluxos irregulares, em períodos, com interpolação linear.</summary>
    /// <remarks>
    /// Como <see cref="Payback"/>, com cada fluxo trazido a valor presente: FCt / (1 + k)^t. A
    /// interpolação linear usa o fluxo descontado do período em que o acumulado vira não negativo.
    /// Com taxa zero, é igual ao payback simples. Devolve <c>null</c> se o projeto nunca se paga.
    /// </remarks>
    /// <param name="fluxos">Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores.</param>
    /// <param name="taxaDesconto">Taxa de desconto por período, em fração (0,1 = 10%); precisa ser maior que −1.</param>
    /// <returns>O payback descontado em número de períodos (fracionário), ou <c>null</c> se o projeto nunca se paga.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaDesconto"/> é menor ou igual a −1 (−100%).</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fluxos"/> tem menos de dois valores.</exception>
    /// <example>
    /// <code>
    /// // acumulado descontado: −100, −45,4545, +4,1322 → 1 + 45,4545 / 49,5868
    /// decimal? payback = AnaliseInvestimentos.PaybackDescontado(new[] { -100m, 60m, 60m }, 0.10m); // ≈ 1,9167
    /// </code>
    /// </example>
    public static decimal? PaybackDescontado(ReadOnlySpan<decimal> fluxos, decimal taxaDesconto)
    {
        Validar.TaxaComposta(taxaDesconto);
        return PaybackAcumulado(fluxos, taxaDesconto);
    }

    private static decimal? PaybackAcumulado(ReadOnlySpan<decimal> fluxos, decimal taxa)
    {
        Validar.Argumento(fluxos.Length >= 2, nameof(fluxos), $"Os '{nameof(fluxos)}' precisam ter pelo menos dois valores.");
        var acumulado = 0m;
        for (var t = 0; t < fluxos.Length; t++)
        {
            var valor = taxa == 0 ? fluxos[t] : fluxos[t] / MatematicaDecimal.Potencia(1 + taxa, t);
            var anterior = acumulado;
            acumulado += valor;
            if (t > 0 && acumulado >= 0 && anterior < 0)
                return (t - 1) + (-anterior / valor);
            if (t == 0 && acumulado >= 0)
                return 0m;
        }
        return null;
    }

    /// <summary>Calcula o payback simples de um investimento com fluxo constante por período.</summary>
    /// <remarks>
    /// Payback = I / F, em períodos (fracionário, sem arredondar para períodos inteiros).
    /// </remarks>
    /// <param name="investimentoInicial">Investimento inicial (I), em moeda.</param>
    /// <param name="fluxoPorPeriodo">Fluxo de caixa constante (F) por período, em moeda; precisa ser maior que zero.</param>
    /// <returns>O payback em número de períodos.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="fluxoPorPeriodo"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// decimal periodos = AnaliseInvestimentos.PaybackSimplesFluxoConstante(1000m, 250m); // 4
    /// </code>
    /// </example>
    public static decimal PaybackSimplesFluxoConstante(decimal investimentoInicial, decimal fluxoPorPeriodo)
    {
        ValidarFluxoPositivo(fluxoPorPeriodo);
        return investimentoInicial / fluxoPorPeriodo;
    }

    // Limite de ln(1/(1 − I·r/F))/ln(1 + r) quando r → 0: o payback simples, I/F.

    /// <summary>Calcula o payback descontado de um investimento com fluxo constante por período, por fórmula fechada.</summary>
    /// <remarks>
    /// Payback = ln(1 / (1 − I × i / F)) / ln(1 + i), em períodos (fracionário). Com taxa zero, vale o
    /// payback simples I / F (limite quando i tende a 0). Se I × i ≥ F, o fluxo não cobre os juros do
    /// investimento e o projeto nunca se paga: a chamada falha em vez de devolver <c>null</c>.
    /// </remarks>
    /// <param name="investimentoInicial">Investimento inicial (I), em moeda.</param>
    /// <param name="taxaDesconto">Taxa de desconto (i) por período, em fração (0,1 = 10%); precisa ser maior que −1.</param>
    /// <param name="fluxoPorPeriodo">Fluxo de caixa constante (F) por período, em moeda; precisa ser maior que zero.</param>
    /// <returns>O payback descontado em número de períodos.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaDesconto"/> é menor ou igual a −1 (−100%), ou <paramref name="fluxoPorPeriodo"/> é menor ou igual a zero.</exception>
    /// <exception cref="System.ArgumentException">Com taxa diferente de zero, <paramref name="investimentoInicial"/> × <paramref name="taxaDesconto"/> não é menor que <paramref name="fluxoPorPeriodo"/>: o projeto nunca se paga.</exception>
    /// <example>
    /// <code>
    /// // taxa zero: igual ao payback simples, 1000 / 250
    /// decimal periodos = AnaliseInvestimentos.PaybackDescontadoFluxoConstante(1000m, 0m, 250m); // 4
    /// </code>
    /// </example>
    public static decimal PaybackDescontadoFluxoConstante(decimal investimentoInicial, decimal taxaDesconto, decimal fluxoPorPeriodo)
    {
        Validar.TaxaComposta(taxaDesconto);
        ValidarFluxoPositivo(fluxoPorPeriodo);
        if (taxaDesconto == 0)
            return PaybackSimplesFluxoConstante(investimentoInicial, fluxoPorPeriodo);
        Validar.Argumento(investimentoInicial * taxaDesconto < fluxoPorPeriodo, nameof(fluxoPorPeriodo),
            $"O '{nameof(fluxoPorPeriodo)}' não cobre os juros do investimento (I·i ≥ F): o projeto nunca se paga.");
        return MatematicaDecimal.ParaDecimal(Math.Log(1 / (1 - (((double)investimentoInicial * (double)taxaDesconto) / (double)fluxoPorPeriodo))))
               / MatematicaDecimal.ParaDecimal(Math.Log(1 + (double)taxaDesconto));
    }

    private static void ValidarFluxoPositivo(decimal fluxoPorPeriodo)
    {
        if (fluxoPorPeriodo <= 0)
            throw new ArgumentOutOfRangeException(nameof(fluxoPorPeriodo), fluxoPorPeriodo,
                $"O '{nameof(fluxoPorPeriodo)}' precisa ser maior que zero; com fluxo nulo ou negativo o projeto nunca se paga.");
    }

    #endregion

    #region Fluxo de caixa livre e valor anual uniforme

    /// <summary>Calcula o valor anual uniforme equivalente (VAUE) de um projeto a partir do seu VPL.</summary>
    /// <remarks>
    /// VAUE = VPL × i / (1 − (1 + i)^−n): a parcela constante de fim de período que, em n períodos,
    /// tem valor presente igual ao VPL. Com taxa zero, VAUE = VPL / n. Apesar do nome, o período é o
    /// da taxa informada (anual só se a taxa for anual).
    /// </remarks>
    /// <param name="vpl">Valor presente líquido do projeto, em moeda.</param>
    /// <param name="taxaPorPeriodo">Taxa de desconto por período, em fração (0,1 = 10%); precisa ser maior que −1.</param>
    /// <param name="numeroPeriodos">Número de períodos do projeto; precisa ser maior que zero.</param>
    /// <returns>O valor uniforme equivalente por período, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="taxaPorPeriodo"/> é menor ou igual a −1 (−100%), ou <paramref name="numeroPeriodos"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // taxa zero: 1000 / 4
    /// decimal vaue = AnaliseInvestimentos.ValorAnualUniformeEquivalente(1000m, 0m, 4m); // 250
    /// </code>
    /// </example>
    public static decimal ValorAnualUniformeEquivalente(decimal vpl, decimal taxaPorPeriodo, decimal numeroPeriodos) =>
        MatematicaFinanceira.PagamentoPorValorPresente(vpl, taxaPorPeriodo, numeroPeriodos);

    /// <summary>Calcula o fluxo de caixa livre para o acionista (FCFE).</summary>
    /// <remarks>
    /// FCFE = Lucro líquido + Depreciação e amortização − Variação do capital de giro − CAPEX + Captação líquida.
    /// Uma variação positiva do capital de giro (aumento da necessidade de capital) reduz o fluxo; a
    /// captação líquida é a dívida nova menos as amortizações. Nenhum argumento é validado: valores
    /// negativos são legítimos.
    /// </remarks>
    /// <param name="lucroLiquido">Lucro líquido do período, em moeda.</param>
    /// <param name="depreciacaoAmortizacao">Depreciação e amortização do período, em moeda (despesa não caixa somada de volta).</param>
    /// <param name="capex">Investimento em ativos fixos do período (CAPEX), em moeda, como valor positivo.</param>
    /// <param name="variacaoCapitalGiro">Variação do capital de giro no período, em moeda; positiva quando aumenta.</param>
    /// <param name="captacaoLiquida">Captação líquida de dívida no período (novas dívidas menos amortizações), em moeda.</param>
    /// <returns>O fluxo de caixa livre do acionista, em moeda.</returns>
    /// <example>
    /// <code>
    /// // 100 + 20 − 10 − 30 + 5
    /// decimal fcfe = AnaliseInvestimentos.FluxoCaixaLivreAcionista(100m, 20m, 30m, 10m, 5m); // 85
    /// </code>
    /// </example>
    public static decimal FluxoCaixaLivreAcionista(decimal lucroLiquido, decimal depreciacaoAmortizacao, decimal capex, decimal variacaoCapitalGiro, decimal captacaoLiquida) =>
        lucroLiquido + depreciacaoAmortizacao - variacaoCapitalGiro - capex + captacaoLiquida;

    /// <summary>Calcula o fluxo de caixa livre para a empresa (FCFF).</summary>
    /// <remarks>
    /// FCFF = EBIT × (1 − alíquota) + Depreciação e amortização − CAPEX − Variação do capital de giro.
    /// Uma variação positiva do capital de giro reduz o fluxo. Nenhum argumento é validado: valores
    /// negativos são legítimos.
    /// </remarks>
    /// <param name="ebit">Resultado operacional antes de juros e impostos (EBIT), em moeda.</param>
    /// <param name="aliquotaImposto">Alíquota de imposto sobre o EBIT, em fração (0,25 = 25%).</param>
    /// <param name="depreciacaoAmortizacao">Depreciação e amortização do período, em moeda (despesa não caixa somada de volta).</param>
    /// <param name="capex">Investimento em ativos fixos do período (CAPEX), em moeda, como valor positivo.</param>
    /// <param name="variacaoCapitalGiro">Variação do capital de giro no período, em moeda; positiva quando aumenta.</param>
    /// <returns>O fluxo de caixa livre da empresa, em moeda.</returns>
    /// <example>
    /// <code>
    /// // 100 × (1 − 0,25) + 20 − 30 − 10
    /// decimal fcff = AnaliseInvestimentos.FluxoCaixaLivreEmpresa(100m, 0.25m, 20m, 30m, 10m); // 55
    /// </code>
    /// </example>
    public static decimal FluxoCaixaLivreEmpresa(decimal ebit, decimal aliquotaImposto, decimal depreciacaoAmortizacao, decimal capex, decimal variacaoCapitalGiro) =>
        ebit * (1 - aliquotaImposto) + depreciacaoAmortizacao - capex - variacaoCapitalGiro;

    #endregion

    #region Custo de capital

    /// <summary>Calcula o custo médio ponderado de capital (WACC).</summary>
    /// <remarks>
    /// WACC = E / (E + D) × Ke + D / (E + D) × Kd × (1 − alíquota). Os pesos são os valores de
    /// capital próprio (E) e de dívida (D), de preferência a valor de mercado. O fator (1 − alíquota)
    /// desconta o benefício fiscal dos juros, que são dedutíveis; a alíquota é a da empresa e fica a
    /// cargo de quem chama. É a taxa que desconta o <see cref="FluxoCaixaLivreEmpresa"/> no valuation.
    /// O custo do capital próprio pode vir do <see cref="Acoes.CAPM"/>.
    /// </remarks>
    /// <param name="valorCapitalProprio">Valor do capital próprio (E), em moeda; não pode ser negativo.</param>
    /// <param name="valorDivida">Valor da dívida onerosa (D), em moeda; não pode ser negativo.</param>
    /// <param name="custoCapitalProprio">Custo do capital próprio (Ke), em fração (0,15 = 15%).</param>
    /// <param name="custoDivida">Custo da dívida antes do imposto (Kd), em fração (0,10 = 10%).</param>
    /// <param name="aliquotaImposto">Alíquota de imposto sobre o lucro que os juros reduzem, em fração (0,34 = 34%).</param>
    /// <returns>O custo médio ponderado de capital, em fração (0,1164 = 11,64%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="valorCapitalProprio"/> ou <paramref name="valorDivida"/> é negativo.</exception>
    /// <exception cref="System.ArgumentException">A soma de <paramref name="valorCapitalProprio"/> e <paramref name="valorDivida"/> é zero (parâmetro <c>valorDivida</c>).</exception>
    /// <example>
    /// <code>
    /// // 600 / 1000 × 15% + 400 / 1000 × 10% × (1 − 34%)
    /// decimal wacc = AnaliseInvestimentos.WACC(600m, 400m, 0.15m, 0.10m, 0.34m); // 0,1164
    /// </code>
    /// </example>
    public static decimal WACC(decimal valorCapitalProprio, decimal valorDivida, decimal custoCapitalProprio, decimal custoDivida, decimal aliquotaImposto)
    {
        Validar.NaoNegativo(valorCapitalProprio);
        Validar.NaoNegativo(valorDivida);
        var total = valorCapitalProprio + valorDivida;
        Validar.Argumento(total != 0, nameof(valorDivida),
            $"A soma '{nameof(valorCapitalProprio)}' + '{nameof(valorDivida)}' não pode ser zero.");
        return valorCapitalProprio / total * custoCapitalProprio
               + valorDivida / total * custoDivida * (1 - aliquotaImposto);
    }

    #endregion
}
