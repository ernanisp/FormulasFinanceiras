<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TempoDuplicacaoJurosSimples

`MatematicaFinanceira.TempoDuplicacaoJurosSimples` · [Matemática financeira](README.md)

Calcula o tempo para um capital dobrar a juros simples.

```csharp
public static decimal TempoDuplicacaoJurosSimples(decimal taxaPorPeriodo)
```

## Como é calculado

n = 1 / i, pois os juros precisam igualar o capital (C × i × n = C).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que zero. |

## Retorno

Tempo de duplicação, em períodos da mesma unidade de tempo da taxa.

## Exemplo

```csharp
var periodos = MatematicaFinanceira.TempoDuplicacaoJurosSimples(0.1m); // 10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcDoublingTimeForSimpleInterest` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
