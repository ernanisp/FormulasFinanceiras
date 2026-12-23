<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IndiceLiquidezSeca

`IndicadoresFinanceiros.IndiceLiquidezSeca` · [Indicadores financeiros](README.md)

Calcula o índice de liquidez seca, que desconsidera os estoques.

```csharp
public static decimal IndiceLiquidezSeca(decimal ativoCirculante, decimal estoques, decimal passivoCirculante)
```

## Como é calculado

Liquidez seca = (ativo circulante − estoques) / passivo circulante. Quanto maior, melhor; mede a capacidade de pagamento sem depender da venda dos estoques.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativoCirculante` | `decimal` | Ativo circulante, em moeda. |
| `estoques` | `decimal` | Estoques, em moeda. |
| `passivoCirculante` | `decimal` | Passivo circulante, em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var liquidez = IndicadoresFinanceiros.IndiceLiquidezSeca(300m, 100m, 100m); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `passivoCirculante` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcQuickRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcQuickRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
