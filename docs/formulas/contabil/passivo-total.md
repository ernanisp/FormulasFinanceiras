<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PassivoTotal

`Contabil.PassivoTotal` · [Contábil](README.md)

Calcula o passivo total pela equação patrimonial.

```csharp
public static decimal PassivoTotal(decimal ativo, decimal patrimonioLiquido)
```

## Como é calculado

Passivo = ativo − patrimônio líquido.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativo` | `decimal` | Ativo total, em moeda. |
| `patrimonioLiquido` | `decimal` | Patrimônio líquido, em moeda. |

## Retorno

Passivo total, em moeda.

## Exemplo

```csharp
var passivo = Contabil.PassivoTotal(1000m, 400m); // 600
```

## Nome na biblioteca original

- `FinancialFormulas.CalcLiabilities` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
