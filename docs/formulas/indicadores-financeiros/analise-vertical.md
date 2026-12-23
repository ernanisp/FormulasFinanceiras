<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AnaliseVertical

`IndicadoresFinanceiros.AnaliseVertical` · [Indicadores financeiros](README.md)

Análise vertical: participação do item na base (ex.: ativo total ou receita líquida).

```csharp
public static decimal AnaliseVertical(decimal item, decimal baseDeComparacao)
```

## Como é calculado

Análise vertical = item / base de comparação. Use o ativo total como base para itens do balanço patrimonial e a receita líquida como base para itens da demonstração do resultado.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `item` | `decimal` | Valor do item analisado, em moeda. |
| `baseDeComparacao` | `decimal` | Valor da base de comparação, em moeda. |

## Retorno

Participação em fração (0,25 = 25%).

## Exemplo

```csharp
var participacao = IndicadoresFinanceiros.AnaliseVertical(250m, 1000m); // 0,25
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `baseDeComparacao` é zero. |
