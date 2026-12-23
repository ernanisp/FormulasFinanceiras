<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorEconomicoAgregado

`IndicadoresFinanceiros.ValorEconomicoAgregado` · [Indicadores financeiros](README.md)

Calcula o valor econômico agregado no período (lucro econômico).

```csharp
public static decimal ValorEconomicoAgregado(decimal ebit, decimal aliquotaImposto, decimal capitalInvestido, decimal custoCapital)
```

## Como é calculado

Valor econômico agregado = NOPAT − custo de capital × capital investido, com NOPAT = EBIT × (1 − alíquota). Positivo quando o negócio rende acima do custo do capital que usa, isto é, quando o `IndicadoresFinanceiros.ROIC` supera o custo de capital. É a conta conhecida pelo nome comercial EVA. O custo de capital pode vir de `AnaliseInvestimentos.WACC`. A alíquota não é validada.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ebit` | `decimal` | Resultado operacional antes de juros e impostos (EBIT), em moeda. |
| `aliquotaImposto` | `decimal` | Alíquota de imposto sobre o resultado, em fração (0,34 = 34%). |
| `capitalInvestido` | `decimal` | Capital investido, em moeda. A definição é do chamador, a mesma do `IndicadoresFinanceiros.ROIC`. |
| `custoCapital` | `decimal` | Custo de capital do período, em fração (0,12 = 12%). |

## Retorno

O valor econômico agregado, em moeda.

## Exemplo

```csharp
// 1000 × (1 − 34%) − 12% × 2000
var valor = IndicadoresFinanceiros.ValorEconomicoAgregado(1000m, 0.34m, 2000m, 0.12m); // 420
```
