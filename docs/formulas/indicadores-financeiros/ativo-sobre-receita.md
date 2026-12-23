<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AtivoSobreReceita

`IndicadoresFinanceiros.AtivoSobreReceita` · [Indicadores financeiros](README.md)

Calcula a relação entre o ativo total e a receita líquida (inverso do giro do ativo).

```csharp
public static decimal AtivoSobreReceita(decimal ativoTotal, decimal receitaLiquida)
```

## Como é calculado

Ativo sobre receita = ativo total / receita líquida. Quanto menor, menos ativo é necessário para gerar cada real de receita.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativoTotal` | `decimal` | Ativo total, em moeda. |
| `receitaLiquida` | `decimal` | Receita líquida do período, em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var indice = IndicadoresFinanceiros.AtivoSobreReceita(1000m, 2000m); // 0,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `receitaLiquida` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcAssetToSalesRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
