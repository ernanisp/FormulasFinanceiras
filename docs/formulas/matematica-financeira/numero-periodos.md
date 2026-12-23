<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# NumeroPeriodos

`MatematicaFinanceira.NumeroPeriodos` · [Matemática financeira](README.md)

Calcula o número de períodos para um valor presente chegar a um valor futuro a juros compostos.

```csharp
public static decimal NumeroPeriodos(decimal valorPresente, decimal valorFuturo, decimal taxaPorPeriodo)
```

## Como é calculado

n = ln(VF / VP) / ln(1 + i). Equivale à função NPER do Excel para um valor único, sem pagamentos periódicos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPresente` | `decimal` | Valor aplicado hoje, em moeda. Não pode ser zero e precisa ter o mesmo sinal de `valorFuturo`. |
| `valorFuturo` | `decimal` | Valor desejado ao fim do prazo, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 e diferente de zero. |

## Retorno

Número de períodos, na unidade de tempo da taxa (pode ser fracionário).

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `valorPresente` é zero, quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `taxaPorPeriodo` é zero. |
| `ArgumentException` | Quando `valorFuturo` e `valorPresente` não têm o mesmo sinal ou `valorFuturo` é zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcNumberOfPeriodsForPresentValueToReachFutureValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
