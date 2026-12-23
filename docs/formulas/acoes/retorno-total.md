<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RetornoTotal

`Acoes.RetornoTotal` · [Ações](README.md)

Calcula o retorno total percentual de uma ação, incluindo dividendos.

```csharp
public static decimal RetornoTotal(decimal precoInicial, decimal precoFinal, decimal dividendos)
```

## Como é calculado

Retorno total = ((preço final − preço inicial) + dividendos) / preço inicial.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `precoInicial` | `decimal` | Preço inicial, em moeda. |
| `precoFinal` | `decimal` | Preço final, em moeda. |
| `dividendos` | `decimal` | Dividendos recebidos no período, em moeda por ação. |

## Retorno

Retorno total, em fração (0,15 = 15%).

## Exemplo

```csharp
var retorno = Acoes.RetornoTotal(100m, 110m, 5m); // 0,15
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `precoInicial` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcTotalStockReturnPercentage` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
