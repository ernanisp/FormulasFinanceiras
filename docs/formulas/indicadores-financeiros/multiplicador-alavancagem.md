<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MultiplicadorAlavancagem

`IndicadoresFinanceiros.MultiplicadorAlavancagem` · [Indicadores financeiros](README.md)

Calcula o multiplicador de alavancagem (quantas vezes o ativo é maior que o patrimônio líquido).

```csharp
public static decimal MultiplicadorAlavancagem(decimal ativoTotal, decimal patrimonioLiquido)
```

## Como é calculado

Multiplicador de alavancagem = ativo total / patrimônio líquido. Quanto maior, mais alavancada a empresa; é o fator de alavancagem da decomposição DuPont do ROE.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativoTotal` | `decimal` | Ativo total, em moeda. |
| `patrimonioLiquido` | `decimal` | Patrimônio líquido, em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var multiplicador = IndicadoresFinanceiros.MultiplicadorAlavancagem(1000m, 250m); // 4
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `patrimonioLiquido` é zero. |
