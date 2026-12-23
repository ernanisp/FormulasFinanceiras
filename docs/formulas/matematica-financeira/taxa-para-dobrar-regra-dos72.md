<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaParaDobrarRegraDos72

`MatematicaFinanceira.TaxaParaDobrarRegraDos72` · [Matemática financeira](README.md)

Estima pela regra dos 72 a taxa necessária para um capital dobrar em determinado prazo.

```csharp
public static decimal TaxaParaDobrarRegraDos72(decimal numeroPeriodos)
```

## Como é calculado

taxa ≈ (72 / n) / 100, em fração. É uma aproximação para juros compostos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `numeroPeriodos` | `decimal` | Prazo desejado para dobrar o capital, em períodos. Precisa ser maior que zero. |

## Retorno

Taxa estimada por período, em fração (0,06 = 6%), na unidade de tempo de `numeroPeriodos`.

## Exemplo

```csharp
var taxa = MatematicaFinanceira.TaxaParaDobrarRegraDos72(12m); // 0,06
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcRateRequiredToDoubleByRuleOf72` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
