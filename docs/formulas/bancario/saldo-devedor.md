<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# SaldoDevedor

`Bancario.SaldoDevedor` · [Bancário](README.md)

Calcula o saldo devedor de um financiamento depois de pagas algumas parcelas.

```csharp
public static decimal SaldoDevedor(decimal valorFinanciado, decimal parcela, decimal taxaPorPeriodo, decimal parcelasPagas)
```

## Como é calculado

Saldo = PV × (1 + i)^k − Parcela × ((1 + i)^k − 1) / i. Parcelas de fim de período; com taxa zero, Saldo = PV − Parcela × k (equivale ao Excel `VF`). O resultado não é limitado a zero: pagar mais que o necessário gera saldo negativo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado (PV), em moeda. |
| `parcela` | `decimal` | Valor de cada parcela paga, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1. |
| `parcelasPagas` | `decimal` | Número de parcelas já pagas (k), na mesma unidade de tempo da taxa; não pode ser negativo. |

## Retorno

O saldo devedor depois de `parcelasPagas` parcelas, em moeda.

## Exemplo

```csharp
// taxa zero: 1200 − 300 × 1
decimal saldo = Bancario.SaldoDevedor(1200m, 300m, 0m, 1m); // 900
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou `parcelasPagas` é negativo. |

## Nome na biblioteca original

- `BankingFormulas.CalcBalloonBalanceOfLoan` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `BankingFormulas.CalcRemainingBalanceOnLoan` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
