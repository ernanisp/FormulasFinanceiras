<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MediaGeometricaRetornos

`MatematicaFinanceira.MediaGeometricaRetornos` · [Matemática financeira](README.md)

Calcula a média geométrica de uma sequência de retornos periódicos (retorno médio composto por período).

```csharp
public static decimal MediaGeometricaRetornos(ReadOnlySpan<decimal> retornosPorPeriodo)
```

## Como é calculado

G = (∏(1 + r_t))^(1/n) − 1, em que n é a quantidade de retornos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `retornosPorPeriodo` | `ReadOnlySpan<decimal>` | Retornos de cada período, em fração (0,1 = 10%). Não pode ser vazia; cada elemento precisa ser maior ou igual a −1 (−100%). |

## Retorno

Retorno médio por período, em fração.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | Quando `retornosPorPeriodo` é vazia. |
| `ArgumentOutOfRangeException` | Quando algum elemento de `retornosPorPeriodo` é menor que −1. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcGeometricMeanReturn` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
