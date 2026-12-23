<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CoberturaDividendos

`Acoes.CoberturaDividendos` · [Ações](README.md)

Calcula a cobertura de dividendos.

```csharp
public static decimal CoberturaDividendos(decimal lpa, decimal dividendoPorAcao)
```

## Como é calculado

Cobertura = LPA / dividendo por ação (inverso do payout). Indica quantas vezes o lucro cobre o dividendo pago.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lpa` | `decimal` | Lucro por ação, em moeda por ação. |
| `dividendoPorAcao` | `decimal` | Dividendo por ação, em moeda por ação. |

## Retorno

Cobertura de dividendos, em vezes.

## Exemplo

```csharp
var cobertura = Acoes.CoberturaDividendos(6m, 2m); // 3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `dividendoPorAcao` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcDividendCover` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
