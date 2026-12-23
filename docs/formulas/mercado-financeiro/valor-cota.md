<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorCota

`MercadoFinanceiro.ValorCota` · [Mercado financeiro](README.md)

Calcula o valor da cota de um fundo.

```csharp
public static decimal ValorCota(decimal ativos, decimal passivos, decimal numeroCotas)
```

## Como é calculado

Valor da cota = (ativos − passivos) / número de cotas, isto é, o patrimônio líquido do fundo por cota.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativos` | `decimal` | Valor dos ativos do fundo, em moeda. |
| `passivos` | `decimal` | Valor dos passivos do fundo, em moeda. |
| `numeroCotas` | `decimal` | Número de cotas em circulação, em unidades. |

## Retorno

Valor da cota, em moeda por cota.

## Exemplo

```csharp
var cota = MercadoFinanceiro.ValorCota(1100m, 100m, 500m); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `numeroCotas` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcNetAssetValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
