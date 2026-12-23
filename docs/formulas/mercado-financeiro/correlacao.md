<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Correlacao

`MercadoFinanceiro.Correlacao` · [Mercado financeiro](README.md)

Calcula o coeficiente de correlação de Pearson entre duas séries de retornos.

```csharp
public static decimal Correlacao(ReadOnlySpan<decimal> serieX, ReadOnlySpan<decimal> serieY)
```

## Como é calculado

`ρ = Σ (x_t − x̄)(y_t − ȳ) / √(Σ (x_t − x̄)² × Σ (y_t − ȳ)²)`, como a função CORREL do Excel. Vai de −1 a 1: perto de 1, as séries andam juntas; perto de −1, em sentidos opostos; perto de 0, sem relação linear. É a medida usada para avaliar a diversificação de uma carteira.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `serieX` | `ReadOnlySpan<decimal>` | Primeira série (por exemplo, retornos de um ativo), em fração. Precisa ter pelo menos dois valores. |
| `serieY` | `ReadOnlySpan<decimal>` | Segunda série, dos mesmos períodos, com o mesmo tamanho de `serieX`. |

## Retorno

O coeficiente de correlação, adimensional, de −1 a 1.

## Exemplo

```csharp
// Exemplo da função CORREL do Excel
var correlacao = Math.Round(MercadoFinanceiro.Correlacao(new[] { 3m, 2m, 4m, 5m, 6m }, new[] { 9m, 7m, 12m, 15m, 17m }), 9); // 0,997054486
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `serieX` tem menos de dois valores, as séries têm tamanhos diferentes, ou alguma série tem todos os valores iguais (sem variância). |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
