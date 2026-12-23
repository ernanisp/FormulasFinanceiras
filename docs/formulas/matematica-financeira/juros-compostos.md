<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# JurosCompostos

`MatematicaFinanceira.JurosCompostos` · [Matemática financeira](README.md)

Calcula os juros produzidos por um capital no regime de juros compostos.

```csharp
public static decimal JurosCompostos(decimal capital, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

J = C × ((1 + i)^n − 1). Os juros de cada período são incorporados ao capital (capitalização ao fim de cada período).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `capital` | `decimal` | Capital aplicado ou emprestado, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Prazo, em períodos da mesma unidade de tempo da taxa. |

## Retorno

Juros do prazo inteiro, em moeda.

## Exemplo

```csharp
var juros = MatematicaFinanceira.JurosCompostos(1000m, 0.1m, 2m); // 210
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |

## Nome na biblioteca original

- `BankingFormulas.CalcCompoundInterest` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
