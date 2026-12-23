<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# NumeroPeriodosSeriePorValorPresente

`MatematicaFinanceira.NumeroPeriodosSeriePorValorPresente` · [Matemática financeira](README.md)

Calcula o número de pagamentos postecipados necessários para quitar um valor presente.

```csharp
public static decimal NumeroPeriodosSeriePorValorPresente(decimal valorPresente, decimal taxaPorPeriodo, decimal pagamento)
```

## Como é calculado

n = ln(1 / (1 − VP × i / PMT)) / ln(1 + i). Com taxa zero, n = VP / PMT. Equivale à função NPER do Excel.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPresente` | `decimal` | Valor a quitar, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%). |
| `pagamento` | `decimal` | Valor de cada pagamento, em moeda. Não pode ser zero. |

## Retorno

Número de períodos, na unidade de tempo da taxa (pode ser fracionário).

## Exemplo

```csharp
// Com taxa zero, n = VP / PMT
var n = MatematicaFinanceira.NumeroPeriodosSeriePorValorPresente(1000m, 0m, 100m); // 10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `pagamento` é zero. |
| `ArgumentException` | Quando a taxa não é zero e 1 − `valorPresente` × `taxaPorPeriodo` / `pagamento` é menor ou igual a zero (o pagamento não cobre os juros e a série nunca quita o valor). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcNumberOfPeriodsForPresentValueOfAnnuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
