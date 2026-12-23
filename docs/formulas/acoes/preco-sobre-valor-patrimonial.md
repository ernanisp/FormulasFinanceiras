<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoSobreValorPatrimonial

`Acoes.PrecoSobreValorPatrimonial` · [Ações](README.md)

Calcula o múltiplo preço/valor patrimonial (P/VP).

```csharp
public static decimal PrecoSobreValorPatrimonial(decimal preco, decimal vpa)
```

## Como é calculado

P/VP = preço da ação / VPA. Compara o preço de mercado com o valor contábil por ação.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `preco` | `decimal` | Preço da ação, em moeda. |
| `vpa` | `decimal` | Valor patrimonial por ação, em moeda por ação. |

## Retorno

Múltiplo P/VP, em vezes.

## Exemplo

```csharp
var pvp = Acoes.PrecoSobreValorPatrimonial(30m, 10m); // 3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `vpa` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcPriceToBookValueRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
