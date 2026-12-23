<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DividendoPorAcao

`Acoes.DividendoPorAcao` · [Ações](README.md)

Calcula o dividendo por ação.

```csharp
public static decimal DividendoPorAcao(decimal dividendos, decimal numeroAcoes)
```

## Como é calculado

Dividendo por ação = dividendos totais / número de ações.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividendos` | `decimal` | Dividendos totais distribuídos, em moeda. |
| `numeroAcoes` | `decimal` | Número de ações, em unidades. |

## Retorno

Dividendo por ação, em moeda por ação.

## Exemplo

```csharp
var dpa = Acoes.DividendoPorAcao(500m, 100m); // 5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `numeroAcoes` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcDividendsPerShare` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcDividendsPerShare` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
