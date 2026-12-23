<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PatrimonioLiquido

`Contabil.PatrimonioLiquido` · [Contábil](README.md)

Calcula o patrimônio líquido pela equação patrimonial.

```csharp
public static decimal PatrimonioLiquido(decimal ativo, decimal passivo)
```

## Como é calculado

Patrimônio líquido = ativo − passivo. Resultado negativo indica passivo a descoberto.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativo` | `decimal` | Ativo total, em moeda. |
| `passivo` | `decimal` | Passivo total (exigível), em moeda. |

## Retorno

Patrimônio líquido, em moeda.

## Exemplo

```csharp
var pl = Contabil.PatrimonioLiquido(1000m, 600m); // 400
```

## Nome na biblioteca original

- `FinancialFormulas.CalcEquity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
