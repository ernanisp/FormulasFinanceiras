<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DurationMacaulay

`RendaFixa.DurationMacaulay` · [Renda fixa](README.md)

Calcula a duration de Macaulay de fluxos em períodos igualmente espaçados.

```csharp
public static decimal DurationMacaulay(ReadOnlySpan<decimal> fluxos, decimal taxaPorPeriodo)
```

## Como é calculado

`D = Σ t × VP_t / Σ VP_t`, com `VP_t = fluxo_t / (1 + taxa)^t` e t = 1 … n: o prazo médio dos fluxos, ponderado pelo valor presente de cada um. O primeiro fluxo está a um período. A duration sai em períodos (com cupons semestrais, divida por 2 para ter anos).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos dos períodos 1 a n, em moeda (cupons e, no último, cupom mais valor de face). Não pode ser vazio. |
| `taxaPorPeriodo` | `decimal` | Taxa ao vencimento por período, em fração (0,10 = 10%); precisa ser maior que −1. |

## Retorno

A duration de Macaulay, em períodos.

## Exemplo

```csharp
// Zero-cupom: a duration é o prazo
var duration = RendaFixa.DurationMacaulay(new[] { 0m, 0m, 100m }, 0.10m); // 3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%). |
| `ArgumentException` | `fluxos` é vazio, ou o valor presente dos fluxos é zero. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
