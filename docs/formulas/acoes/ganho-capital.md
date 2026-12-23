<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# GanhoCapital

`Acoes.GanhoCapital` · [Ações](README.md)

Calcula o ganho de capital percentual de uma ação.

```csharp
public static decimal GanhoCapital(decimal precoInicial, decimal precoFinal)
```

## Como é calculado

Ganho de capital = (preço final − preço inicial) / preço inicial. Não inclui dividendos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `precoInicial` | `decimal` | Preço inicial, em moeda. |
| `precoFinal` | `decimal` | Preço final, em moeda. |

## Retorno

Ganho de capital, em fração (0,10 = 10%).

## Exemplo

```csharp
var ganho = Acoes.GanhoCapital(100m, 110m); // 0,10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `precoInicial` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcCapitalGainsYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
