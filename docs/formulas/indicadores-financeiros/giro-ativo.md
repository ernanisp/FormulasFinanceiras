<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# GiroAtivo

`IndicadoresFinanceiros.GiroAtivo` · [Indicadores financeiros](README.md)

Calcula o giro do ativo.

```csharp
public static decimal GiroAtivo(decimal receitaLiquida, decimal ativoTotal)
```

## Como é calculado

Giro do ativo = receita líquida / ativo total. Quanto maior, mais receita cada real de ativo gera. Por convenção, use o ativo total médio.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `receitaLiquida` | `decimal` | Receita líquida do período, em moeda. |
| `ativoTotal` | `decimal` | Ativo total (de preferência médio), em moeda. |

## Retorno

Giro em vezes por período.

## Exemplo

```csharp
var giro = IndicadoresFinanceiros.GiroAtivo(2000m, 1000m); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `ativoTotal` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcAssetTurnoverRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcAssetTurnover` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
