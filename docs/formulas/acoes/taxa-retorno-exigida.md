<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaRetornoExigida

`Acoes.TaxaRetornoExigida` · [Ações](README.md)

Calcula a taxa de retorno exigida a partir do dividend yield e do crescimento (inverso do modelo de Gordon).

```csharp
public static decimal TaxaRetornoExigida(decimal dividendYield, decimal taxaCrescimento)
```

## Como é calculado

Taxa de retorno exigida = dividend yield + taxa de crescimento.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividendYield` | `decimal` | Dividend yield esperado, em fração (0,06 = 6%). |
| `taxaCrescimento` | `decimal` | Taxa de crescimento dos dividendos, em fração (0,04 = 4%). |

## Retorno

Taxa de retorno exigida, em fração (0,10 = 10%).

## Exemplo

```csharp
var taxa = Acoes.TaxaRetornoExigida(0.06m, 0.04m); // 0,10
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcRequiredRateOfReturn` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
