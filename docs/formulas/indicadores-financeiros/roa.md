<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ROA

`IndicadoresFinanceiros.ROA` · [Indicadores financeiros](README.md)

Calcula o retorno sobre o ativo total (ROA).

```csharp
public static decimal ROA(decimal lucroLiquido, decimal ativoTotal)
```

## Como é calculado

ROA = lucro líquido / ativo total. Quanto maior, melhor o aproveitamento dos ativos. Por convenção, use o ativo total médio do período quando o lucro for de um período inteiro.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `ativoTotal` | `decimal` | Ativo total (de preferência médio), em moeda. |

## Retorno

Retorno em fração do período (0,1 = 10%).

## Exemplo

```csharp
var roa = IndicadoresFinanceiros.ROA(100m, 1000m); // 0,1
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `ativoTotal` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcReturnOnAssets` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcReturnOnAssets` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
