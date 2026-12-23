<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoSobreReceita

`Acoes.PrecoSobreReceita` · [Ações](README.md)

Calcula o múltiplo preço/receita por ação (P/S).

```csharp
public static decimal PrecoSobreReceita(decimal preco, decimal receitaPorAcao)
```

## Como é calculado

P/S = preço da ação / receita por ação.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `preco` | `decimal` | Preço da ação, em moeda. |
| `receitaPorAcao` | `decimal` | Receita por ação, em moeda por ação. |

## Retorno

Múltiplo preço/receita, em vezes.

## Exemplo

```csharp
var ps = Acoes.PrecoSobreReceita(20m, 10m); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `receitaPorAcao` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcPriceSalesRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcPriceToSalesRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
