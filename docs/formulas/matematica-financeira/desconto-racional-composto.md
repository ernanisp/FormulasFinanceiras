<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DescontoRacionalComposto

`MatematicaFinanceira.DescontoRacionalComposto` · [Matemática financeira](README.md)

Calcula o desconto racional composto de um título.

```csharp
public static decimal DescontoRacionalComposto(decimal valorNominal, decimal taxaPorPeriodo, decimal numeroPeriodos)
```

## Como é calculado

D = N − N / (1 + i)^n, isto é, o valor nominal menos o seu valor presente.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal (de face) do título, em moeda. |
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,02 = 2%). Precisa ser maior que −1 (−100%). |
| `numeroPeriodos` | `decimal` | Prazo de antecipação, em períodos da mesma unidade de tempo da taxa. Não pode ser negativo. |

## Retorno

Valor do desconto, em moeda.

## Exemplo

```csharp
var desconto = MatematicaFinanceira.DescontoRacionalComposto(1000m, 0.02m, 0m); // 0
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a −1 ou quando `numeroPeriodos` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |
