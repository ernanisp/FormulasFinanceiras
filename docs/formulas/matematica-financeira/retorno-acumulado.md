<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RetornoAcumulado

`MatematicaFinanceira.RetornoAcumulado` · [Matemática financeira](README.md)

Calcula o retorno acumulado de uma sequência de retornos periódicos.

```csharp
public static decimal RetornoAcumulado(ReadOnlySpan<decimal> retornosPorPeriodo)
```

## Como é calculado

R = ∏(1 + r_t) − 1, isto é, os retornos são compostos, não somados.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `retornosPorPeriodo` | `ReadOnlySpan<decimal>` | Retornos de cada período, em fração (0,1 = 10%). Cada elemento precisa ser maior ou igual a −1 (−100%, perda total). |

## Retorno

Retorno acumulado do conjunto de períodos, em fração. Uma sequência vazia resulta em 0.

## Exemplo

```csharp
// 1,1 × 0,9 − 1 = −0,01
var acumulado = MatematicaFinanceira.RetornoAcumulado(new[] { 0.1m, -0.1m }); // -0,01
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando algum elemento de `retornosPorPeriodo` é menor que −1. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcHoldingPeriodReturn` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
