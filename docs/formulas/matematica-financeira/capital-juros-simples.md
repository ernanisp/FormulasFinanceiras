<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CapitalJurosSimples

`MatematicaFinanceira.CapitalJurosSimples` · [Matemática financeira](README.md)

Calcula o capital que, a juros simples, produz determinado valor de juros.

```csharp
public static decimal CapitalJurosSimples(decimal juros, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

C = J / (i × n).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `juros` | `decimal` | Juros produzidos no prazo inteiro, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,02 = 2%). Não pode ser zero. |
| `numeroPeriodos` | `decimal` | Prazo, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero. |

## Retorno

Capital, em moeda.

## Exemplo

```csharp
var capital = MatematicaFinanceira.CapitalJurosSimples(60m, 0.02m, 3m); // 1000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é zero ou quando `numeroPeriodos` é menor ou igual a zero. |

## Nome na biblioteca original

- `BankingFormulas.CalcSimpleInterestPrincipal` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
