<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IndiceLiquidezImediata

`IndicadoresFinanceiros.IndiceLiquidezImediata` · [Indicadores financeiros](README.md)

Calcula o índice de liquidez imediata, considerando só o dinheiro e as aplicações de curto prazo.

```csharp
public static decimal IndiceLiquidezImediata(decimal disponibilidades, decimal aplicacoesCurtoPrazo, decimal passivoCirculante)
```

## Como é calculado

Liquidez imediata = (disponibilidades + aplicações de curto prazo) / passivo circulante. Quanto maior, melhor; é o critério mais conservador de liquidez.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `disponibilidades` | `decimal` | Caixa e equivalentes de caixa, em moeda. |
| `aplicacoesCurtoPrazo` | `decimal` | Aplicações financeiras de curto prazo, em moeda. |
| `passivoCirculante` | `decimal` | Passivo circulante, em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var liquidez = IndicadoresFinanceiros.IndiceLiquidezImediata(50m, 50m, 100m); // 1
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `passivoCirculante` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcCashRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
