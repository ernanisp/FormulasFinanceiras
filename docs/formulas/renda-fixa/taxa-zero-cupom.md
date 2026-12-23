<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaZeroCupom

`RendaFixa.TaxaZeroCupom` · [Renda fixa](README.md)

Calcula a taxa de um título zero-cupom a partir do preço pago.

```csharp
public static decimal TaxaZeroCupom(decimal valorFace, decimal preco, decimal numeroPeriodos)
```

## Como é calculado

Fórmula: `taxa = (valorFace / preco)^(1 / prazo) − 1`. A taxa sai na mesma unidade do prazo (prazo em anos dá taxa anual).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFace` | `decimal` | Valor de face pago no vencimento, em moeda; não pode ser negativo. |
| `preco` | `decimal` | Preço pago, em moeda; precisa ser maior que zero. |
| `numeroPeriodos` | `decimal` | Número de períodos até o vencimento; precisa ser maior que zero. |

## Retorno

Taxa por período, em fração (0,10 = 10%).

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorFace` é negativo, ou `preco` ou `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcZeroCouponBondYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
