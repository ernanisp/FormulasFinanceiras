<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorFuturoSerieAntecipada

`MatematicaFinanceira.ValorFuturoSerieAntecipada` · [Matemática financeira](README.md)

Calcula o valor futuro de uma série uniforme de pagamentos antecipados (no início de cada período).

```csharp
public static decimal ValorFuturoSerieAntecipada(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VF = (1 + i) × PMT × ((1 + i)^n − 1) / i. Com taxa zero, VF = PMT × n. Convenção de início de período, como a função VF do Excel com tipo 1.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `pagamento` | `decimal` | Valor de cada pagamento, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor futuro da série, ao fim do último período, em moeda.

## Exemplo

```csharp
// 1,1 × 100 × 2,1 = 231
var vf = MatematicaFinanceira.ValorFuturoSerieAntecipada(100m, 0.1m, 2m); // 231
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcFutureValueOfAnnuityDue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
