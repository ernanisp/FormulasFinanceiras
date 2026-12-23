<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RetornoTotalEmValor

`Acoes.RetornoTotalEmValor` · [Ações](README.md)

Calcula o retorno total de uma ação em valor monetário, incluindo dividendos.

```csharp
public static decimal RetornoTotalEmValor(decimal precoInicial, decimal precoFinal, decimal dividendos)
```

## Como é calculado

Retorno total em valor = (preço final − preço inicial) + dividendos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `precoInicial` | `decimal` | Preço inicial, em moeda. |
| `precoFinal` | `decimal` | Preço final, em moeda. |
| `dividendos` | `decimal` | Dividendos recebidos no período, em moeda por ação. |

## Retorno

Retorno total, em moeda por ação.

## Exemplo

```csharp
var retorno = Acoes.RetornoTotalEmValor(100m, 110m, 5m); // 15
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcTotalStockReturnCash` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
