<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MediaPonderada

`MatematicaFinanceira.MediaPonderada` · [Matemática financeira](README.md)

Calcula a média ponderada de uma lista de valores.

```csharp
public static decimal MediaPonderada(ReadOnlySpan<decimal> valores, ReadOnlySpan<decimal> pesos)
```

## Como é calculado

M = Σ(valor_i × peso_i) / Σ(peso_i).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valores` | `ReadOnlySpan<decimal>` | Valores a ponderar, em qualquer unidade. Não pode ser vazia. |
| `pesos` | `ReadOnlySpan<decimal>` | Peso de cada valor, sem unidade. Precisa ter o mesmo número de elementos de `valores`, nenhum elemento negativo e soma maior que zero. |

## Retorno

Média ponderada, na mesma unidade de `valores`.

## Exemplo

```csharp
// (10 × 1 + 20 × 3) / 4 = 17,5
var media = MatematicaFinanceira.MediaPonderada(new[] { 10m, 20m }, new[] { 1m, 3m }); // 17,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | Quando `valores` é vazia, quando `valores` e `pesos` têm tamanhos diferentes ou quando a soma dos pesos não é maior que zero. |
| `ArgumentOutOfRangeException` | Quando algum elemento de `pesos` é negativo. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcWeightedAverage` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
