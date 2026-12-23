<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IndiceSharpe

`MercadoFinanceiro.IndiceSharpe` · [Mercado financeiro](README.md)

Calcula o índice de Sharpe: o retorno em excesso por unidade de volatilidade.

```csharp
public static decimal IndiceSharpe(decimal retornoCarteira, decimal taxaLivreRisco, decimal volatilidade)
```

## Como é calculado

`Sharpe = (retorno da carteira − taxa livre de risco) / volatilidade`. As três entradas precisam estar no mesmo período (por exemplo, todas anuais). No Brasil, o CDI costuma ser a taxa livre de risco de referência.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `retornoCarteira` | `decimal` | Retorno da carteira no período, em fração (0,15 = 15%). |
| `taxaLivreRisco` | `decimal` | Taxa livre de risco do mesmo período, em fração (0,10 = 10%). |
| `volatilidade` | `decimal` | Volatilidade da carteira no mesmo período, em fração; precisa ser maior que zero. |

## Retorno

O índice de Sharpe, adimensional.

## Exemplo

```csharp
var sharpe = MercadoFinanceiro.IndiceSharpe(0.15m, 0.10m, 0.20m); // 0,25
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `volatilidade` é menor ou igual a zero. |
