<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DescontoRacionalSimples

`MatematicaFinanceira.DescontoRacionalSimples` · [Matemática financeira](README.md)

Calcula o desconto racional (por dentro) simples de um título.

```csharp
public static decimal DescontoRacionalSimples(decimal valorNominal, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

D = N × i × n / (1 + i × n). O desconto incide sobre o valor atual (Assaf Neto).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal (de face) do título, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,02 = 2%). |
| `numeroPeriodos` | `decimal` | Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor do desconto, em moeda.

## Exemplo

```csharp
var desconto = MatematicaFinanceira.DescontoRacionalSimples(1000m, 0.02m, 0m); // 0
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |
| `ArgumentException` | Quando 1 + `taxaPorPeriodo` × `numeroPeriodos` é menor ou igual a zero. |
