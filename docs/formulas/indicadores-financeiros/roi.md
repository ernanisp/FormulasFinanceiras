<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ROI

`IndicadoresFinanceiros.ROI` · [Indicadores financeiros](README.md)

Calcula o retorno sobre o investimento (ROI).

```csharp
public static decimal ROI(decimal valorObtido, decimal custoInvestimento)
```

## Como é calculado

ROI = (valor obtido − custo do investimento) / custo do investimento. Quanto maior, melhor; negativo indica perda. Não considera o prazo do investimento.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorObtido` | `decimal` | Valor total obtido com o investimento (ganho bruto), em moeda. |
| `custoInvestimento` | `decimal` | Custo do investimento, em moeda. |

## Retorno

Retorno em fração (0,2 = 20%).

## Exemplo

```csharp
var roi = IndicadoresFinanceiros.ROI(1200m, 1000m); // 0,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `custoInvestimento` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcReturnOnInvestment` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcReturnOnInvestment` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
