<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DescontoComercialComposto

`MatematicaFinanceira.DescontoComercialComposto` · [Matemática financeira](README.md)

Calcula o desconto comercial composto de um título.

```csharp
public static decimal DescontoComercialComposto(decimal valorNominal, decimal taxaDesconto, decimal numeroPeriodos)
```

## Como é calculado

D = N − N × (1 − d)^n, isto é, o valor nominal menos o valor atual de `MatematicaFinanceira.ValorAtualComercialComposto`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal (de face) do título, em moeda. |
| `taxaDesconto` | `decimal` | Taxa de desconto por período, em fração, entre 0 e 1 (0,02 = 2%). |
| `numeroPeriodos` | `decimal` | Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor do desconto, em moeda.

## Exemplo

```csharp
var desconto = MatematicaFinanceira.DescontoComercialComposto(1000m, 0.02m, 3m); // 58,808
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |
| `ArgumentException` | Quando `taxaDesconto` está fora do intervalo de 0 a 1. |
