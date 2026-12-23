<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# GrauAlavancagemOperacional

`IndicadoresFinanceiros.GrauAlavancagemOperacional` · [Indicadores financeiros](README.md)

Grau de alavancagem operacional: margem de contribuição total / EBIT (variação % do EBIT por 1% de variação nas vendas).

## GrauAlavancagemOperacional(margemContribuicaoTotal, ebit)

```csharp
public static decimal GrauAlavancagemOperacional(decimal margemContribuicaoTotal, decimal ebit)
```

### Como é calculado

GAO = margem de contribuição total / EBIT. Quanto maior, mais sensível o EBIT a variações nas vendas (e maior o risco operacional).

### Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `margemContribuicaoTotal` | `decimal` | Margem de contribuição total do período, em moeda. |
| `ebit` | `decimal` | Resultado operacional antes de juros e impostos (EBIT), em moeda. |

### Retorno

Grau em vezes.

### Exemplo

```csharp
var gao = IndicadoresFinanceiros.GrauAlavancagemOperacional(16000m, 8000m); // 2
```

### Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `ebit` é zero. |

## GrauAlavancagemOperacional(quantidade, precoVendaUnitario, custoVariavelUnitario, custosFixos)

Grau de alavancagem operacional a partir de quantidade, preço, custo variável unitário e custos fixos.

```csharp
public static decimal GrauAlavancagemOperacional(decimal quantidade, decimal precoVendaUnitario, decimal custoVariavelUnitario, decimal custosFixos)
```

### Como é calculado

Margem de contribuição total = quantidade × (preço de venda unitário − custo variável unitário). EBIT = margem de contribuição total − custos fixos. GAO = margem de contribuição total / EBIT.

### Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `quantidade` | `decimal` | Quantidade vendida, em unidades. |
| `precoVendaUnitario` | `decimal` | Preço de venda por unidade, em moeda. |
| `custoVariavelUnitario` | `decimal` | Custo variável por unidade, em moeda. |
| `custosFixos` | `decimal` | Custos fixos do período, em moeda. |

### Retorno

Grau em vezes.

### Exemplo

```csharp
var gao = IndicadoresFinanceiros.GrauAlavancagemOperacional(800m, 50m, 30m, 8000m); // 2
```

### Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando o EBIT calculado (margem de contribuição total − `custosFixos`) é zero, isto é, a quantidade está exatamente no ponto de equilíbrio. |
