<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ParcelaComBalao

`Bancario.ParcelaComBalao` · [Bancário](README.md)

Calcula a parcela de um financiamento com pagamento de balão no fim do prazo.

```csharp
public static decimal ParcelaComBalao(decimal valorFinanciado, decimal valorBalao, decimal taxaPorPeriodo, decimal numeroParcelas)
```

## Como é calculado

Parcela = (PV − Balão / (1 + i)^n) × i / (1 − (1 + i)^−n). Parcelas iguais de fim de período e balão pago no fim do período n, além da última parcela (equivale ao Excel `PGTO(i; n; −PV; Balão)`). Com taxa zero, Parcela = (PV − Balão) / n.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado (PV), em moeda. |
| `valorBalao` | `decimal` | Valor do balão, em moeda, pago no fim do período n. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1. |
| `numeroParcelas` | `decimal` | Número de parcelas (n), na mesma unidade de tempo da taxa; precisa ser maior que zero. |

## Retorno

O valor de cada parcela, em moeda.

## Exemplo

```csharp
// taxa zero: (1000 − 200) / 4
decimal parcela = Bancario.ParcelaComBalao(1000m, 200m, 0m, 4m); // 200
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou `numeroParcelas` é menor ou igual a zero. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |

## Nome na biblioteca original

- `BankingFormulas.CalcBalloonLoanPayment` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
