<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoSobreLucro

`Acoes.PrecoSobreLucro` · [Ações](README.md)

Calcula o múltiplo preço/lucro (P/L).

```csharp
public static decimal PrecoSobreLucro(decimal preco, decimal lpa)
```

## Como é calculado

P/L = preço da ação / LPA. Indica quantos anos de lucro o preço atual representa, mantido o lucro constante.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `preco` | `decimal` | Preço da ação, em moeda. |
| `lpa` | `decimal` | Lucro por ação, em moeda por ação. |

## Retorno

Múltiplo P/L, em vezes.

## Exemplo

```csharp
var pl = Acoes.PrecoSobreLucro(20m, 2m); // 10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `lpa` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcPriceToEarningsRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
