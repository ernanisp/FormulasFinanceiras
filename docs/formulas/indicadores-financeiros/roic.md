<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ROIC

`IndicadoresFinanceiros.ROIC` · [Indicadores financeiros](README.md)

Calcula o retorno sobre o capital investido (ROIC).

```csharp
public static decimal ROIC(decimal ebit, decimal aliquotaImposto, decimal capitalInvestido)
```

## Como é calculado

ROIC = EBIT × (1 − alíquota de imposto) / capital investido. O numerador é o resultado operacional após impostos (NOPAT). Quanto maior, melhor; compare com o custo de capital. A alíquota não é validada.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ebit` | `decimal` | Resultado operacional antes de juros e impostos (EBIT), em moeda. |
| `aliquotaImposto` | `decimal` | Alíquota de imposto sobre o resultado, em fração (0,34 = 34%). |
| `capitalInvestido` | `decimal` | Capital investido, em moeda. A definição (por exemplo, quais dívidas entram) é do chamador. |

## Retorno

Retorno em fração do período (0,33 = 33%).

## Exemplo

```csharp
var roic = IndicadoresFinanceiros.ROIC(1000m, 0.34m, 2000m); // 0,33
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `capitalInvestido` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcReturnOnCapital` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
