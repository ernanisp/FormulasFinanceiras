<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresente

`MatematicaFinanceira.ValorPresente` · [Matemática financeira](README.md)

Calcula o valor presente de um valor único a receber no futuro, a juros compostos.

```csharp
public static decimal ValorPresente(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VP = VF / (1 + i)^n. Equivale à função VP do Excel para um valor único, sem pagamentos periódicos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFuturo` | `decimal` | Valor a receber ao fim do prazo, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Prazo, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor presente, em moeda.

## Exemplo

```csharp
var vp = MatematicaFinanceira.ValorPresente(1210m, 0.1m, 2m); // 1000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
