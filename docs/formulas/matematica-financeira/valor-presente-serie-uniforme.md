<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresenteSerieUniforme

`MatematicaFinanceira.ValorPresenteSerieUniforme` · [Matemática financeira](README.md)

Calcula o valor presente de uma série uniforme de pagamentos postecipados (ao fim de cada período).

```csharp
public static decimal ValorPresenteSerieUniforme(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VP = PMT × (1 − (1 + i)^(−n)) / i. Com taxa zero, VP = PMT × n. Convenção de fim de período, como a função VP do Excel com tipo 0.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `pagamento` | `decimal` | Valor de cada pagamento, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor presente da série, em moeda.

## Exemplo

```csharp
// Com taxa zero, VP = PMT × n
var vp = MatematicaFinanceira.ValorPresenteSerieUniforme(100m, 0m, 5m); // 500
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValueOfAnnuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
