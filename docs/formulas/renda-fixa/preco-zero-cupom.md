<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoZeroCupom

`RendaFixa.PrecoZeroCupom` · [Renda fixa](README.md)

Calcula o preço (valor presente) de um título zero-cupom.

```csharp
public static decimal PrecoZeroCupom(decimal valorFace, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

Fórmula: `PU = valorFace / (1 + taxa)^prazo`. O prazo precisa estar na mesma unidade da taxa (taxa anual com prazo em anos, por exemplo).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFace` | `decimal` | Valor de face pago no vencimento, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de desconto por período, em fração (0,10 = 10%); precisa ser maior que −1. |
| `numeroPeriodos` | `decimal` | Número de períodos até o vencimento, na unidade da taxa; não pode ser negativo. |

## Retorno

Preço do título, em moeda.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou `numeroPeriodos` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcZeroCouponBondValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
