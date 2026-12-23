<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Beta

`Acoes.Beta` · [Ações](README.md)

Calcula o beta de um ativo a partir das séries de retornos do ativo e do mercado.

```csharp
public static decimal Beta(ReadOnlySpan<decimal> retornosAtivo, ReadOnlySpan<decimal> retornosMercado)
```

## Como é calculado

`β = cov(ativo, mercado) / var(mercado)`, com os retornos dos mesmos períodos. É a inclinação da regressão linear dos retornos do ativo sobre os do mercado, como a função INCLINAÇÃO do Excel. Os denominadores n − 1 da covariância e da variância se cancelam. O resultado alimenta o `Acoes.CAPM`. No Brasil, o Ibovespa costuma ser o mercado de referência.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `retornosAtivo` | `ReadOnlySpan<decimal>` | Retornos do ativo em cada período, em fração. Precisa ter pelo menos dois valores. |
| `retornosMercado` | `ReadOnlySpan<decimal>` | Retornos do mercado nos mesmos períodos, em fração, com o mesmo tamanho de `retornosAtivo`. |

## Retorno

O beta do ativo, adimensional.

## Exemplo

```csharp
// O ativo sobe e cai o dobro do mercado
var beta = Acoes.Beta(new[] { 0.02m, -0.04m, 0.06m }, new[] { 0.01m, -0.02m, 0.03m }); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `retornosAtivo` tem menos de dois valores, as séries têm tamanhos diferentes, ou os retornos do mercado são todos iguais (variância zero; parâmetro `retornosMercado`). |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
