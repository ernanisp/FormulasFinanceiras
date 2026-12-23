<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TabelaPrice

`Bancario.TabelaPrice` · [Bancário](README.md)

Gera o cronograma de um financiamento pela tabela Price (parcelas iguais, juros sobre o saldo).

```csharp
public static IReadOnlyList<LinhaAmortizacao> TabelaPrice(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, PoliticaArredondamento politica = default)
```

## Como é calculado

Convenção adotada, na ordem: juros = arredondar(saldo × i); parcela fixa = arredondar(PMT), com PMT = PV × i / (1 − (1 + i)^−n); amortização = parcela − juros. A última parcela quita o saldo restante, o que absorve a diferença de centavos do arredondamento: com uma política que arredonda, a última parcela pode diferir da parcela fixa. Parcelas de fim de período.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado, em moeda; precisa ser maior que zero. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,01 = 1%); precisa ser maior que −1. |
| `numeroParcelas` | `int` | Número de parcelas, na mesma unidade de tempo da taxa; precisa ser maior que zero e no máximo `Bancario.MaximoDeParcelas`. |
| `politica` | `PoliticaArredondamento` | Política de arredondamento dos valores do cronograma; o padrão (`default`) não arredonda. |

## Retorno

Uma linha por parcela, de 1 a `numeroParcelas`, com parcela, juros, amortização e saldo devedor em moeda.

## Exemplo

```csharp
var centavos = PoliticaArredondamento.Arredondar(2, MidpointRounding.AwayFromZero);
var tabela = Bancario.TabelaPrice(10000m, 0.01m, 12, centavos);
// tabela[0]: Parcela 888,49, Juros 100,00, Amortizacao 788,49; saldo final 0
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorFinanciado` é menor ou igual a zero, `taxaPorPeriodo` é menor ou igual a −1 (−100%), `numeroParcelas` é menor ou igual a zero, ou maior que `Bancario.MaximoDeParcelas`. |
| `OverflowException` | Um valor do cronograma não cabe em `Decimal`. |
