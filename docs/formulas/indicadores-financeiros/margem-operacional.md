<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MargemOperacional

`IndicadoresFinanceiros.MargemOperacional` · [Indicadores financeiros](README.md)

Calcula a margem operacional.

```csharp
public static decimal MargemOperacional(decimal lucroOperacional, decimal receitaLiquida)
```

## Como é calculado

Margem operacional = lucro operacional / receita líquida. Quanto maior, melhor a eficiência da operação antes de resultado financeiro e impostos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroOperacional` | `decimal` | Lucro operacional do período, em moeda. |
| `receitaLiquida` | `decimal` | Receita líquida do período, em moeda. |

## Retorno

Margem em fração (0,2 = 20%).

## Exemplo

```csharp
var margem = IndicadoresFinanceiros.MargemOperacional(200m, 1000m); // 0,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `receitaLiquida` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcOperatingMargin` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
