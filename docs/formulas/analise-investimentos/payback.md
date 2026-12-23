<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Payback

`AnaliseInvestimentos.Payback` · [Análise de investimentos](README.md)

Calcula o payback simples de fluxos irregulares, em períodos, com interpolação linear.

```csharp
public static decimal? Payback(ReadOnlySpan<decimal> fluxos)
```

## Como é calculado

É o tempo até o fluxo acumulado deixar de ser negativo. O primeiro fluxo (período 0) é o investimento. Dentro do período t em que o acumulado passa a ser não negativo, interpola linearmente: Payback = (t − 1) + |acumulado em t − 1| / FCt. Se o primeiro fluxo já é maior ou igual a zero, devolve 0. Devolve `null` se o acumulado nunca fica não negativo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores. |

## Retorno

O payback em número de períodos (fracionário), ou `null` se o projeto nunca se paga.

## Exemplo

```csharp
// acumulado: −1000, −700, −300, +200 → 2 + 300 / 500
decimal? payback = AnaliseInvestimentos.Payback(new[] { -1000m, 300m, 400m, 500m }); // 2,6
decimal? nunca = AnaliseInvestimentos.Payback(new[] { -1000m, 100m, 100m });         // null
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `fluxos` tem menos de dois valores. |
