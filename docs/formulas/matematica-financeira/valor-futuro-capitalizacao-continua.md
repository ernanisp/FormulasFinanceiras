<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorFuturoCapitalizacaoContinua

`MatematicaFinanceira.ValorFuturoCapitalizacaoContinua` · [Matemática financeira](README.md)

Calcula o valor futuro de um valor único com capitalização contínua.

```csharp
public static decimal ValorFuturoCapitalizacaoContinua(decimal valorPresente, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VF = VP × e^(r × t).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPresente` | `decimal` | Valor aplicado hoje, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa contínua, em fração por unidade de tempo (0,05 = 5%). |
| `numeroPeriodos` | `decimal` | Prazo, na mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor futuro ao fim do prazo, em moeda.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `BankingFormulas.CalcContinuousCompounding` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `GeneralFinanceFormulas.CalcFutureValueWithContinuousCompounding` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
