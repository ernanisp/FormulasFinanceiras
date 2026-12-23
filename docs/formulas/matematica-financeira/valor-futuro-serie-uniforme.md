<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorFuturoSerieUniforme

`MatematicaFinanceira.ValorFuturoSerieUniforme` · [Matemática financeira](README.md)

Calcula o valor futuro de uma série uniforme de pagamentos postecipados (ao fim de cada período).

```csharp
public static decimal ValorFuturoSerieUniforme(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VF = PMT × ((1 + i)^n − 1) / i. Com taxa zero, VF = PMT × n. Convenção de fim de período, como a função VF do Excel com tipo 0.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `pagamento` | `decimal` | Valor de cada pagamento, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor futuro da série, no instante do último pagamento, em moeda.

## Exemplo

```csharp
// 100 × 1,1 + 100 = 210
var vf = MatematicaFinanceira.ValorFuturoSerieUniforme(100m, 0.1m, 2m); // 210
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcFutureValueOfAnnuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
