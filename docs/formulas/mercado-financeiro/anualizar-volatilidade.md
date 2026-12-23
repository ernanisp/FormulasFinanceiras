<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AnualizarVolatilidade

`MercadoFinanceiro.AnualizarVolatilidade` · [Mercado financeiro](README.md)

Converte a volatilidade de um período para a anual, pela raiz do número de períodos.

```csharp
public static decimal AnualizarVolatilidade(decimal volatilidadePorPeriodo, decimal periodosPorAno)
```

## Como é calculado

`σ_anual = σ_período × √(períodos por ano)`. Supõe retornos independentes entre os períodos. Use 252 para retornos diários em dias úteis, 12 para mensais.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `volatilidadePorPeriodo` | `decimal` | Volatilidade de um período, em fração; não pode ser negativa. |
| `periodosPorAno` | `decimal` | Quantidade de períodos em um ano (252, 12…); precisa ser maior que zero. |

## Retorno

A volatilidade anual, em fração (0,20 = 20% a.a.).

## Exemplo

```csharp
// 1% ao mês × √12
var anual = Math.Round(MercadoFinanceiro.AnualizarVolatilidade(0.01m, 12m), 6); // 0,034641
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `volatilidadePorPeriodo` é negativa, ou `periodosPorAno` é menor ou igual a zero. |
