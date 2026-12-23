<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorAtualRacionalSimples

`MatematicaFinanceira.ValorAtualRacionalSimples` · [Matemática financeira](README.md)

Calcula o valor atual de um título no desconto racional simples.

```csharp
public static decimal ValorAtualRacionalSimples(decimal valorNominal, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

A = N / (1 + i × n), calculado como N − D, com D de `MatematicaFinanceira.DescontoRacionalSimples`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal (de face) do título, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,02 = 2%). |
| `numeroPeriodos` | `decimal` | Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor atual, em moeda.

## Exemplo

```csharp
// 1000 / (1 + 0,02 × 3) = 943,396...
var atual = MatematicaFinanceira.ValorAtualRacionalSimples(1000m, 0.02m, 3m);
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |
| `ArgumentException` | Quando 1 + `taxaPorPeriodo` × `numeroPeriodos` é menor ou igual a zero. |
