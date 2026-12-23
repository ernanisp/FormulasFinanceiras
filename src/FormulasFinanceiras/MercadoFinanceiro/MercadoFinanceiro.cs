using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Inflação, taxa real, prêmio de risco, spread, valor de cota, volatilidade, covariância, correlação e índice de Sharpe.
/// </summary>
/// <remarks>
/// Taxas e variações são sempre frações (0,05 = 5%); valores em moeda.
/// </remarks>
public static class MercadoFinanceiro
{
    #region Inflação e correção por índice

    /// <summary>Calcula a taxa de inflação entre dois números-índice.</summary>
    /// <remarks>Taxa de inflação = (número-índice final − número-índice inicial) / número-índice inicial.</remarks>
    /// <param name="numeroIndiceInicial">Número-índice no início do período, adimensional.</param>
    /// <param name="numeroIndiceFinal">Número-índice no fim do período, adimensional.</param>
    /// <returns>Taxa de inflação do período, em fração (0,10 = 10%).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="numeroIndiceInicial"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var inflacao = MercadoFinanceiro.TaxaInflacao(100m, 110m); // 0,10
    /// </code>
    /// </example>
    public static decimal TaxaInflacao(decimal numeroIndiceInicial, decimal numeroIndiceFinal)
    {
        Validar.DiferenteDeZero(numeroIndiceInicial);
        return MatematicaFinanceira.VariacaoPercentual(numeroIndiceInicial, numeroIndiceFinal);
    }

    /// <summary>Calcula a taxa real de juros descontando a inflação da taxa nominal.</summary>
    /// <remarks>
    /// Taxa real = (1 + taxa nominal) / (1 + taxa de inflação) − 1 (equação de Fisher, forma exata,
    /// e não a aproximação taxa nominal − inflação). Nominal e inflação devem estar no mesmo período.
    /// </remarks>
    /// <param name="taxaNominal">Taxa nominal do período, em fração (0,10 = 10%).</param>
    /// <param name="taxaInflacao">Taxa de inflação do mesmo período, em fração (0,05 = 5%).</param>
    /// <returns>Taxa real do período, em fração.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="taxaNominal"/> ou <paramref name="taxaInflacao"/> é menor ou igual a −100% (−1).
    /// </exception>
    /// <example>
    /// <code>
    /// var real = MercadoFinanceiro.TaxaReal(0.10m, 0.10m); // 0
    /// </code>
    /// </example>
    public static decimal TaxaReal(decimal taxaNominal, decimal taxaInflacao)
    {
        Validar.TaxaComposta(taxaNominal);
        Validar.TaxaComposta(taxaInflacao);
        return ((1 + taxaNominal) / (1 + taxaInflacao)) - 1;
    }

    /// <summary>Corrige um valor por uma sequência de variações de índice (por exemplo, o IPCA mensal).</summary>
    /// <remarks>
    /// Valor corrigido = valor × (1 + retorno acumulado), em que o retorno acumulado é
    /// Π(1 + variação) − 1 sobre todos os períodos. Uma sequência vazia devolve o valor original.
    /// </remarks>
    /// <param name="valor">Valor a corrigir, em moeda.</param>
    /// <param name="variacoesPorPeriodo">Variação do índice em cada período, em fração (0,01 = 1%).</param>
    /// <returns>Valor corrigido, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Alguma variação em <paramref name="variacoesPorPeriodo"/> é menor que −100% (−1).</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// var corrigido = MercadoFinanceiro.CorrigirPorVariacoes(1000m, new[] { 0.01m, 0.02m }); // 1030,2
    /// </code>
    /// </example>
    public static decimal CorrigirPorVariacoes(decimal valor, ReadOnlySpan<decimal> variacoesPorPeriodo)
    {
        try
        {
            return 
                valor * (1 + MatematicaFinanceira.RetornoAcumulado(variacoesPorPeriodo));
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Corrige um valor pela razão entre o número-índice final e o inicial.</summary>
    /// <remarks>Valor corrigido = valor × (número-índice final / número-índice inicial).</remarks>
    /// <param name="valor">Valor a corrigir, em moeda.</param>
    /// <param name="numeroIndiceInicial">Número-índice na data-base do valor, adimensional.</param>
    /// <param name="numeroIndiceFinal">Número-índice na data de correção, adimensional.</param>
    /// <returns>Valor corrigido, em moeda.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="numeroIndiceInicial"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var corrigido = MercadoFinanceiro.CorrigirPorNumeroIndice(1000m, 100m, 110m); // 1100
    /// </code>
    /// </example>
    public static decimal CorrigirPorNumeroIndice(decimal valor, decimal numeroIndiceInicial, decimal numeroIndiceFinal)
    {
        Validar.DiferenteDeZero(numeroIndiceInicial);
        return valor * (numeroIndiceFinal / numeroIndiceInicial);
    }

    #endregion

    #region Prêmio de risco, spread e cota

    /// <summary>Calcula o prêmio de risco de um ativo.</summary>
    /// <remarks>Prêmio de risco = retorno do ativo − taxa livre de risco. Não valida os argumentos.</remarks>
    /// <param name="retornoAtivo">Retorno do ativo, em fração (0,12 = 12%).</param>
    /// <param name="taxaLivreRisco">Taxa livre de risco do mesmo período, em fração (0,04 = 4%).</param>
    /// <returns>Prêmio de risco, em fração (0,08 = 8%).</returns>
    /// <example>
    /// <code>
    /// var premio = MercadoFinanceiro.PremioRisco(0.12m, 0.04m); // 0,08
    /// </code>
    /// </example>
    public static decimal PremioRisco(decimal retornoAtivo, decimal taxaLivreRisco) => retornoAtivo - taxaLivreRisco;

    /// <summary>Calcula o spread entre as melhores ofertas de venda e de compra (bid-ask).</summary>
    /// <remarks>Spread = melhor oferta de venda − melhor oferta de compra. Mede o custo implícito de negociar o ativo. Não valida os argumentos.</remarks>
    /// <param name="melhorOfertaCompra">Melhor preço de compra (bid), em moeda.</param>
    /// <param name="melhorOfertaVenda">Melhor preço de venda (ask), em moeda.</param>
    /// <returns>Spread, em moeda.</returns>
    /// <example>
    /// <code>
    /// var spread = MercadoFinanceiro.SpreadCompraVenda(9.98m, 10.02m); // 0,04
    /// </code>
    /// </example>
    public static decimal SpreadCompraVenda(decimal melhorOfertaCompra, decimal melhorOfertaVenda) =>
        melhorOfertaVenda - melhorOfertaCompra;

    /// <summary>Calcula o valor da cota de um fundo.</summary>
    /// <remarks>Valor da cota = (ativos − passivos) / número de cotas, isto é, o patrimônio líquido do fundo por cota.</remarks>
    /// <param name="ativos">Valor dos ativos do fundo, em moeda.</param>
    /// <param name="passivos">Valor dos passivos do fundo, em moeda.</param>
    /// <param name="numeroCotas">Número de cotas em circulação, em unidades.</param>
    /// <returns>Valor da cota, em moeda por cota.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="numeroCotas"/> é zero.</exception>
    /// <example>
    /// <code>
    /// var cota = MercadoFinanceiro.ValorCota(1100m, 100m, 500m); // 2
    /// </code>
    /// </example>
    public static decimal ValorCota(decimal ativos, decimal passivos, decimal numeroCotas)
    {
        Validar.DiferenteDeZero(numeroCotas);
        return (ativos - passivos) / numeroCotas;
    }

    #endregion

    #region Risco e retorno

    /// <summary>Calcula a volatilidade de uma série de retornos: o desvio padrão amostral.</summary>
    /// <remarks>
    /// <c>σ = √(Σ (r_t − r̄)² / (n − 1))</c>, o desvio padrão amostral, como a função DESVPAD.A do
    /// Excel. Sai na unidade de período dos retornos (retornos diários dão volatilidade diária); para
    /// anualizar, use <see cref="AnualizarVolatilidade"/>.
    /// </remarks>
    /// <param name="retornos">Retornos de cada período, em fração (0,01 = 1%). Precisa ter pelo menos dois valores.</param>
    /// <returns>A volatilidade por período, em fração (0,02 = 2%).</returns>
    /// <exception cref="System.ArgumentException"><paramref name="retornos"/> tem menos de dois valores.</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // média 4%; desvios de −2, 0 e +2 pontos: √((0,0004 + 0 + 0,0004) / 2)
    /// var volatilidade = MercadoFinanceiro.Volatilidade(new[] { 0.02m, 0.04m, 0.06m }); // 0,02
    /// </code>
    /// </example>
    public static decimal Volatilidade(ReadOnlySpan<decimal> retornos)
    {
        try
        {
            Validar.Argumento(retornos.Length >= 2, nameof(retornos),
                $"Os '{nameof(retornos)}' precisam ter pelo menos dois valores para o desvio padrão amostral.");
            var media = Media(retornos);
            var somaQuadrados = 0m;
            foreach (var retorno in retornos)
                somaQuadrados += (retorno - media) * (retorno - media);
            return MatematicaDecimal.RaizQuadrada(somaQuadrados / (retornos.Length - 1));
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Converte a volatilidade de um período para a anual, pela raiz do número de períodos.</summary>
    /// <remarks>
    /// <c>σ_anual = σ_período × √(períodos por ano)</c>. Supõe retornos independentes entre os
    /// períodos. Use 252 para retornos diários em dias úteis, 12 para mensais.
    /// </remarks>
    /// <param name="volatilidadePorPeriodo">Volatilidade de um período, em fração; não pode ser negativa.</param>
    /// <param name="periodosPorAno">Quantidade de períodos em um ano (252, 12…); precisa ser maior que zero.</param>
    /// <returns>A volatilidade anual, em fração (0,20 = 20% a.a.).</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="volatilidadePorPeriodo"/> é negativa, ou <paramref name="periodosPorAno"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// // 1% ao mês × √12
    /// var anual = Math.Round(MercadoFinanceiro.AnualizarVolatilidade(0.01m, 12m), 6); // 0,034641
    /// </code>
    /// </example>
    public static decimal AnualizarVolatilidade(decimal volatilidadePorPeriodo, decimal periodosPorAno)
    {
        Validar.NaoNegativo(volatilidadePorPeriodo);
        Validar.MaiorQueZero(periodosPorAno);
        return volatilidadePorPeriodo * MatematicaDecimal.RaizQuadrada(periodosPorAno);
    }

    /// <summary>Calcula o índice de Sharpe: o retorno em excesso por unidade de volatilidade.</summary>
    /// <remarks>
    /// <c>Sharpe = (retorno da carteira − taxa livre de risco) / volatilidade</c>. As três entradas
    /// precisam estar no mesmo período (por exemplo, todas anuais). No Brasil, o CDI costuma ser a
    /// taxa livre de risco de referência.
    /// </remarks>
    /// <param name="retornoCarteira">Retorno da carteira no período, em fração (0,15 = 15%).</param>
    /// <param name="taxaLivreRisco">Taxa livre de risco do mesmo período, em fração (0,10 = 10%).</param>
    /// <param name="volatilidade">Volatilidade da carteira no mesmo período, em fração; precisa ser maior que zero.</param>
    /// <returns>O índice de Sharpe, adimensional.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="volatilidade"/> é menor ou igual a zero.</exception>
    /// <example>
    /// <code>
    /// var sharpe = MercadoFinanceiro.IndiceSharpe(0.15m, 0.10m, 0.20m); // 0,25
    /// </code>
    /// </example>
    public static decimal IndiceSharpe(decimal retornoCarteira, decimal taxaLivreRisco, decimal volatilidade)
    {
        Validar.MaiorQueZero(volatilidade);
        return (retornoCarteira - taxaLivreRisco) / volatilidade;
    }

    /// <summary>Calcula a covariância amostral entre duas séries de retornos.</summary>
    /// <remarks>
    /// <c>cov = Σ (x_t − x̄)(y_t − ȳ) / (n − 1)</c>, com os valores dos mesmos períodos, como a função
    /// COVARIAÇÃO.A do Excel. Positiva quando as séries tendem a subir juntas; negativa quando uma sobe
    /// enquanto a outra cai.
    /// </remarks>
    /// <param name="serieX">Primeira série (por exemplo, retornos de um ativo), em fração. Precisa ter pelo menos dois valores.</param>
    /// <param name="serieY">Segunda série, dos mesmos períodos, com o mesmo tamanho de <paramref name="serieX"/>.</param>
    /// <returns>A covariância amostral, no quadrado da unidade das séries.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="serieX"/> tem menos de dois valores, ou as séries têm tamanhos diferentes (parâmetro <c>serieY</c>).</exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // Exemplo da função COVARIAÇÃO.A do Excel
    /// var covariancia = Math.Round(MercadoFinanceiro.Covariancia(new[] { 2m, 4m, 8m }, new[] { 5m, 11m, 12m }), 9); // 9,666666667
    /// </code>
    /// </example>
    public static decimal Covariancia(ReadOnlySpan<decimal> serieX, ReadOnlySpan<decimal> serieY)
    {
        try
        {
            var (somaXY, _, _) = SomasDosDesvios(serieX, serieY, nameof(serieX), nameof(serieY));
            return somaXY / (serieX.Length - 1);
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    /// <summary>Calcula o coeficiente de correlação de Pearson entre duas séries de retornos.</summary>
    /// <remarks>
    /// <c>ρ = Σ (x_t − x̄)(y_t − ȳ) / √(Σ (x_t − x̄)² × Σ (y_t − ȳ)²)</c>, como a função CORREL do Excel.
    /// Vai de −1 a 1: perto de 1, as séries andam juntas; perto de −1, em sentidos opostos; perto de 0,
    /// sem relação linear. É a medida usada para avaliar a diversificação de uma carteira.
    /// </remarks>
    /// <param name="serieX">Primeira série (por exemplo, retornos de um ativo), em fração. Precisa ter pelo menos dois valores.</param>
    /// <param name="serieY">Segunda série, dos mesmos períodos, com o mesmo tamanho de <paramref name="serieX"/>.</param>
    /// <returns>O coeficiente de correlação, adimensional, de −1 a 1.</returns>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="serieX"/> tem menos de dois valores, as séries têm tamanhos diferentes, ou alguma
    /// série tem todos os valores iguais (sem variância).
    /// </exception>
    /// <exception cref="System.OverflowException">Um valor intermediário ou o resultado não cabe em <see cref="decimal"/> (valores extremos).</exception>
    /// <example>
    /// <code>
    /// // Exemplo da função CORREL do Excel
    /// var correlacao = Math.Round(MercadoFinanceiro.Correlacao(new[] { 3m, 2m, 4m, 5m, 6m }, new[] { 9m, 7m, 12m, 15m, 17m }), 9); // 0,997054486
    /// </code>
    /// </example>
    public static decimal Correlacao(ReadOnlySpan<decimal> serieX, ReadOnlySpan<decimal> serieY)
    {
        try
        {
            var (somaXY, somaXX, somaYY) = SomasDosDesvios(serieX, serieY, nameof(serieX), nameof(serieY));
            Validar.Argumento(somaXX != 0, nameof(serieX), $"Os valores de '{nameof(serieX)}' são todos iguais: sem variância, a correlação não existe.");
            Validar.Argumento(somaYY != 0, nameof(serieY), $"Os valores de '{nameof(serieY)}' são todos iguais: sem variância, a correlação não existe.");
            return somaXY / (MatematicaDecimal.RaizQuadrada(somaXX) * MatematicaDecimal.RaizQuadrada(somaYY));
        }
        catch (OverflowException ex) when (!MatematicaDecimal.EhMensagemDaBiblioteca(ex))
        {
            throw new OverflowException(MatematicaDecimal.MensagemForaDoIntervalo, ex);
        }
    }

    internal static decimal Media(ReadOnlySpan<decimal> valores)
    {
        var soma = 0m;
        foreach (var valor in valores)
            soma += valor;
        return soma / valores.Length;
    }

    // Somas dos produtos dos desvios em relação à média: Σ dx·dy, Σ dx² e Σ dy².
    internal static (decimal SomaXY, decimal SomaXX, decimal SomaYY) SomasDosDesvios(ReadOnlySpan<decimal> serieX, ReadOnlySpan<decimal> serieY, string nomeX, string nomeY)
    {
        Validar.Argumento(serieX.Length >= 2, nomeX, $"Os valores de '{nomeX}' precisam ter pelo menos dois elementos.");
        Validar.Argumento(serieX.Length == serieY.Length, nomeY, $"'{nomeX}' e '{nomeY}' precisam ter o mesmo tamanho.");
        var mediaX = Media(serieX);
        var mediaY = Media(serieY);
        decimal somaXY = 0, somaXX = 0, somaYY = 0;
        for (var i = 0; i < serieX.Length; i++)
        {
            var dx = serieX[i] - mediaX;
            var dy = serieY[i] - mediaY;
            somaXY += dx * dy;
            somaXX += dx * dx;
            somaYY += dy * dy;
        }
        return (somaXY, somaXX, somaYY);
    }

    #endregion
}
