<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AnaliseHorizontalVariacao

`IndicadoresFinanceiros.AnaliseHorizontalVariacao` · [Indicadores financeiros](README.md)

Variação da análise horizontal: valor do período / valor do período-base − 1.

```csharp
public static decimal AnaliseHorizontalVariacao(decimal valorPeriodo, decimal valorPeriodoBase)
```

## Como é calculado

Variação = valor do período / valor do período-base − 1. Positiva indica crescimento; negativa, redução.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPeriodo` | `decimal` | Valor do período analisado, em moeda. |
| `valorPeriodoBase` | `decimal` | Valor do período-base, em moeda. |

## Retorno

Variação em fração (0,2 = +20%; −0,5 = −50%).

## Exemplo

```csharp
var variacao = IndicadoresFinanceiros.AnaliseHorizontalVariacao(120m, 100m); // 0,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `valorPeriodoBase` é zero. |
