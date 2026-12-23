<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaEquivalente

`MatematicaFinanceira.TaxaEquivalente` · [Matemática financeira](README.md)

Calcula a taxa composta equivalente em outro prazo.

```csharp
public static decimal TaxaEquivalente(decimal taxa, decimal periodosOrigem, decimal periodosDestino)
```

## Como é calculado

i_dest = (1 + i)^(n_dest / n_orig) − 1. Os dois prazos precisam estar na mesma unidade de tempo (por exemplo, dias): a taxa informada vale para `periodosOrigem` unidades e o resultado vale para `periodosDestino` unidades.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxa` | `decimal` | Taxa composta do prazo de origem, em fração (0,21 = 21%). Precisa ser maior que −1 (−100%). |
| `periodosOrigem` | `decimal` | Tamanho do prazo ao qual a taxa informada se refere. Precisa ser maior que zero. |
| `periodosDestino` | `decimal` | Tamanho do prazo desejado, na mesma unidade de `periodosOrigem`. Não pode ser negativo. |

## Retorno

Taxa equivalente para o prazo de destino, em fração.

## Exemplo

```csharp
// 21% em 2 períodos equivale a 10% por período (1,21^(1/2) = 1,1)
var taxa = MatematicaFinanceira.TaxaEquivalente(0.21m, 2m, 1m); // 0,1
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxa` é menor ou igual a −1, quando `periodosOrigem` é menor ou igual a zero ou quando `periodosDestino` é negativo. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcHoldingPeriodReturn` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
