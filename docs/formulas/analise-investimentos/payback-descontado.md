<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PaybackDescontado

`AnaliseInvestimentos.PaybackDescontado` · [Análise de investimentos](README.md)

Calcula o payback descontado de fluxos irregulares, em períodos, com interpolação linear.

```csharp
public static decimal? PaybackDescontado(ReadOnlySpan<decimal> fluxos, decimal taxaDesconto)
```

## Como é calculado

Como `AnaliseInvestimentos.Payback`, com cada fluxo trazido a valor presente: FCt / (1 + k)^t. A interpolação linear usa o fluxo descontado do período em que o acumulado vira não negativo. Com taxa zero, é igual ao payback simples. Devolve `null` se o projeto nunca se paga.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos de caixa dos períodos 0 a n, em moeda; precisa ter ao menos dois valores. |
| `taxaDesconto` | `decimal` | Taxa de desconto por período, em fração (0,1 = 10%); precisa ser maior que −1. |

## Retorno

O payback descontado em número de períodos (fracionário), ou `null` se o projeto nunca se paga.

## Exemplo

```csharp
// acumulado descontado: −100, −45,4545, +4,1322 → 1 + 45,4545 / 49,5868
decimal? payback = AnaliseInvestimentos.PaybackDescontado(new[] { -100m, 60m, 60m }, 0.10m); // ≈ 1,9167
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaDesconto` é menor ou igual a −1 (−100%). |
| `ArgumentException` | `fluxos` tem menos de dois valores. |
