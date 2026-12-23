<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# EndividamentoGeral

`IndicadoresFinanceiros.EndividamentoGeral` · [Indicadores financeiros](README.md)

Calcula o endividamento geral: parcela do ativo total financiada por passivo.

```csharp
public static decimal EndividamentoGeral(decimal passivoTotal, decimal ativoTotal)
```

## Como é calculado

Endividamento geral = passivo total / ativo total. Quanto menor, menor a dependência de capital de terceiros.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `passivoTotal` | `decimal` | Passivo exigível total (circulante + não circulante), em moeda. |
| `ativoTotal` | `decimal` | Ativo total, em moeda. |

## Retorno

Índice em fração (0,4 = 40% do ativo é financiado por terceiros).

## Exemplo

```csharp
var endividamento = IndicadoresFinanceiros.EndividamentoGeral(400m, 1000m); // 0,4
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `ativoTotal` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcDebtRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcDebtRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
