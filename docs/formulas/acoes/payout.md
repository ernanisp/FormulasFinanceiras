<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Payout

`Acoes.Payout` · [Ações](README.md)

Calcula o payout (parcela do lucro distribuída como dividendos).

```csharp
public static decimal Payout(decimal dividendos, decimal lucroLiquido)
```

## Como é calculado

Payout = dividendos / lucro líquido. Complementar ao índice de retenção.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividendos` | `decimal` | Dividendos distribuídos, em moeda. |
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |

## Retorno

Payout, em fração do lucro (0,30 = 30%).

## Exemplo

```csharp
var payout = Acoes.Payout(30m, 100m); // 0,30
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `lucroLiquido` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcPayoutRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcDividendPayoutRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
