<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MargemDeSeguranca

`IndicadoresFinanceiros.MargemDeSeguranca` · [Indicadores financeiros](README.md)

Margem de segurança: (vendas − ponto de equilíbrio) / vendas.

```csharp
public static decimal MargemDeSeguranca(decimal vendas, decimal pontoEquilibrio)
```

## Como é calculado

Margem de segurança = (vendas − ponto de equilíbrio) / vendas. Quanto maior, mais as vendas podem cair antes de o resultado ficar negativo; negativa indica vendas abaixo do ponto de equilíbrio. Vendas e ponto de equilíbrio devem estar na mesma unidade (ambos em unidades ou ambos em moeda).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vendas` | `decimal` | Vendas do período, na mesma unidade de `pontoEquilibrio`. |
| `pontoEquilibrio` | `decimal` | Ponto de equilíbrio do período, na mesma unidade de `vendas`. |

## Retorno

Margem em fração (0,375 = 37,5%).

## Exemplo

```csharp
var margem = IndicadoresFinanceiros.MargemDeSeguranca(800m, 500m); // 0,375
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `vendas` é zero. |
