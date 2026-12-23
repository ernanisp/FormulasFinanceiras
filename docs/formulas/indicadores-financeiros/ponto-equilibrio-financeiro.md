<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PontoEquilibrioFinanceiro

`IndicadoresFinanceiros.PontoEquilibrioFinanceiro` · [Indicadores financeiros](README.md)

Ponto de equilíbrio financeiro em unidades: (custos fixos − custos não desembolsáveis) / margem de contribuição unitária.

```csharp
public static decimal PontoEquilibrioFinanceiro(decimal custosFixos, decimal custosNaoDesembolsaveis, decimal precoVendaUnitario, decimal custoVariavelUnitario)
```

## Como é calculado

Ponto de equilíbrio financeiro = (custos fixos − custos não desembolsáveis) / (preço de venda unitário − custo variável unitário). Custos não desembolsáveis são custos fixos que não saem do caixa, como a depreciação. É a quantidade em que o caixa operacional é zero.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custosFixos` | `decimal` | Custos fixos do período, em moeda. |
| `custosNaoDesembolsaveis` | `decimal` | Parcela dos custos fixos que não sai do caixa (por exemplo, depreciação), em moeda. |
| `precoVendaUnitario` | `decimal` | Preço de venda por unidade, em moeda. |
| `custoVariavelUnitario` | `decimal` | Custo variável por unidade, em moeda. |

## Retorno

Quantidade em unidades.

## Exemplo

```csharp
var unidades = IndicadoresFinanceiros.PontoEquilibrioFinanceiro(10000m, 2000m, 50m, 30m); // 400
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando a margem de contribuição unitária (`precoVendaUnitario` − `custoVariavelUnitario`) é zero; o nome do parâmetro informado é `margemContribuicaoUnitaria`. |
