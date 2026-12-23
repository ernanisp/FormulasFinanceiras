<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AmortizacaoAcumulada

`Bancario.AmortizacaoAcumulada` · [Bancário](README.md)

Soma as amortizações das parcelas de um intervalo da tabela Price.

```csharp
public static decimal AmortizacaoAcumulada(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, int parcelaInicial, int parcelaFinal)
```

## Como é calculado

Amortização acumulada = saldo devedor depois de inicial − 1 parcelas − saldo devedor depois de final parcelas (`Bancario.SaldoDevedor`). Sem arredondamento. Equivale à função PGTOCAPACUM do Excel com tipo 0, mas com sinal positivo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado (PV), em moeda; precisa ser maior que zero. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1. |
| `numeroParcelas` | `int` | Número de parcelas (n); precisa ser maior que zero. |
| `parcelaInicial` | `int` | Primeira parcela do intervalo, de 1 a `numeroParcelas`. |
| `parcelaFinal` | `int` | Última parcela do intervalo, de `parcelaInicial` a `numeroParcelas`. |

## Retorno

A soma das amortizações das parcelas do intervalo, em moeda.

## Exemplo

```csharp
// Exemplo da função PGTOCAPACUM do Excel: 125.000 a 9% ao ano em 360 meses, amortização do 2º ano
var amortizacao = Math.Round(Bancario.AmortizacaoAcumulada(125000m, 0.09m / 12, 360, 13, 24), 7); // 934,1071234
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorFinanciado` ou `numeroParcelas` é menor ou igual a zero, `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou as parcelas estão fora de 1 a `numeroParcelas`. |
| `ArgumentException` | `parcelaInicial` é maior que `parcelaFinal` (parâmetro `parcelaFinal`). |
