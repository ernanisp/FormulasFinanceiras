<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Covariancia

`MercadoFinanceiro.Covariancia` · [Mercado financeiro](README.md)

Calcula a covariância amostral entre duas séries de retornos.

```csharp
public static decimal Covariancia(ReadOnlySpan<decimal> serieX, ReadOnlySpan<decimal> serieY)
```

## Como é calculado

`cov = Σ (x_t − x̄)(y_t − ȳ) / (n − 1)`, com os valores dos mesmos períodos, como a função COVARIAÇÃO.A do Excel. Positiva quando as séries tendem a subir juntas; negativa quando uma sobe enquanto a outra cai.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `serieX` | `ReadOnlySpan<decimal>` | Primeira série (por exemplo, retornos de um ativo), em fração. Precisa ter pelo menos dois valores. |
| `serieY` | `ReadOnlySpan<decimal>` | Segunda série, dos mesmos períodos, com o mesmo tamanho de `serieX`. |

## Retorno

A covariância amostral, no quadrado da unidade das séries.

## Exemplo

```csharp
// Exemplo da função COVARIAÇÃO.A do Excel
var covariancia = Math.Round(MercadoFinanceiro.Covariancia(new[] { 2m, 4m, 8m }, new[] { 5m, 11m, 12m }), 9); // 9,666666667
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `serieX` tem menos de dois valores, ou as séries têm tamanhos diferentes (parâmetro `serieY`). |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
