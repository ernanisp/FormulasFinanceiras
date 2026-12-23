<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PagamentoAntecipadoPorValorPresente

`MatematicaFinanceira.PagamentoAntecipadoPorValorPresente` · [Matemática financeira](README.md)

Calcula o pagamento periódico antecipado que amortiza um valor presente.

```csharp
public static decimal PagamentoAntecipadoPorValorPresente(decimal valorPresente, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

PMT = VP × (i / (1 − (1 + i)^(−n))) × (1 / (1 + i)). Com taxa zero, PMT = VP / n. Convenção de início de período, como a função PGTO do Excel com tipo 1.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPresente` | `decimal` | Valor financiado ou a amortizar, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero. |

## Retorno

Valor de cada pagamento, em moeda.

## Exemplo

```csharp
// Com taxa zero, PMT = VP / n
var pmt = MatematicaFinanceira.PagamentoAntecipadoPorValorPresente(1000m, 0m, 4m); // 250
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcAnnuityDuePaymentUsingPresentValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
