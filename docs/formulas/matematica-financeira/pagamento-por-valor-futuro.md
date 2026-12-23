<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PagamentoPorValorFuturo

`MatematicaFinanceira.PagamentoPorValorFuturo` · [Matemática financeira](README.md)

Calcula o pagamento periódico postecipado necessário para acumular um valor futuro.

```csharp
public static decimal PagamentoPorValorFuturo(decimal valorFuturo, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

PMT = VF × i / ((1 + i)^n − 1). Com taxa zero, PMT = VF / n. Convenção de fim de período, como a função PGTO do Excel com tipo 0.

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
var pmt = MatematicaFinanceira.PagamentoPorValorFuturo(1000m, 0m, 4m); // 250
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcAnnuityPaymentFutureValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
