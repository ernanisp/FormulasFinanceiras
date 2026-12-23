<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorFuturoSerieCapitalizacaoContinua

`MatematicaFinanceira.ValorFuturoSerieCapitalizacaoContinua` · [Matemática financeira](README.md)

Calcula o valor futuro de uma série de pagamentos periódicos com capitalização contínua.

```csharp
public static decimal ValorFuturoSerieCapitalizacaoContinua(decimal pagamento, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

VF = PMT × (e^(r × t) − 1) / (e^r − 1), com um pagamento ao fim de cada unidade de tempo. Com taxa zero, VF = PMT × t (limite quando r tende a zero).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `pagamento` | `decimal` | Valor de cada pagamento, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa contínua, em fração por unidade de tempo (0,05 = 5%). |
| `numeroPeriodos` | `decimal` | Prazo, na mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor futuro da série, em moeda.

## Exemplo

```csharp
// Com taxa zero, VF = PMT × t
var vf = MatematicaFinanceira.ValorFuturoSerieCapitalizacaoContinua(100m, 0m, 5m); // 500
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcFutureValueOfAnnuityWithContinuousCompounding` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
