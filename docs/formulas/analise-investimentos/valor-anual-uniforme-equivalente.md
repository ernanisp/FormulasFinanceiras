<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorAnualUniformeEquivalente

`AnaliseInvestimentos.ValorAnualUniformeEquivalente` · [Análise de investimentos](README.md)

Calcula o valor anual uniforme equivalente (VAUE) de um projeto a partir do seu VPL.

```csharp
public static decimal ValorAnualUniformeEquivalente(decimal vpl, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VAUE = VPL × i / (1 − (1 + i)^−n): a parcela constante de fim de período que, em n períodos, tem valor presente igual ao VPL. Com taxa zero, VAUE = VPL / n. Apesar do nome, o período é o da taxa informada (anual só se a taxa for anual).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vpl` | `decimal` | Valor presente líquido do projeto, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de desconto por período, em fração (0,1 = 10%); precisa ser maior que −1. |
| `numeroPeriodos` | `decimal` | Número de períodos do projeto; precisa ser maior que zero. |

## Retorno

O valor uniforme equivalente por período, em moeda.

## Exemplo

```csharp
// taxa zero: 1000 / 4
decimal vaue = AnaliseInvestimentos.ValorAnualUniformeEquivalente(1000m, 0m, 4m); // 250
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%), ou `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcEquivalentAnnualAnnuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
