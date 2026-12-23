<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrazoJurosSimples

`MatematicaFinanceira.PrazoJurosSimples` · [Matemática financeira](README.md)

Calcula o prazo necessário para um capital render determinado valor de juros simples.

```csharp
public static decimal PrazoJurosSimples(decimal capital, decimal juros, decimal taxaPorPeriodo)
```

## Como é calculado

n = J / (i × C).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `capital` | `decimal` | Capital aplicado ou emprestado, em moeda. Não pode ser zero. |
| `juros` | `decimal` | Juros desejados no prazo inteiro, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,02 = 2%). Não pode ser zero. |

## Retorno

Prazo, em períodos da mesma unidade de tempo da taxa.

## Exemplo

```csharp
var prazo = MatematicaFinanceira.PrazoJurosSimples(1000m, 60m, 0.02m); // 3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `capital` ou `taxaPorPeriodo` é zero. |

## Nome na biblioteca original

- `BankingFormulas.CalcSimpleInterestTime` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
