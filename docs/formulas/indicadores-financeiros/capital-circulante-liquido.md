<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CapitalCirculanteLiquido

`IndicadoresFinanceiros.CapitalCirculanteLiquido` · [Indicadores financeiros](README.md)

Calcula o capital circulante líquido (capital de giro líquido contábil).

```csharp
public static decimal CapitalCirculanteLiquido(decimal ativoCirculante, decimal passivoCirculante)
```

## Como é calculado

Capital circulante líquido = ativo circulante − passivo circulante. Positivo indica que o ativo circulante financia todo o passivo circulante; negativo, o contrário.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativoCirculante` | `decimal` | Ativo circulante, em moeda. |
| `passivoCirculante` | `decimal` | Passivo circulante, em moeda. |

## Retorno

Valor em moeda, que pode ser negativo.

## Exemplo

```csharp
var ccl = IndicadoresFinanceiros.CapitalCirculanteLiquido(300m, 200m); // 100
```

## Nome na biblioteca original

- `CorporateFormulas.CalcNetWorkingCapital` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
