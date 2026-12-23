<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TIR

`AnaliseInvestimentos.TIR` · [Análise de investimentos](README.md)

Calcula a taxa interna de retorno de fluxos em períodos igualmente espaçados (Excel `TIR`).

```csharp
public static decimal TIR(ReadOnlySpan<decimal> fluxos, decimal chute = 0.1m)
```

## Como é calculado

A TIR é a taxa r que zera o valor presente: 0 = Σ FCt / (1 + r)^t, com t = 0 … n. O primeiro fluxo está no período 0. Com mais de uma raiz (fluxos que trocam de sinal mais de uma vez), devolve a encontrada a partir do `chute`, depois a menor da varredura. O cálculo iterativo usa double (~15 dígitos).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores, com ao menos um positivo e um negativo. |
| `chute` | `decimal` | Estimativa inicial da taxa, em fração por período (0,1 = 10%). |

## Retorno

A taxa interna de retorno por período, em fração (0,1 = 10%).

## Exemplo

```csharp
decimal tir = Math.Round(AnaliseInvestimentos.TIR(new[] { -100m, 110m }), 12); // 0,10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `fluxos` tem menos de dois valores, não tem ao menos um positivo e um negativo, ou a taxa não converge para esses fluxos. |
