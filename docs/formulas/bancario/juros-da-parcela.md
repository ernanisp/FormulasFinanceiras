<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# JurosDaParcela

`Bancario.JurosDaParcela` · [Bancário](README.md)

Calcula os juros contidos numa parcela da tabela Price.

```csharp
public static decimal JurosDaParcela(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcela)
```

## Como é calculado

Juros da parcela k = saldo devedor depois de k − 1 parcelas × i, com a parcela de `Bancario.ParcelaPrice` e o saldo de `Bancario.SaldoDevedor`. Sem arredondamento: para o cronograma em centavos, use `Bancario.TabelaPrice`. Equivale à função IPGTO do Excel com valor futuro zero e tipo 0, mas com sinal positivo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado (PV), em moeda; precisa ser maior que zero. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1. |
| `numeroParcelas` | `int` | Número de parcelas (n); precisa ser maior que zero. |
| `parcela` | `int` | Número da parcela, de 1 a `numeroParcelas`. |

## Retorno

Os juros da parcela, em moeda.

## Exemplo

```csharp
// Exemplo da função IPGTO do Excel: 8.000 a 10% ao ano em 3 parcelas anuais, juros da 3ª
var juros = Math.Round(Bancario.JurosDaParcela(8000m, 0.10m, 3, 3), 2); // 292,45
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorFinanciado` ou `numeroParcelas` é menor ou igual a zero, `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou `parcela` está fora de 1 a `numeroParcelas`. |
