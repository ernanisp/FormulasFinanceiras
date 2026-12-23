<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FatorValorPresente

`MatematicaFinanceira.FatorValorPresente` · [Matemática financeira](README.md)

Calcula o fator de desconto (valor presente de 1) a juros compostos.

```csharp
public static decimal FatorValorPresente(decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

FVP = 1 / (1 + i)^n.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaPorPeriodo` | `decimal` | Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Fator multiplicativo, sem unidade.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValueFactor` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
