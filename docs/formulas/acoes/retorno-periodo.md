<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RetornoPeriodo

`Acoes.RetornoPeriodo` · [Ações](README.md)

Calcula o retorno do período sobre o investimento inicial.

```csharp
public static decimal RetornoPeriodo(decimal rendimentos, decimal valorizacao, decimal investimentoInicial)
```

## Como é calculado

Retorno = (rendimentos + valorização) / investimento inicial.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `rendimentos` | `decimal` | Rendimentos recebidos no período (dividendos, juros), em moeda. |
| `valorizacao` | `decimal` | Valorização do ativo no período, em moeda. |
| `investimentoInicial` | `decimal` | Valor investido no início, em moeda. |

## Retorno

Retorno do período, em fração (0,15 = 15%).

## Exemplo

```csharp
var retorno = Acoes.RetornoPeriodo(5m, 10m, 100m); // 0,15
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `investimentoInicial` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcHoldingPeriodReturn` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
