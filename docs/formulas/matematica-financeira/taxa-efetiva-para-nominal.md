<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaEfetivaParaNominal

`MatematicaFinanceira.TaxaEfetivaParaNominal` · [Matemática financeira](README.md)

Converte uma taxa efetiva do período em taxa nominal, capitalizada várias vezes no período.

```csharp
public static decimal TaxaEfetivaParaNominal(decimal taxaEfetiva, decimal capitalizacoesPorPeriodo)
```

## Como é calculado

i_nom = m × ((1 + i_ef)^(1/m) − 1), em que m é o número de capitalizações no período. Inverso de `MatematicaFinanceira.TaxaNominalParaEfetiva`. Equivale à função NOMINAL do Excel, que trunca m para inteiro e exige taxa efetiva positiva; aqui m pode ser fracionário e a taxa pode ser negativa (acima de −100%).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaEfetiva` | `decimal` | Taxa efetiva do período, em fração (0,053543 = 5,3543% ao ano, por exemplo). Precisa ser maior que −1 (−100%). |
| `capitalizacoesPorPeriodo` | `decimal` | Número de capitalizações dentro do período (por exemplo, 4 para taxa anual capitalizada trimestralmente). Precisa ser maior que zero. |

## Retorno

Taxa nominal do período, em fração.

## Exemplo

```csharp
// Exemplo da função NOMINAL do Excel: 5,3543% efetivos com 4 capitalizações no ano
var nominal = Math.Round(MatematicaFinanceira.TaxaEfetivaParaNominal(0.053543m, 4m), 8); // 0,05250032
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaEfetiva` é menor ou igual a −1, ou `capitalizacoesPorPeriodo` é menor ou igual a zero. |
