<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ParcelaPrice

`Bancario.ParcelaPrice` · [Bancário](README.md)

Calcula a parcela fixa de um financiamento pela tabela Price.

```csharp
public static decimal ParcelaPrice(decimal valorFinanciado, decimal taxaPorPeriodo, decimal numeroParcelas)
```

## Como é calculado

Parcela = PV × i / (1 − (1 + i)^−n). Parcelas iguais de fim de período; com taxa zero, Parcela = PV / n. É a fórmula do `PGTO` do Excel: aceita um valor financiado de qualquer sinal (a parcela sai com o mesmo sinal) e um número de parcelas fracionário. Já a `Bancario.TabelaPrice` e a `Bancario.TabelaSAC` rejeitam valor financiado menor ou igual a zero, porque um cronograma sem principal positivo não faz sentido.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado (PV), em moeda; aceita qualquer sinal. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1. |
| `numeroParcelas` | `decimal` | Número de parcelas (n), na mesma unidade de tempo da taxa; precisa ser maior que zero. |

## Retorno

O valor de cada parcela, em moeda.

## Exemplo

```csharp
// taxa zero: 1200 / 4
decimal parcela = Bancario.ParcelaPrice(1200m, 0m, 4m); // 300
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou `numeroParcelas` é menor ou igual a zero. |

## Nome na biblioteca original

- `BankingFormulas.CalcLoanPayment` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
