using System;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

/// <summary>
/// Uma linha de um cronograma de financiamento, gerada por <see cref="Bancario.TabelaPrice"/> ou <see cref="Bancario.TabelaSAC"/>.
/// </summary>
/// <remarks>
/// Todos os valores são em moeda. Em cada linha, Parcela = Juros + Amortização e
/// Saldo devedor = saldo anterior − Amortização.
/// </remarks>
/// <param name="Numero">Número da parcela, a partir de 1.</param>
/// <param name="Parcela">Valor pago, em moeda: juros + amortização.</param>
/// <param name="Juros">Juros do período sobre o saldo anterior, em moeda.</param>
/// <param name="Amortizacao">Parte da parcela que abate o saldo, em moeda.</param>
/// <param name="SaldoDevedor">Saldo depois do pagamento, em moeda.</param>
public readonly record struct LinhaAmortizacao(int Numero, decimal Parcela, decimal Juros, decimal Amortizacao, decimal SaldoDevedor);

/// <summary>
/// Política de arredondamento dos valores do cronograma.
/// </summary>
/// <remarks>
/// Não há norma geral do BCB, do CMN ou da CVM que defina o arredondamento de parcela, juros e
/// amortização (ver <c>docs/PARAMETROS-REGULATORIOS.md</c>, item 9): é convenção do contrato ou da
/// instituição. Por isso o modo de arredondamento não tem padrão: quem chama escolhe.
/// </remarks>
public readonly record struct PoliticaArredondamento
{
    private readonly int? _casas;
    private readonly MidpointRounding _modo;

    private PoliticaArredondamento(int casas, MidpointRounding modo)
    {
        _casas = casas;
        _modo = modo;
    }

    /// <summary>Obtém a política sem arredondamento: todos os valores em decimal cheio.</summary>
    /// <remarks>É o valor padrão (<c>default</c>) do tipo, e o usado pelas tabelas quando nenhuma política é informada.</remarks>
    public static PoliticaArredondamento Nenhuma => default;

    /// <summary>Cria uma política que arredonda juros e parcela para <paramref name="casas"/> casas decimais.</summary>
    /// <remarks>
    /// Cada valor do cronograma é arredondado com <see cref="System.Math.Round(decimal, int, System.MidpointRounding)"/>,
    /// usando o <paramref name="modo"/> informado. Não há modo padrão: é convenção do contrato ou da instituição.
    /// </remarks>
    /// <param name="casas">Número de casas decimais, de 0 a 28 (2 para centavos).</param>
    /// <param name="modo">Modo de arredondamento aplicado quando o valor fica exatamente no meio entre dois valores representáveis.</param>
    /// <returns>A política de arredondamento com as casas e o modo informados.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="casas"/> é negativo ou maior que 28, ou <paramref name="modo"/> não é um valor definido de <see cref="System.MidpointRounding"/>.</exception>
    /// <example>
    /// <code>
    /// var centavos = PoliticaArredondamento.Arredondar(2, MidpointRounding.AwayFromZero);
    /// var tabela = Bancario.TabelaSAC(1000m, 0.01m, 3, centavos);
    /// // Amortizacao: 333,33; 333,33; 333,34 | Juros: 10,00; 6,67; 3,33
    /// </code>
    /// </example>
    public static PoliticaArredondamento Arredondar(int casas, MidpointRounding modo)
    {
        Validar.Entre(casas, 0, 28);
        if (!Enum.IsDefined(modo))
            throw new ArgumentOutOfRangeException(nameof(modo), modo, $"O argumento '{nameof(modo)}' não é um valor válido de {nameof(MidpointRounding)}.");
        return new PoliticaArredondamento(casas, modo);
    }

    internal decimal Aplicar(decimal valor) => _casas is { } casas ? Math.Round(valor, casas, _modo) : valor;
}
