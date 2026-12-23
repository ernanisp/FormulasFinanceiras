<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaNominalParaEfetiva

`MatematicaFinanceira.TaxaNominalParaEfetiva` · [Matemática financeira](README.md)

Converte uma taxa nominal, capitalizada várias vezes no período, em taxa efetiva do período.

```csharp
public static decimal TaxaNominalParaEfetiva(decimal taxaNominal, decimal capitalizacoesPorPeriodo)
```

## Como é calculado

i_ef = (1 + i_nom / m)^m − 1, em que m é o número de capitalizações no período da taxa nominal.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaNominal` | `decimal` | Taxa nominal do período, em fração (0,12 = 12% ao ano, por exemplo). |
| `capitalizacoesPorPeriodo` | `decimal` | Número de capitalizações dentro do período da taxa nominal (por exemplo, 12 para taxa anual capitalizada mensalmente). Precisa ser maior que zero. |

## Retorno

Taxa efetiva do período, em fração.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `capitalizacoesPorPeriodo` é menor ou igual a zero, ou quando a taxa por subperíodo (`taxaNominal` / `capitalizacoesPorPeriodo`) é menor ou igual a −1. |

## Nome na biblioteca original

- `BankingFormulas.CalcAnnualPercentageYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
