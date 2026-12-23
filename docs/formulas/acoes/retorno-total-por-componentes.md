<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RetornoTotalPorComponentes

`Acoes.RetornoTotalPorComponentes` · [Ações](README.md)

Calcula o retorno total somando seus componentes: dividend yield e ganho de capital.

```csharp
public static decimal RetornoTotalPorComponentes(decimal dividendYield, decimal ganhoCapital)
```

## Como é calculado

Retorno total = dividend yield + ganho de capital (ambos sobre o preço inicial).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividendYield` | `decimal` | Dividend yield do período, em fração (0,05 = 5%). |
| `ganhoCapital` | `decimal` | Ganho de capital do período, em fração (0,10 = 10%). |

## Retorno

Retorno total, em fração (0,15 = 15%).

## Exemplo

```csharp
var retorno = Acoes.RetornoTotalPorComponentes(0.05m, 0.10m); // 0,15
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcTotalStockReturnFromYields` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
