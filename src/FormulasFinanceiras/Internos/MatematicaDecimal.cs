using System;

namespace FormulasFinanceiras.Internos;

/// <summary>
/// Potência, exponencial e logaritmo para as fórmulas em <see cref="decimal"/>.
/// </summary>
/// <remarks>
/// A potência com expoente inteiro é calculada em decimal por quadrados sucessivos, sem passar
/// por <see cref="double"/>, e preserva os ~28 dígitos significativos do tipo. Expoente
/// fracionário, exponencial e logaritmo continuam em <see cref="Math"/> (double, ~15 dígitos), mas
/// com NaN e infinito convertidos em <see cref="OverflowException"/> com mensagem em pt-BR.
/// </remarks>
internal static class MatematicaDecimal
{
    private const string MensagemSemResultadoReal =
        "O cálculo não tem resultado real (NaN): verifique se a base é positiva e se os argumentos estão no domínio da fórmula.";

    internal const string MensagemForaDoIntervalo =
        "O resultado excede o intervalo representável por decimal (±7,9 × 10^28).";

    /// <summary>Calcula <paramref name="base"/> elevado a <paramref name="expoente"/>.</summary>
    /// <remarks>
    /// A parte inteira do expoente é exata; só a parte fracionária, se houver, passa por double:
    /// b^e = b^⌊e⌋ · b^(e − ⌊e⌋).
    /// </remarks>
    public static decimal Potencia(decimal @base, decimal expoente)
    {
        var parteInteira = decimal.Truncate(expoente);
        if (parteInteira < int.MinValue || parteInteira > int.MaxValue)
            return ParaDecimal(Math.Pow((double)@base, (double)expoente));

        var potenciaInteira = PotenciaInteira(@base, (int)parteInteira);
        if (parteInteira == expoente)
            return potenciaInteira;

        var potenciaFracionaria = ParaDecimal(Math.Pow((double)@base, (double)(expoente - parteInteira)));
        return potenciaInteira * potenciaFracionaria;
    }

    /// <summary>Calcula <paramref name="base"/> elevado a um expoente inteiro, só em decimal.</summary>
    public static decimal PotenciaInteira(decimal @base, int expoente)
    {
        if (expoente >= 0)
            return PotenciaNatural(@base, (uint)expoente);

        var modulo = (uint)-(long)expoente;
        if (@base == 0m)
            throw new OverflowException(MensagemForaDoIntervalo);

        // |b| < 1: b^m perderia dígitos significativos perto de zero, então invertemos antes.
        if (Math.Abs(@base) < 1m)
            return PotenciaNatural(1m / @base, modulo);

        try
        {
            return 1m / PotenciaNatural(@base, modulo);
        }
        catch (OverflowException)
        {
            // b^m excede o decimal, mas o inverso é minúsculo e representável (ou zero).
            return PotenciaNatural(1m / @base, modulo);
        }
    }

    /// <summary>Diz se um <see cref="OverflowException"/> já traz a mensagem em português da biblioteca.</summary>
    public static bool EhMensagemDaBiblioteca(OverflowException ex) =>
        ex.Message == MensagemForaDoIntervalo || ex.Message == MensagemSemResultadoReal;

    /// <summary>Divide <paramref name="valor"/> por um fator de desconto ou de capitalização.</summary>
    /// <remarks>
    /// Com fator perto de zero e expoente grande, a potência arredonda para zero no decimal. Aqui isso é
    /// estouro de intervalo, não divisão por zero do chamador.
    /// </remarks>
    public static decimal DividirPorFator(decimal valor, decimal fator) =>
        fator == 0m ? throw new OverflowException(MensagemForaDoIntervalo) : valor / fator;

    /// <summary>Calcula e elevado a <paramref name="expoente"/> (via double).</summary>
    public static decimal Exp(decimal expoente) => ParaDecimal(Math.Exp((double)expoente));

    /// <summary>Calcula o logaritmo natural de <paramref name="valor"/> (via double).</summary>
    public static decimal Ln(decimal valor) => ParaDecimal(Math.Log((double)valor));

    /// <summary>Calcula a raiz quadrada de um valor não negativo.</summary>
    /// <remarks>
    /// O chute vem de double e três passos de Newton em decimal (x ← (x + v/x) / 2) recuperam os
    /// ~28 dígitos do tipo.
    /// </remarks>
    public static decimal RaizQuadrada(decimal valor)
    {
        if (valor < 0)
            throw new ArgumentOutOfRangeException(nameof(valor), valor, "Não há raiz quadrada real de número negativo.");
        if (valor == 0)
            return 0;
        var raiz = ParaDecimal(Math.Sqrt((double)valor));
        for (var passo = 0; passo < 3; passo++)
            raiz = (raiz + valor / raiz) / 2;
        return raiz;
    }

    /// <summary>Converte um resultado double em decimal, rejeitando NaN e infinito.</summary>
    /// <remarks>NaN (sem resultado real) é <see cref="ArgumentOutOfRangeException"/>, porque vem de argumentos fora do domínio; infinito e valores fora do intervalo são <see cref="OverflowException"/>.</remarks>
    public static decimal ParaDecimal(double valor)
    {
        if (double.IsNaN(valor))
            throw new ArgumentOutOfRangeException(null, MensagemSemResultadoReal);
        try
        {
            return (decimal)valor;
        }
        catch (OverflowException)
        {
            throw new OverflowException(MensagemForaDoIntervalo);
        }
    }

    private static decimal PotenciaNatural(decimal @base, uint expoente)
    {
        var resultado = 1m;
        var fator = @base;
        try
        {
            while (true)
            {
                if ((expoente & 1) == 1)
                    resultado *= fator;
                expoente >>= 1;
                if (expoente == 0)
                    return resultado;
                fator *= fator;
            }
        }
        catch (OverflowException)
        {
            throw new OverflowException(MensagemForaDoIntervalo);
        }
    }
}
