<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PontoEquilibrioContabil

`IndicadoresFinanceiros.PontoEquilibrioContabil` · [Indicadores financeiros](README.md)

Ponto de equilíbrio contábil em unidades: custos fixos / margem de contribuição unitária.

```csharp
public static decimal PontoEquilibrioContabil(decimal custosFixos, decimal precoVendaUnitario, decimal custoVariavelUnitario)
```

## Como é calculado

Ponto de equilíbrio contábil = custos fixos / (preço de venda unitário − custo variável unitário). É a quantidade em que o resultado contábil é zero.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custosFixos` | `decimal` | Custos fixos do período, em moeda. |
| `precoVendaUnitario` | `decimal` | Preço de venda por unidade, em moeda. |
| `custoVariavelUnitario` | `decimal` | Custo variável por unidade, em moeda. |

## Retorno

Quantidade em unidades.

## Exemplo

```csharp
var unidades = IndicadoresFinanceiros.PontoEquilibrioContabil(10000m, 50m, 30m); // 500
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando a margem de contribuição unitária (`precoVendaUnitario` − `custoVariavelUnitario`) é zero; o nome do parâmetro informado é `margemContribuicaoUnitaria`. |
