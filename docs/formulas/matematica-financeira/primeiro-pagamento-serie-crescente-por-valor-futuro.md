<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrimeiroPagamentoSerieCrescentePorValorFuturo

`MatematicaFinanceira.PrimeiroPagamentoSerieCrescentePorValorFuturo` · [Matemática financeira](README.md)

Calcula o primeiro pagamento de uma série crescente postecipada necessário para acumular um valor futuro.

```csharp
public static decimal PrimeiroPagamentoSerieCrescentePorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
```

## Como é calculado

P1 = VF × (i − g) / ((1 + i)^n − (1 + g)^n). Inverso de `MatematicaFinanceira.ValorFuturoSerieCrescente`. Com g = i, P1 = VF / (n × (1 + i)^(n − 1)).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFuturo` | `decimal` | Valor a acumular ao fim do prazo, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1. |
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

- `GeneralFinanceFormulas.CalcGrowingAnnuityPaymentFromFutureValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
