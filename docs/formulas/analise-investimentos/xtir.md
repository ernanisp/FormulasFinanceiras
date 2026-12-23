<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# XTIR

`AnaliseInvestimentos.XTIR` · [Análise de investimentos](README.md)

Calcula a taxa interna de retorno anual de fluxos em datas quaisquer, base de 365 dias corridos (Excel `XTIR`).

```csharp
public static decimal XTIR(ReadOnlySpan<decimal> fluxos, ReadOnlySpan<DateOnly> datas, decimal chute = 0.1m)
```

## Como é calculado

É a taxa anual r que zera 0 = Σ FCi / (1 + r)^((di − d0) / 365). O primeiro fluxo (na primeira data) não é descontado. Com mais de uma raiz, vale a regra de `AnaliseInvestimentos.TIR`. O cálculo iterativo usa double (~15 dígitos).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos de caixa, em moeda; precisa ter ao menos dois valores, com ao menos um positivo e um negativo. |
| `datas` | `ReadOnlySpan<DateOnly>` | Data de cada fluxo, na mesma ordem e com o mesmo tamanho de `fluxos`. |
| `chute` | `decimal` | Estimativa inicial da taxa anual, em fração (0,1 = 10%). |

## Retorno

A taxa interna de retorno anual, em fração (0,1 = 10%).

## Exemplo

```csharp
var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) }; // 365 dias
decimal taxa = Math.Round(AnaliseInvestimentos.XTIR(new[] { -100m, 108m }, datas), 12); // 0,08
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `fluxos` tem menos de dois valores ou não tem ao menos um positivo e um negativo, os tamanhos de `fluxos` e `datas` diferem, alguma data é anterior à primeira, ou a taxa não converge para esses fluxos. |
