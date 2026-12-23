<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorFuturo

`MatematicaFinanceira.ValorFuturo` · [Matemática financeira](README.md)

Calcula o valor futuro de um valor único aplicado a juros compostos.

```csharp
public static decimal ValorFuturo(decimal valorPresente, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VF = VP × (1 + i)^n. Equivale à função VF do Excel para um valor único, sem pagamentos periódicos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPresente` | `decimal` | Valor aplicado hoje, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor futuro ao fim do prazo, em moeda.

## Exemplo

```csharp
var vf = MatematicaFinanceira.ValorFuturo(1000m, 0.1m, 2m); // 1210
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcFutureValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
