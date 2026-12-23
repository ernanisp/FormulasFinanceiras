<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorFuturoSerieCrescente

`MatematicaFinanceira.ValorFuturoSerieCrescente` · [Matemática financeira](README.md)

Calcula o valor futuro de uma série de pagamentos postecipados que crescem a taxa constante.

```csharp
public static decimal ValorFuturoSerieCrescente(decimal primeiroPagamento, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
```

## Como é calculado

VF = P1 × ((1 + i)^n − (1 + g)^n) / (i − g), em que P1 é o primeiro pagamento, pago ao fim do primeiro período, e cada pagamento seguinte cresce à taxa g. Com g = i, VF = n × P1 × (1 + i)^(n − 1) (limite quando g tende a i).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `primeiroPagamento` | `decimal` | Valor do primeiro pagamento, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1. |
| `taxaCrescimento` | `decimal` | Taxa de crescimento dos pagamentos por período, em fração (0,05 = 5%). Precisa ser maior que −1. |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo das taxas. Não pode ser negativo. |

## Retorno

Valor futuro da série, no instante do último pagamento, em moeda.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` ou `taxaCrescimento` é menor ou igual a −1, ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcFutureValueOfGrowingAnnuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
