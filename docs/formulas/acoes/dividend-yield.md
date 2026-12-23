<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DividendYield

`Acoes.DividendYield` · [Ações](README.md)

Calcula o dividend yield.

```csharp
public static decimal DividendYield(decimal dividendosPorAcao, decimal precoAcao)
```

## Como é calculado

Dividend yield = dividendos por ação / preço da ação. Resultado em fração do preço (0,05 = 5%).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividendosPorAcao` | `decimal` | Dividendos por ação no período, em moeda por ação. |
| `precoAcao` | `decimal` | Preço da ação, em moeda. |

## Retorno

Dividend yield, em fração (0,05 = 5%).

## Exemplo

```csharp
var dy = Acoes.DividendYield(2m, 40m); // 0,05
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `precoAcao` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcDividendYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcDividendYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcRateOfReturn` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
