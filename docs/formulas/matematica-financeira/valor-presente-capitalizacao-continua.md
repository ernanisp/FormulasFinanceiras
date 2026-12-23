<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresenteCapitalizacaoContinua

`MatematicaFinanceira.ValorPresenteCapitalizacaoContinua` · [Matemática financeira](README.md)

Calcula o valor presente de um valor único com capitalização contínua.

```csharp
public static decimal ValorPresenteCapitalizacaoContinua(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VP = VF / e^(r × t).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFuturo` | `decimal` | Valor a receber ao fim do prazo, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa contínua, em fração por unidade de tempo (0,05 = 5%). |
| `numeroPeriodos` | `decimal` | Prazo, na mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor presente, em moeda.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalculatePresentValueWithContinuousCompounding` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
