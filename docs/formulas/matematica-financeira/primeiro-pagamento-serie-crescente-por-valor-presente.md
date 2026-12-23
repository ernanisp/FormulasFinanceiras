<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrimeiroPagamentoSerieCrescentePorValorPresente

`MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorPresente` · [Matemática financeira](README.md)

Calcula o primeiro pagamento de uma série crescente postecipada que amortiza um valor presente.

```csharp
public static decimal PrimeiroPagamentoSerieCrescentePorValorPresente(decimal valorPresente, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
```

## Como é calculado

P1 = VP × (i − g) / (1 − ((1 + g) / (1 + i))^n). Inverso de `MatematicaFinanceira.ValorPresenteSerieCrescente`. Com g = i, P1 = VP × (1 + i) / n.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPresente` | `decimal` | Valor financiado ou a amortizar, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1. |
| `taxaCrescimento` | `decimal` | Taxa de crescimento dos pagamentos por período, em fração (0,05 = 5%). Precisa ser maior que −1. |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo das taxas. Precisa ser maior que zero. |

## Retorno

Valor do primeiro pagamento, em moeda.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` ou `taxaCrescimento` é menor ou igual a −1, ou quando `numeroPeriodos` é menor ou igual a zero. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcGrowingAnnuityPaymentFromPresentValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
