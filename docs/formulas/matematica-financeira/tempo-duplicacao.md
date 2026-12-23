<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TempoDuplicacao

`MatematicaFinanceira.TempoDuplicacao` · [Matemática financeira](README.md)

Calcula o tempo para um capital dobrar a juros compostos.

```csharp
public static decimal TempoDuplicacao(decimal taxaPorPeriodo)
```

## Como é calculado

n = ln(2) / ln(1 + i).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,1 = 10%). Precisa ser maior que zero. |

## Retorno

Tempo de duplicação, em períodos da mesma unidade de tempo da taxa (pode ser fracionário).

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcDoublingTime` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
