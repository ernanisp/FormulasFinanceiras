<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaEfetivaDescontoComercialSimples

`MatematicaFinanceira.TaxaEfetivaDescontoComercialSimples` · [Matemática financeira](README.md)

Calcula a taxa efetiva por período embutida no desconto comercial simples.

```csharp
public static decimal TaxaEfetivaDescontoComercialSimples(decimal taxaDesconto, decimal numeroPeriodos)
```

## Como é calculado

i = d / (1 − d × n) (Assaf Neto).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaDesconto` | `decimal` | Taxa de desconto por período, em fração (0,02 = 2%). |
| `numeroPeriodos` | `decimal` | Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Precisa ser maior que zero. |

## Retorno

Taxa efetiva por período, em fração.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `numeroPeriodos` é menor ou igual a zero. |
| `ArgumentException` | Quando `taxaDesconto` × `numeroPeriodos` é maior ou igual a 1. |
