<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PontoEquilibrioEconomico

`IndicadoresFinanceiros.PontoEquilibrioEconomico` · [Indicadores financeiros](README.md)

Ponto de equilíbrio econômico em unidades: (custos fixos + lucro desejado) / margem de contribuição unitária.

```csharp
public static decimal PontoEquilibrioEconomico(decimal custosFixos, decimal lucroDesejado, decimal precoVendaUnitario, decimal custoVariavelUnitario)
```

## Como é calculado

Ponto de equilíbrio econômico = (custos fixos + lucro desejado) / (preço de venda unitário − custo variável unitário). É a quantidade necessária para atingir o lucro desejado.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custosFixos` | `decimal` | Custos fixos do período, em moeda. |
| `lucroDesejado` | `decimal` | Lucro desejado no período, em moeda. |
| `precoVendaUnitario` | `decimal` | Preço de venda por unidade, em moeda. |
| `custoVariavelUnitario` | `decimal` | Custo variável por unidade, em moeda. |

## Retorno

Quantidade em unidades.

## Exemplo

```csharp
var unidades = IndicadoresFinanceiros.PontoEquilibrioEconomico(10000m, 4000m, 50m, 30m); // 700
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando a margem de contribuição unitária (`precoVendaUnitario` − `custoVariavelUnitario`) é zero; o nome do parâmetro informado é `margemContribuicaoUnitaria`. |
