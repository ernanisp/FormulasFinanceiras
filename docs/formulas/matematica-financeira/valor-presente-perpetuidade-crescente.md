<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresentePerpetuidadeCrescente

`MatematicaFinanceira.ValorPresentePerpetuidadeCrescente` · [Matemática financeira](README.md)

Calcula o valor presente de uma perpetuidade cujo fluxo cresce a taxa constante (modelo de Gordon).

```csharp
public static decimal ValorPresentePerpetuidadeCrescente(decimal primeiroFluxo, decimal taxaDesconto, decimal taxaCrescimento)
```

## Como é calculado

VP = F1 / (i − g), com o primeiro fluxo F1 ao fim do primeiro período. Só converge se a taxa de desconto for maior que a taxa de crescimento.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `primeiroFluxo` | `decimal` | Primeiro fluxo, recebido ao fim do primeiro período, em moeda. |
| `taxaDesconto` | `decimal` | Taxa de desconto por período, em fração (0,1 = 10%). Precisa ser maior que `taxaCrescimento`. |
| `taxaCrescimento` | `decimal` | Taxa de crescimento do fluxo por período, em fração (0,05 = 5%). Precisa ser maior que −1 (−100%). |

## Retorno

Valor presente da perpetuidade, em moeda.

## Exemplo

```csharp
var vp = MatematicaFinanceira.ValorPresentePerpetuidadeCrescente(100m, 0.1m, 0.05m); // 2000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaCrescimento` é menor ou igual a −1 ou quando `taxaDesconto` é menor ou igual a `taxaCrescimento`. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValueOfGrowingPerpetuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
