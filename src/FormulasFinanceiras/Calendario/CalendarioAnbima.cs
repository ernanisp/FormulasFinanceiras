using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Calendário de dias úteis do mercado financeiro brasileiro (feriados nacionais da ANBIMA).
/// </summary>
/// <remarks>
/// <para>
/// Feriados: Confraternização Universal (1/1), Carnaval (segunda e terça), Sexta-feira Santa,
/// Tiradentes (21/4), Dia do Trabalho (1/5), Corpus Christi, Independência (7/9), Nossa Senhora
/// Aparecida (12/10), Finados (2/11), Proclamação da República (15/11), Consciência Negra (20/11,
/// feriado nacional desde a Lei 14.759/2023) e Natal (25/12). Feriado em fim de semana não é
/// deslocado. Os móveis saem da data da Páscoa.
/// </para>
/// <para>
/// Só os anos 2025 a 2099 estão conferidos, contra a planilha oficial de feriados da ANBIMA, que vai até
/// 2099 (<c>docs/parametros-regulatorios.md</c>, item 7). Datas fora desse intervalo lançam <see cref="ArgumentOutOfRangeException"/>, em vez de
/// devolver um calendário não conferido.
/// </para>
/// </remarks>
public static class CalendarioAnbima
{
    #region Limites do calendário

    /// <summary>Primeiro ano com calendário conferido: 2025.</summary>
    /// <remarks>
    /// Fonte: planilha "Feriados nacionais" da ANBIMA (docs/parametros-regulatorios.md, item 7). Antes
    /// de 2024 o 20/11 não era feriado nacional, então o ano inicial protege contra um calendário errado.
    /// </remarks>
    public const int PrimeiroAno = 2025;

    /// <summary>Último ano com calendário conferido: 2099.</summary>
    /// <remarks>
    /// Fonte: planilha "Feriados nacionais" da ANBIMA, que vai de 2001 a 2099; a regra da biblioteca
    /// reproduz a planilha dia a dia de 2025 a 2099 (docs/parametros-regulatorios.md, item 7).
    /// </remarks>
    public const int UltimoAno = 2099;

    #endregion

    #region Consultas

    /// <summary>Indica se a data é feriado nacional da ANBIMA.</summary>
    /// <remarks>
    /// Considera os feriados fixos e os móveis (a partir da Páscoa): Carnaval (segunda e terça),
    /// Sexta-feira Santa e Corpus Christi. Feriado em fim de semana não é deslocado e aqui também
    /// conta como feriado. Só vale de <see cref="PrimeiroAno"/> a <see cref="UltimoAno"/>.
    /// </remarks>
    /// <param name="data">Data a verificar; o ano precisa estar entre 2025 e 2099.</param>
    /// <returns><c>true</c> se a data for feriado; senão, <c>false</c>.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">O ano de <paramref name="data"/> está fora de 2025 a 2099.</exception>
    /// <example>
    /// <code>
    /// var feriado = CalendarioAnbima.EhFeriado(new DateOnly(2025, 3, 5));
    /// // feriado = false
    /// </code>
    /// </example>
    public static bool EhFeriado(DateOnly data)
    {
        ValidarAno(data);
        return EhFeriadoFixo(data) || EhFeriadoMovel(data);
    }

    /// <summary>Indica se a data é dia útil: não é sábado, domingo nem feriado nacional da ANBIMA.</summary>
    /// <remarks>
    /// Vale de <see cref="PrimeiroAno"/> a <see cref="UltimoAno"/>; o ano é validado em qualquer
    /// dia da semana, inclusive sábados e domingos.
    /// </remarks>
    /// <param name="data">Data a verificar; o ano precisa estar entre 2025 e 2099.</param>
    /// <returns><c>true</c> se a data for dia útil; senão, <c>false</c>.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">O ano de <paramref name="data"/> está fora de 2025 a 2099.</exception>
    /// <example>
    /// <code>
    /// var util = CalendarioAnbima.EhDiaUtil(new DateOnly(2025, 6, 14));
    /// // util = false (sábado)
    /// </code>
    /// </example>
    public static bool EhDiaUtil(DateOnly data)
    {
        ValidarAno(data);
        return data.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !EhFeriado(data);
    }

    /// <summary>
    /// Conta os dias úteis de <paramref name="inicio"/> (inclusive) a <paramref name="fim"/>
    /// (exclusive), a contagem <c>du</c> da base 252 dos títulos públicos.
    /// </summary>
    /// <remarks>
    /// Se <paramref name="fim"/> for igual a <paramref name="inicio"/>, o resultado é zero. O ano de
    /// <paramref name="inicio"/> e o do último dia contado (<c>fim − 1</c>) precisam estar entre
    /// 2025 e 2099.
    /// </remarks>
    /// <param name="inicio">Primeira data contada (inclusive), em geral a liquidação.</param>
    /// <param name="fim">Data final (exclusive), em geral o vencimento; não pode ser anterior a <paramref name="inicio"/>.</param>
    /// <returns>Quantidade de dias úteis no intervalo.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="fim"/> é anterior a <paramref name="inicio"/> (parâmetro <c>fim</c>).</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="inicio"/> ou o último dia contado está fora de 2025 a 2099.</exception>
    /// <example>
    /// <code>
    /// var du = CalendarioAnbima.DiasUteis(new DateOnly(2025, 7, 7), new DateOnly(2025, 7, 12));
    /// // du = 5 (segunda a sexta)
    /// </code>
    /// </example>
    public static int DiasUteis(DateOnly inicio, DateOnly fim)
    {
        Validar.Argumento(fim >= inicio, nameof(fim), $"A data '{nameof(fim)}' não pode ser anterior a '{nameof(inicio)}'.");
        if (fim == inicio)
        {
            ValidarAno(inicio);
            return 0;
        }
        ValidarAno(inicio);
        ValidarAno(fim.AddDays(-1));
        var dias = 0;
        for (var dia = inicio; dia < fim; dia = dia.AddDays(1))
        {
            if (EhDiaUtil(dia))
                dias++;
        }
        return dias;
    }

    #endregion

    #region Navegação por dias úteis

    /// <summary>Devolve a própria data, se for dia útil; senão, o dia útil seguinte.</summary>
    /// <remarks>Avança de um em um dia até achar um dia útil.</remarks>
    /// <param name="data">Data de partida; o ano precisa estar entre 2025 e 2099.</param>
    /// <returns>A primeira data, a partir de <paramref name="data"/> (inclusive), que seja dia útil.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Alguma data consultada está fora de 2025 a 2099.</exception>
    /// <example>
    /// <code>
    /// var proximo = CalendarioAnbima.ProximoDiaUtil(new DateOnly(2025, 6, 14));
    /// // proximo = 2025-06-16 (o sábado avança para a segunda-feira)
    /// </code>
    /// </example>
    public static DateOnly ProximoDiaUtil(DateOnly data)
    {
        while (!EhDiaUtil(data))
            data = data.AddDays(1);
        return data;
    }

    /// <summary>Soma (ou subtrai, se negativo) dias úteis a uma data, que não precisa ser dia útil.</summary>
    /// <remarks>
    /// Anda dia a dia, contando só os dias úteis; com <paramref name="diasUteis"/> igual a zero
    /// devolve a própria data. O ano de <paramref name="data"/> e o de cada dia de semana percorrido
    /// precisam estar entre 2025 e 2099.
    /// </remarks>
    /// <param name="data">Data de partida, que não precisa ser dia útil; o ano precisa estar entre 2025 e 2099.</param>
    /// <param name="diasUteis">Quantidade de dias úteis a somar; negativo subtrai.</param>
    /// <returns>A data resultante, sempre um dia útil quando <paramref name="diasUteis"/> é diferente de zero.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">O ano de <paramref name="data"/>, ou de algum dia de semana percorrido, está fora de 2025 a 2099.</exception>
    /// <example>
    /// <code>
    /// var data = CalendarioAnbima.AdicionarDiasUteis(new DateOnly(2025, 6, 16), 5);
    /// // data = 2025-06-24
    /// </code>
    /// </example>
    public static DateOnly AdicionarDiasUteis(DateOnly data, int diasUteis)
    {
        ValidarAno(data);
        var passo = diasUteis < 0 ? -1 : 1;
        for (var restantes = Math.Abs(diasUteis); restantes > 0;)
        {
            data = data.AddDays(passo);
            if (EhDiaUtil(data))
                restantes--;
        }
        return data;
    }

    #endregion

    #region Cálculo dos feriados

    private static bool EhFeriadoFixo(DateOnly data) => (data.Month, data.Day) is
        (1, 1) or (4, 21) or (5, 1) or (9, 7) or (10, 12) or (11, 2) or (11, 15) or (11, 20) or (12, 25);

    private static bool EhFeriadoMovel(DateOnly data)
    {
        var pascoa = Pascoa(data.Year);
        var dias = data.DayNumber - pascoa.DayNumber;
        // Carnaval: segunda e terça, 48 e 47 dias antes da Páscoa. Sexta-feira Santa: 2 dias antes.
        // Corpus Christi: 60 dias depois.
        return dias is -48 or -47 or -2 or 60;
    }

    // Algoritmo anônimo gregoriano (Meeus/Jones/Butcher) para o domingo de Páscoa.
    private static DateOnly Pascoa(int ano)
    {
        var a = ano % 19;
        var b = ano / 100;
        var c = ano % 100;
        var d = b / 4;
        var e = b % 4;
        var f = (b + 8) / 25;
        var g = (b - f + 1) / 3;
        var h = ((19 * a) + b - d - g + 15) % 30;
        var i = c / 4;
        var k = c % 4;
        var l = (32 + (2 * e) + (2 * i) - h - k) % 7;
        var m = (a + (11 * h) + (22 * l)) / 451;
        var mes = (h + l - (7 * m) + 114) / 31;
        var dia = ((h + l - (7 * m) + 114) % 31) + 1;
        return new DateOnly(ano, mes, dia);
    }

    private static void ValidarAno(DateOnly data)
    {
        if (data.Year is < PrimeiroAno or > UltimoAno)
            throw new ArgumentOutOfRangeException(nameof(data), data,
                $"O calendário da ANBIMA só está conferido de {PrimeiroAno} a {UltimoAno}.");
    }

    #endregion
}
