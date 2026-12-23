<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DescontoComercialSimples

`MatematicaFinanceira.DescontoComercialSimples` · [Matemática financeira](README.md)

Calcula o desconto comercial (bancário, por fora) simples de um título.

```csharp
public static decimal DescontoComercialSimples(decimal valorNominal, decimal taxaDesconto, decimal numeroPeriodos)
```

## Como é calculado

D = N × d × n. O desconto incide sobre o valor nominal (Assaf Neto).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal (de face) do título, em moeda. |
| `taxaDesconto` | `decimal` | Taxa de desconto por período, em fração (0,02 = 2%). |
| `numeroPeriodos` | `decimal` | Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor do desconto, em moeda.

## Exemplo

```csharp
var desconto = MatematicaFinanceira.DescontoComercialSimples(1000m, 0.02m, 3m); // 60
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é negativo. |
| `ArgumentException` | Quando `taxaDesconto` × `numeroPeriodos` é maior ou igual a 1 (o valor atual não seria positivo). |
