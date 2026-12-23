<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaJurosSimples

`MatematicaFinanceira.TaxaJurosSimples` · [Matemática financeira](README.md)

Calcula a taxa por período de uma operação a juros simples.

```csharp
public static decimal TaxaJurosSimples(decimal capital, decimal juros, decimal numeroPeriodos)
```

## Como é calculado

i = J / (C × n).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `capital` | `decimal` | Capital aplicado ou emprestado, em moeda. Não pode ser zero. |
| `juros` | `decimal` | Juros produzidos no prazo inteiro, em moeda. |
| `numeroPeriodos` | `decimal` | Prazo, em períodos. Precisa ser maior que zero. |

## Retorno

Taxa por período, em fração (0,02 = 2%), na unidade de tempo de `numeroPeriodos`.

## Exemplo

```csharp
var taxa = MatematicaFinanceira.TaxaJurosSimples(1000m, 60m, 3m); // 0,02
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `capital` é zero ou quando `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `BankingFormulas.CalcSimpleInterestRate` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
