<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LucroEstimadoPorMargem

`Acoes.LucroEstimadoPorMargem` · [Ações](README.md)

Calcula o lucro estimado a partir da receita projetada e da margem líquida projetada.

```csharp
public static decimal LucroEstimadoPorMargem(decimal receitaProjetada, decimal margemLiquidaProjetada)
```

## Como é calculado

Lucro estimado = receita projetada × margem líquida projetada.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `receitaProjetada` | `decimal` | Receita projetada, em moeda. |
| `margemLiquidaProjetada` | `decimal` | Margem líquida projetada, em fração (0,10 = 10%). |

## Retorno

Lucro estimado, em moeda.

## Exemplo

```csharp
var lucro = Acoes.LucroEstimadoPorMargem(1000m, 0.10m); // 100
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcEstimatedEarningsWithProfitMargin` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
