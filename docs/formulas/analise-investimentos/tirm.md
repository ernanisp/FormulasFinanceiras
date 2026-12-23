<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TIRM

`AnaliseInvestimentos.TIRM` · [Análise de investimentos](README.md)

Calcula a taxa interna de retorno modificada (Excel `MTIR`).

```csharp
public static decimal TIRM(ReadOnlySpan<decimal> fluxos, decimal taxaFinanciamento, decimal taxaReinvestimento)
```

## Como é calculado

TIRM = (VF dos positivos / −VP dos negativos)^(1/n) − 1, com n = número de fluxos − 1. Desconta os fluxos negativos à `taxaFinanciamento` até o período 0 e capitaliza os positivos à `taxaReinvestimento` até o último período.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores, com ao menos um positivo e um negativo. |
| `taxaFinanciamento` | `decimal` | Taxa por período, em fração (0,1 = 10%), que desconta os fluxos negativos; precisa ser maior que −1. |
| `taxaReinvestimento` | `decimal` | Taxa por período, em fração (0,12 = 12%), que capitaliza os fluxos positivos; precisa ser maior que −1. |

## Retorno

A taxa interna de retorno modificada por período, em fração.

## Exemplo

```csharp
decimal tirm = Math.Round(AnaliseInvestimentos.TIRM(new[] { -100m, 0m, 121m }, 0.3m, 0.4m), 12); // 0,10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaFinanciamento` ou `taxaReinvestimento` é menor ou igual a −1 (−100%). |
| `ArgumentException` | `fluxos` tem menos de dois valores ou não tem ao menos um positivo e um negativo. |
| `OverflowException` | Um fator de desconto ou de capitalização não cabe em `Decimal` (taxa perto de −100% ou muito alta, com muitos fluxos). |
