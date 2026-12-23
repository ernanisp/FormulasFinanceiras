<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FatorValorPresenteSerie

`MatematicaFinanceira.FatorValorPresenteSerie` · [Matemática financeira](README.md)

Calcula o fator de valor presente de uma série uniforme postecipada (valor presente de pagamentos unitários).

```csharp
public static decimal FatorValorPresenteSerie(decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

FVPS = (1 − (1 + i)^(−n)) / i. Com taxa zero, FVPS = n.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Fator multiplicativo, sem unidade.

## Exemplo

```csharp
var fator = MatematicaFinanceira.FatorValorPresenteSerie(0m, 5m); // 5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValueAnnuityFactor` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
