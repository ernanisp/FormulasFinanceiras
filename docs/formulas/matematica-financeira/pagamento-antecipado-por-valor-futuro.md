<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PagamentoAntecipadoPorValorFuturo

`MatematicaFinanceira.PagamentoAntecipadoPorValorFuturo` · [Matemática financeira](README.md)

Calcula o pagamento periódico antecipado necessário para acumular um valor futuro.

```csharp
public static decimal PagamentoAntecipadoPorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

PMT = VF × (i / ((1 + i)^n − 1)) × (1 / (1 + i)). Com taxa zero, PMT = VF / n. Convenção de início de período, como a função PGTO do Excel com tipo 1.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFuturo` | `decimal` | Valor a acumular ao fim do prazo, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero. |

## Retorno

Valor de cada pagamento, em moeda.

## Exemplo

```csharp
// Com taxa zero, PMT = VF / n
var pmt = MatematicaFinanceira.PagamentoAntecipadoPorValorFuturo(1000m, 0m, 4m); // 250
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcAnnuityDuePaymentUsingFutureValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
