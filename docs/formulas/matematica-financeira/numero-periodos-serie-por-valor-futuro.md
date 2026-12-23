<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# NumeroPeriodosSeriePorValorFuturo

`MatematicaFinanceira.NumeroPeriodosSeriePorValorFuturo` · [Matemática financeira](README.md)

Calcula o número de pagamentos postecipados necessários para acumular um valor futuro.

```csharp
public static decimal NumeroPeriodosSeriePorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal pagamento)
```

## Como é calculado

n = ln(1 + VF × i / PMT) / ln(1 + i). Com taxa zero, n = VF / PMT. Equivale à função NPER do Excel.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFuturo` | `decimal` | Valor a acumular, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%). |
| `pagamento` | `decimal` | Valor de cada pagamento, em moeda. Não pode ser zero. |

## Retorno

Número de períodos, na unidade de tempo da taxa (pode ser fracionário).

## Exemplo

```csharp
// Com taxa zero, n = VF / PMT
var n = MatematicaFinanceira.NumeroPeriodosSeriePorValorFuturo(1000m, 0m, 100m); // 10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `pagamento` é zero. |
| `ArgumentException` | Quando a taxa não é zero e 1 + `valorFuturo` × `taxaPorPeriodo` / `pagamento` é menor ou igual a zero (nenhum prazo atinge o valor futuro). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcNumberOfPeriodsForFutureValueOfAnnuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
