<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorContabil

`Contabil.ValorContabil` · [Contábil](README.md)

Calcula o valor contábil líquido de um bem.

```csharp
public static decimal ValorContabil(decimal custoAquisicao, decimal depreciacaoAcumulada)
```

## Como é calculado

Valor contábil = custo de aquisição − depreciação acumulada.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custoAquisicao` | `decimal` | Custo de aquisição do bem, em moeda. |
| `depreciacaoAcumulada` | `decimal` | Depreciação acumulada até a data, em moeda. |

## Retorno

Valor contábil, em moeda.

## Exemplo

```csharp
var valor = Contabil.ValorContabil(10000m, 2500m); // 7500
```

## Nome na biblioteca original

- `FinancialFormulas.CalcBookValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
