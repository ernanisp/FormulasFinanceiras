<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MargemBruta

`IndicadoresFinanceiros.MargemBruta` · [Indicadores financeiros](README.md)

Calcula a margem bruta.

```csharp
public static decimal MargemBruta(decimal lucroBruto, decimal receitaLiquida)
```

## Como é calculado

Margem bruta = lucro bruto / receita líquida. Quanto maior, mais sobra de cada real vendido depois do custo das mercadorias ou serviços.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroBruto` | `decimal` | Lucro bruto do período, em moeda. |
| `receitaLiquida` | `decimal` | Receita líquida do período, em moeda. |

## Retorno

Margem em fração (0,4 = 40%).

## Exemplo

```csharp
var margem = IndicadoresFinanceiros.MargemBruta(400m, 1000m); // 0,4
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `receitaLiquida` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcGrossProfitMargin` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
