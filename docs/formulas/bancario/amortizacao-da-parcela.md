<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AmortizacaoDaParcela

`Bancario.AmortizacaoDaParcela` · [Bancário](README.md)

Calcula a amortização contida numa parcela da tabela Price.

```csharp
public static decimal AmortizacaoDaParcela(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcela)
```

## Como é calculado

Amortização da parcela k = parcela − juros da parcela k (`Bancario.JurosDaParcela`). Sem arredondamento. Equivale à função PPGTO do Excel com valor futuro zero e tipo 0, mas com sinal positivo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado (PV), em moeda; precisa ser maior que zero. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1. |
| `numeroParcelas` | `int` | Número de parcelas (n); precisa ser maior que zero. |
| `parcela` | `int` | Número da parcela, de 1 a `numeroParcelas`. |

## Retorno

A amortização da parcela, em moeda.

## Exemplo

```csharp
// Exemplo da função PPGTO do Excel: 200.000 a 8% ao ano em 10 parcelas anuais, amortização da 10ª
var amortizacao = Math.Round(Bancario.AmortizacaoDaParcela(200000m, 0.08m, 10, 10), 2); // 27598,05
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorFinanciado` ou `numeroParcelas` é menor ou igual a zero, `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou `parcela` está fora de 1 a `numeroParcelas`. |
