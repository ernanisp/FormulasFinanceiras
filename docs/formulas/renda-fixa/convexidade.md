<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Convexidade

`RendaFixa.Convexidade` · [Renda fixa](README.md)

Calcula a convexidade de fluxos em períodos igualmente espaçados.

```csharp
public static decimal Convexidade(ReadOnlySpan<decimal> fluxos, decimal taxaPorPeriodo)
```

## Como é calculado

`C = Σ t × (t + 1) × VP_t / (Σ VP_t × (1 + taxa)²)`, com `VP_t = fluxo_t / (1 + taxa)^t` e t = 1 … n. É a segunda derivada do preço em relação à taxa, dividida pelo preço. Sai em períodos ao quadrado (com cupons semestrais, divida por 4 para ter anos ao quadrado).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos dos períodos 1 a n, em moeda. Não pode ser vazio. |
| `taxaPorPeriodo` | `decimal` | Taxa ao vencimento por período, em fração (0,10 = 10%); precisa ser maior que −1. |

## Retorno

A convexidade, em períodos ao quadrado.

## Exemplo

```csharp
// Zero-cupom de 1 período a taxa zero: 1 × 2
var convexidade = RendaFixa.Convexidade(new[] { 100m }, 0m); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%). |
| `ArgumentException` | `fluxos` é vazio, ou o valor presente dos fluxos é zero. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
