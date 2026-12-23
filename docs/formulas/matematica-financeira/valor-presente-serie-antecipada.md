<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresenteSerieAntecipada

`MatematicaFinanceira.ValorPresenteSerieAntecipada` · [Matemática financeira](README.md)

Calcula o valor presente de uma série uniforme de pagamentos antecipados (no início de cada período).

```csharp
public static decimal ValorPresenteSerieAntecipada(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VP = PMT + PMT × (1 − (1 + i)^(−(n − 1))) / i. Com taxa zero, VP = PMT × n. Convenção de início de período, como a função VP do Excel com tipo 1.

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
var vp = MatematicaFinanceira.ValorPresenteSerieAntecipada(100m, 0m, 5m); // 500
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValueOfAnnuityDue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
