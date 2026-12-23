<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IndiceLiquidezCorrente

`IndicadoresFinanceiros.IndiceLiquidezCorrente` · [Indicadores financeiros](README.md)

Calcula o índice de liquidez corrente.

```csharp
public static decimal IndiceLiquidezCorrente(decimal ativoCirculante, decimal passivoCirculante)
```

## Como é calculado

Liquidez corrente = ativo circulante / passivo circulante. Quanto maior, maior a folga para pagar as obrigações de curto prazo; abaixo de 1 o ativo circulante não cobre o passivo circulante.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativoCirculante` | `decimal` | Ativo circulante, em moeda. |
| `passivoCirculante` | `decimal` | Passivo circulante, em moeda. |

## Retorno

Índice em vezes (2 = o ativo circulante cobre duas vezes o passivo circulante).

## Exemplo

```csharp
var liquidez = IndicadoresFinanceiros.IndiceLiquidezCorrente(300m, 150m); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `passivoCirculante` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcCurrentRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcCurrentRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
