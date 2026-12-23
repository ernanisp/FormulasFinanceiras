<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# JurosSimples

`MatematicaFinanceira.JurosSimples` · [Matemática financeira](README.md)

Calcula os juros produzidos por um capital no regime de juros simples.

```csharp
public static decimal JurosSimples(decimal capital, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

J = C × i × n. Os juros incidem sempre sobre o capital inicial, sem capitalização.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `capital` | `decimal` | Capital aplicado ou emprestado, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,02 = 2%). |
| `numeroPeriodos` | `decimal` | Prazo, em períodos da mesma unidade de tempo da taxa. |

## Retorno

Juros do prazo inteiro, em moeda.

## Exemplo

```csharp
var juros = MatematicaFinanceira.JurosSimples(1000m, 0.02m, 3m); // 60
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |

## Nome na biblioteca original

- `BankingFormulas.CalcSimpleInterest` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
