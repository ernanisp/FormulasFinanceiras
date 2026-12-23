<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IndiceRetencao

`Acoes.IndiceRetencao` · [Ações](README.md)

Calcula o índice de retenção de lucros.

```csharp
public static decimal IndiceRetencao(decimal lucroLiquido, decimal dividendos)
```

## Como é calculado

Índice de retenção = (lucro líquido − dividendos) / lucro líquido = 1 − payout.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `dividendos` | `decimal` | Dividendos distribuídos, em moeda. |

## Retorno

Índice de retenção, em fração do lucro (0,70 = 70%).

## Exemplo

```csharp
var retencao = Acoes.IndiceRetencao(100m, 30m); // 0,70
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `lucroLiquido` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcRetentionRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
