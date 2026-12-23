<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AnaliseHorizontalIndice

`IndicadoresFinanceiros.AnaliseHorizontalIndice` · [Indicadores financeiros](README.md)

Número-índice da análise horizontal: valor do período / valor do período-base (1 = sem variação).

```csharp
public static decimal AnaliseHorizontalIndice(decimal valorPeriodo, decimal valorPeriodoBase)
```

## Como é calculado

Número-índice = valor do período / valor do período-base. Acima de 1 houve crescimento; abaixo de 1, redução.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPeriodo` | `decimal` | Valor do período analisado, em moeda. |
| `valorPeriodoBase` | `decimal` | Valor do período-base, em moeda. |

## Retorno

Número-índice (1,2 = 20% acima da base).

## Exemplo

```csharp
var indice = IndicadoresFinanceiros.AnaliseHorizontalIndice(120m, 100m); // 1,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `valorPeriodoBase` é zero. |
