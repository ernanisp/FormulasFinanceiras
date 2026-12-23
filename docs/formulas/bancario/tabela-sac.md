<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TabelaSAC

`Bancario.TabelaSAC` · [Bancário](README.md)

Gera o cronograma de um financiamento pelo SAC (amortização constante, parcelas decrescentes).

```csharp
public static IReadOnlyList<LinhaAmortizacao> TabelaSAC(decimal valorFinanciado, decimal taxaPorPeriodo, int numeroParcelas, PoliticaArredondamento politica = default)
```

## Como é calculado

Amortização = arredondar(PV / n); juros = arredondar(saldo × i); parcela = amortização + juros. A última parcela amortiza o saldo restante, o que absorve a diferença de centavos. Parcelas de fim de período.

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
var tabela = Bancario.TabelaSAC(1200m, 0.01m, 4);
// Parcela: 312, 309, 306, 303 | Juros: 12, 9, 6, 3 | Amortizacao: 300 em todas
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorFinanciado` é menor ou igual a zero, `taxaPorPeriodo` é menor ou igual a −1 (−100%), `numeroParcelas` é menor ou igual a zero, ou maior que `Bancario.MaximoDeParcelas`. |
| `OverflowException` | Um valor do cronograma não cabe em `Decimal`. |
