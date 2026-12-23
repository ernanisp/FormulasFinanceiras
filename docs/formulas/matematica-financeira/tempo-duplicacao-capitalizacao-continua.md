<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TempoDuplicacaoCapitalizacaoContinua

`MatematicaFinanceira.TempoDuplicacaoCapitalizacaoContinua` · [Matemática financeira](README.md)

Calcula o tempo para um capital dobrar com capitalização contínua.

```csharp
public static decimal TempoDuplicacaoCapitalizacaoContinua(decimal taxaPorPeriodo)
```

## Como é calculado

t = ln(2) / r.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaPorPeriodo` | `decimal` | Taxa contínua, em fração por unidade de tempo (0,05 = 5%). Precisa ser maior que zero. |

## Retorno

Tempo de duplicação, na mesma unidade de tempo da taxa.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcDoublingTimeWithContinuousCompounding` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
