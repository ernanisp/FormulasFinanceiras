<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PontoEquilibrioEmReceita

`IndicadoresFinanceiros.PontoEquilibrioEmReceita` · [Indicadores financeiros](README.md)

Ponto de equilíbrio contábil em receita: custos fixos / índice da margem de contribuição.

```csharp
public static decimal PontoEquilibrioEmReceita(decimal custosFixos, decimal precoVendaUnitario, decimal custoVariavelUnitario)
```

## Como é calculado

Índice da margem de contribuição = (preço de venda unitário − custo variável unitário) / preço de venda unitário. Ponto de equilíbrio em receita = custos fixos / índice da margem de contribuição. É a receita em que o resultado contábil é zero.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custosFixos` | `decimal` | Custos fixos do período, em moeda. |
| `precoVendaUnitario` | `decimal` | Preço de venda por unidade, em moeda. |
| `custoVariavelUnitario` | `decimal` | Custo variável por unidade, em moeda. |

## Retorno

Receita em moeda.

## Exemplo

```csharp
var receita = IndicadoresFinanceiros.PontoEquilibrioEmReceita(10000m, 50m, 30m); // 25000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `precoVendaUnitario` é zero ou quando o índice da margem de contribuição é zero (`precoVendaUnitario` igual a `custoVariavelUnitario`); neste caso o nome do parâmetro informado é `indiceMargemContribuicao`. |
