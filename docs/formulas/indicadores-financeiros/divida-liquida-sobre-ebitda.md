<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DividaLiquidaSobreEBITDA

`IndicadoresFinanceiros.DividaLiquidaSobreEBITDA` · [Indicadores financeiros](README.md)

Calcula a alavancagem pela razão dívida líquida / EBITDA.

```csharp
public static decimal DividaLiquidaSobreEBITDA(decimal dividaLiquida, decimal ebitda)
```

## Como é calculado

Dívida líquida / EBITDA: quantos anos de geração operacional de caixa pagariam a dívida. Aparece em cláusulas de dívida (covenants), com a definição de cada contrato. O EBITDA vem de `Contabil.EBITDA`, em geral dos últimos 12 meses.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividaLiquida` | `decimal` | Dívida líquida, em moeda (ver `IndicadoresFinanceiros.DividaLiquida`). |
| `ebitda` | `decimal` | EBITDA do período, em moeda. |

## Retorno

A razão, em vezes (2,5 = dívida líquida de 2,5 EBITDAs).

## Exemplo

```csharp
var alavancagem = IndicadoresFinanceiros.DividaLiquidaSobreEBITDA(300m, 120m); // 2,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `ebitda` é zero. |
