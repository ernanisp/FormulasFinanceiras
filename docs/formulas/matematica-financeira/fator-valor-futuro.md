<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FatorValorFuturo

`MatematicaFinanceira.FatorValorFuturo` · [Matemática financeira](README.md)

Calcula o fator de acumulação (valor futuro de 1) a juros compostos.

```csharp
public static decimal FatorValorFuturo(decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

FVF = (1 + i)^n.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Fator multiplicativo, sem unidade.

## Exemplo

```csharp
var fator = MatematicaFinanceira.FatorValorFuturo(0.1m, 2m); // 1,21
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcFutureValueFactor` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
