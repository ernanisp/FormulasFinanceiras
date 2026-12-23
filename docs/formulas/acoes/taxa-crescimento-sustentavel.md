<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaCrescimentoSustentavel

`Acoes.TaxaCrescimentoSustentavel` · [Ações](README.md)

Calcula a taxa de crescimento sustentável dos lucros.

```csharp
public static decimal TaxaCrescimentoSustentavel(decimal indiceRetencao, decimal roe)
```

## Como é calculado

Taxa de crescimento sustentável = índice de retenção × ROE (retorno sobre o patrimônio líquido).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `indiceRetencao` | `decimal` | Índice de retenção de lucros, em fração (0,60 = 60%). |
| `roe` | `decimal` | Retorno sobre o patrimônio líquido, em fração (0,20 = 20%). |

## Retorno

Taxa de crescimento sustentável, em fração por período (0,12 = 12%).

## Exemplo

```csharp
var g = Acoes.TaxaCrescimentoSustentavel(0.60m, 0.20m); // 0,12
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcGrowthRate` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
