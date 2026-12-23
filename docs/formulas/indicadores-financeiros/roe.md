<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ROE

`IndicadoresFinanceiros.ROE` · [Indicadores financeiros](README.md)

Calcula o retorno sobre o patrimônio líquido (ROE).

```csharp
public static decimal ROE(decimal lucroLiquido, decimal patrimonioLiquido)
```

## Como é calculado

ROE = lucro líquido / patrimônio líquido. Quanto maior, melhor a remuneração do capital dos sócios. Por convenção, use o patrimônio líquido médio do período. Patrimônio líquido negativo produz um ROE sem sentido econômico.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `patrimonioLiquido` | `decimal` | Patrimônio líquido (de preferência médio), em moeda. |

## Retorno

Retorno em fração do período (0,2 = 20%).

## Exemplo

```csharp
var roe = IndicadoresFinanceiros.ROE(100m, 500m); // 0,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `patrimonioLiquido` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcReturnOnEquity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcReturnOnEquity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
