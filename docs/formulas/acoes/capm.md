<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CAPM

`Acoes.CAPM` · [Ações](README.md)

Calcula a taxa de retorno exigida pelo CAPM (Capital Asset Pricing Model).

```csharp
public static decimal CAPM(decimal taxaLivreRisco, decimal beta, decimal retornoMercado)
```

## Como é calculado

CAPM = taxa livre de risco + beta × (retorno de mercado − taxa livre de risco). O termo entre parênteses é o prêmio de risco de mercado. Não há validação: as três entradas aceitam qualquer valor.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaLivreRisco` | `decimal` | Taxa livre de risco, em fração (0,04 = 4%). |
| `beta` | `decimal` | Beta do ativo, adimensional. |
| `retornoMercado` | `decimal` | Retorno esperado do mercado, em fração (0,10 = 10%). |

## Retorno

Retorno exigido do ativo, em fração (0,10 = 10%).

## Exemplo

```csharp
var retorno = Acoes.CAPM(0.04m, 1.5m, 0.08m); // 0,10
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcCapitalAssetPricingModel` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
