<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AtivoTotal

`Contabil.AtivoTotal` · [Contábil](README.md)

Calcula o ativo total pela equação patrimonial.

```csharp
public static decimal AtivoTotal(decimal passivo, decimal patrimonioLiquido)
```

## Como é calculado

Ativo = passivo + patrimônio líquido.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `passivo` | `decimal` | Passivo total (exigível), em moeda. |
| `patrimonioLiquido` | `decimal` | Patrimônio líquido, em moeda. |

## Retorno

Ativo total, em moeda.

## Exemplo

```csharp
var ativo = Contabil.AtivoTotal(600m, 400m); // 1000
```

## Nome na biblioteca original

- `FinancialFormulas.CalcAssets` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
