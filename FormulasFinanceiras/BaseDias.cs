using System;

namespace FormulasFinanceiras;

/// <summary>
/// Convenção de contagem de dias usada para anualizar prazos e prazos médios.
/// </summary>
/// <remarks>
/// O valor numérico de cada membro é o número de dias do ano da convenção, usado como
/// divisor ou multiplicador ao converter prazos entre dias e anos.
/// </remarks>
public enum BaseDias
{
    /// <summary>Ano comercial de 360 dias corridos.</summary>
    Corridos360 = 360,

    /// <summary>Ano civil de 365 dias corridos (padrão da biblioteca original).</summary>
    Corridos365 = 365,

    /// <summary>Ano de 252 dias úteis, convenção do mercado financeiro brasileiro.</summary>
    Uteis252 = 252,
}

internal static class BaseDiasExtensoes
{
    public static decimal DiasPorAno(this BaseDias baseDias) => baseDias switch
    {
        BaseDias.Corridos360 => 360m,
        BaseDias.Corridos365 => 365m,
        BaseDias.Uteis252 => 252m,
        _ => throw new ArgumentOutOfRangeException(nameof(baseDias), baseDias, "Base de dias desconhecida."),
    };
}
