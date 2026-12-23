<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorAtualComercialSimples

`MatematicaFinanceira.ValorAtualComercialSimples` · [Matemática financeira](README.md)

Calcula o valor atual de um título no desconto comercial simples.

```csharp
public static decimal ValorAtualComercialSimples(decimal valorNominal, decimal taxaDesconto, decimal numeroPeriodos)
```

## Como é calculado

A = N × (1 − d × n).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal (de face) do título, em moeda. |
| `taxaDesconto` | `decimal` | Taxa de desconto por período, em fração (0,02 = 2%). |
| `numeroPeriodos` | `decimal` | Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor atual, em moeda.

## Exemplo

```csharp
var atual = MatematicaFinanceira.ValorAtualComercialSimples(1000m, 0.02m, 3m); // 940
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |
| `ArgumentException` | Quando `taxaDesconto` × `numeroPeriodos` é maior ou igual a 1. |
