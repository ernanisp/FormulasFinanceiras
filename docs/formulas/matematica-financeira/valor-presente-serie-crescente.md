<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresenteSerieCrescente

`MatematicaFinanceira.ValorPresenteSerieCrescente` · [Matemática financeira](README.md)

Calcula o valor presente de uma série de pagamentos postecipados que crescem a taxa constante.

```csharp
public static decimal ValorPresenteSerieCrescente(decimal primeiroPagamento, decimal taxaPorPeriodo, decimal taxaCrescimento, decimal numeroPeriodos)
```

## Como é calculado

VP = P1 / (i − g) × (1 − ((1 + g) / (1 + i))^n), em que P1 é o primeiro pagamento, pago ao fim do primeiro período, e cada pagamento seguinte cresce à taxa g. Com g = i, VP = n × P1 / (1 + i) (limite quando g tende a i).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `primeiroPagamento` | `decimal` | Valor do primeiro pagamento, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que −1. |
| `taxaCrescimento` | `decimal` | Taxa de crescimento dos pagamentos por período, em fração (0,05 = 5%). Precisa ser maior que −1. |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo das taxas. Não pode ser negativo. |

## Retorno

Valor presente da série, em moeda.

## Exemplo

```csharp
// Com um único pagamento, VP = P1 / (1 + i)
var vp = MatematicaFinanceira.ValorPresenteSerieCrescente(110m, 0.1m, 0.05m, 1m); // 100
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` ou `taxaCrescimento` é menor ou igual a −1, ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValueOfGrowingAnnuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
