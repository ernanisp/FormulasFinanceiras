<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PremioRisco

`MercadoFinanceiro.PremioRisco` · [Mercado financeiro](README.md)

Calcula o prêmio de risco de um ativo.

```csharp
public static decimal PremioRisco(decimal retornoAtivo, decimal taxaLivreRisco)
```

## Como é calculado

Prêmio de risco = retorno do ativo − taxa livre de risco. Não valida os argumentos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `retornoAtivo` | `decimal` | Retorno do ativo, em fração (0,12 = 12%). |
| `taxaLivreRisco` | `decimal` | Taxa livre de risco do mesmo período, em fração (0,04 = 4%). |

## Retorno

Prêmio de risco, em fração (0,08 = 8%).

## Exemplo

```csharp
var premio = MercadoFinanceiro.PremioRisco(0.12m, 0.04m); // 0,08
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcRiskPremium` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
