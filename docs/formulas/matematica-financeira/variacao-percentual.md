<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VariacaoPercentual

`MatematicaFinanceira.VariacaoPercentual` · [Matemática financeira](README.md)

Calcula a variação percentual entre dois valores, em fração.

```csharp
public static decimal VariacaoPercentual(decimal valorInicial, decimal valorFinal)
```

## Como é calculado

Variação = (valor final − valor inicial) / valor inicial.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorInicial` | `decimal` | Valor de partida, em qualquer unidade. Não pode ser zero. |
| `valorFinal` | `decimal` | Valor de chegada, na mesma unidade de `valorInicial`. |

## Retorno

Variação em fração (0,2 = 20%).

## Exemplo

```csharp
var variacao = MatematicaFinanceira.VariacaoPercentual(100m, 120m); // 0,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `valorInicial` é zero. |
