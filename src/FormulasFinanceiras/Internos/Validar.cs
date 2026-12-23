using System;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace FormulasFinanceiras.Internos;

/// <summary>
/// Validação de argumentos com mensagens em pt-BR.
/// </summary>
/// <remarks>
/// Só rejeita o que a fórmula não consegue calcular ou o que daria um resultado sem sentido
/// (divisor zero, taxa composta ≤ −100%, prazo negativo, perpetuidade que não converge). Não
/// valida o sinal de valores contábeis: patrimônio, lucro e fluxo negativos são legítimos.
/// </remarks>
internal static class Validar
{
    // Fixos, e não a cultura da máquina: a mensagem é em português. Não usa "pt-BR" porque com
    // InvariantGlobalization a cultura não existe.
    private static readonly NumberFormatInfo Formato = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

    private static string Numero(decimal valor) => valor.ToString("N0", Formato);

    public static void DiferenteDeZero(decimal valor, [CallerArgumentExpression(nameof(valor))] string parametro = "")
    {
        if (valor == 0)
            throw new ArgumentOutOfRangeException(parametro, valor, $"O argumento '{parametro}' não pode ser zero.");
    }

    public static void MaiorQueZero(decimal valor, [CallerArgumentExpression(nameof(valor))] string parametro = "")
    {
        if (valor <= 0)
            throw new ArgumentOutOfRangeException(parametro, valor, $"O argumento '{parametro}' precisa ser maior que zero.");
    }

    public static void NaoNegativo(decimal valor, [CallerArgumentExpression(nameof(valor))] string parametro = "")
    {
        if (valor < 0)
            throw new ArgumentOutOfRangeException(parametro, valor, $"O argumento '{parametro}' não pode ser negativo.");
    }

    public static void NoMinimo(decimal valor, decimal minimo, [CallerArgumentExpression(nameof(valor))] string parametro = "")
    {
        if (valor < minimo)
            throw new ArgumentOutOfRangeException(parametro, valor, $"O argumento '{parametro}' precisa ser pelo menos {Numero(minimo)}.");
    }

    public static void Entre(decimal valor, decimal minimo, decimal maximo, [CallerArgumentExpression(nameof(valor))] string parametro = "")
    {
        if (valor < minimo || valor > maximo)
            throw new ArgumentOutOfRangeException(parametro, valor, $"O argumento '{parametro}' precisa estar entre {Numero(minimo)} e {Numero(maximo)}.");
    }

    public static void NaoMaiorQue(decimal valor, decimal maximo, [CallerArgumentExpression(nameof(valor))] string parametro = "")
    {
        if (valor > maximo)
            throw new ArgumentOutOfRangeException(parametro, valor, $"O argumento '{parametro}' não pode ser maior que {Numero(maximo)}.");
    }

    /// <summary>Taxa composta: 1 + taxa precisa ser positivo.</summary>
    public static void TaxaComposta(decimal taxa, [CallerArgumentExpression(nameof(taxa))] string parametro = "")
    {
        if (taxa <= -1)
            throw new ArgumentOutOfRangeException(parametro, taxa, $"A taxa '{parametro}' precisa ser maior que −100% (−1).");
    }

    /// <summary>Retorno de um período: pode ser −100% (perda total), mas não menos.</summary>
    public static void RetornosDePeriodo(ReadOnlySpan<decimal> retornos, string parametro)
    {
        foreach (var retorno in retornos)
        {
            if (retorno < -1)
                throw new ArgumentOutOfRangeException(parametro, retorno, $"Os retornos de '{parametro}' não podem ser menores que −100% (−1).");
        }
    }

    public static void NaoVazia(ReadOnlySpan<decimal> valores, string parametro)
    {
        if (valores.IsEmpty)
            throw new ArgumentException($"A coleção '{parametro}' não pode ser vazia.", parametro);
    }

    public static void Argumento(bool condicao, string parametro, string mensagem)
    {
        if (!condicao)
            throw new ArgumentException(mensagem, parametro);
    }

    /// <summary>Converte uma coleção não genérica da API original em decimal[], validando os elementos.</summary>
    public static decimal[] ColecaoDeDecimais(ICollection? colecao, [CallerArgumentExpression(nameof(colecao))] string parametro = "")
    {
        ArgumentNullException.ThrowIfNull(colecao, parametro);
        var valores = new decimal[colecao.Count];
        var indice = 0;
        foreach (var item in colecao)
        {
            if (item is not decimal valor)
                throw new ArgumentException(
                    $"Todos os elementos de '{parametro}' precisam ser decimal; o elemento {indice} é {item?.GetType().Name ?? "null"}.", parametro);
            valores[indice++] = valor;
        }
        return valores;
    }
}
