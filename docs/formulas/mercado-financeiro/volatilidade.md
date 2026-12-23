<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Volatilidade

`MercadoFinanceiro.Volatilidade` · [Mercado financeiro](README.md)

Calcula a volatilidade de uma série de retornos: o desvio padrão amostral.

```csharp
public static decimal Volatilidade(ReadOnlySpan<decimal> retornos)
```

## Como é calculado

`σ = √(Σ (r_t − r̄)² / (n − 1))`, o desvio padrão amostral, como a função DESVPAD.A do Excel. Sai na unidade de período dos retornos (retornos diários dão volatilidade diária); para anualizar, use `MercadoFinanceiro.AnualizarVolatilidade`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `retornos` | `ReadOnlySpan<decimal>` | Retornos de cada período, em fração (0,01 = 1%). Precisa ter pelo menos dois valores. |

## Retorno

A volatilidade por período, em fração (0,02 = 2%).

## Exemplo

```csharp
// média 4%; desvios de −2, 0 e +2 pontos: √((0,0004 + 0 + 0,0004) / 2)
var volatilidade = MercadoFinanceiro.Volatilidade(new[] { 0.02m, 0.04m, 0.06m }); // 0,02
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `retornos` tem menos de dois valores. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
