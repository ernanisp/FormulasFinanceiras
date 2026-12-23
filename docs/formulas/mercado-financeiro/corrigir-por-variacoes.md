<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CorrigirPorVariacoes

`MercadoFinanceiro.CorrigirPorVariacoes` · [Mercado financeiro](README.md)

Corrige um valor por uma sequência de variações de índice (por exemplo, o IPCA mensal).

```csharp
public static decimal CorrigirPorVariacoes(decimal valor, ReadOnlySpan<decimal> variacoesPorPeriodo)
```

## Como é calculado

Valor corrigido = valor × (1 + retorno acumulado), em que o retorno acumulado é Π(1 + variação) − 1 sobre todos os períodos. Uma sequência vazia devolve o valor original.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valor` | `decimal` | Valor a corrigir, em moeda. |
| `variacoesPorPeriodo` | `ReadOnlySpan<decimal>` | Variação do índice em cada período, em fração (0,01 = 1%). |

## Retorno

Valor corrigido, em moeda.

## Exemplo

```csharp
var corrigido = MercadoFinanceiro.CorrigirPorVariacoes(1000m, new[] { 0.01m, 0.02m }); // 1030,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Alguma variação em `variacoesPorPeriodo` é menor que −100% (−1). |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
