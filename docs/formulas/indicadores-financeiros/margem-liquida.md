<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MargemLiquida

`IndicadoresFinanceiros.MargemLiquida` · [Indicadores financeiros](README.md)

Calcula a margem líquida.

```csharp
public static decimal MargemLiquida(decimal lucroLiquido, decimal receitaLiquida)
```

## Como é calculado

Margem líquida = lucro líquido / receita líquida. Quanto maior, mais do faturamento vira lucro; prejuízo gera margem negativa.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `receitaLiquida` | `decimal` | Receita líquida do período, em moeda. |

## Retorno

Margem em fração (0,1 = 10%).

## Exemplo

```csharp
var margem = IndicadoresFinanceiros.MargemLiquida(100m, 1000m); // 0,1
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `receitaLiquida` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcNetProfitMargin` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcProfitMargin` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
