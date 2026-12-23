<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VidaUtilPelaTaxa

`Contabil.VidaUtilPelaTaxa` · [Contábil](README.md)

Vida útil em anos de uma taxa anual de depreciação linear: `1 / taxa`.

```csharp
public static decimal VidaUtilPelaTaxa(decimal taxaDepreciacaoAnual)
```

## Como é calculado

Vida útil em anos = 1 / taxa anual de depreciação. Inverso de `Contabil.TaxaDepreciacaoAnual`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaDepreciacaoAnual` | `decimal` | Taxa anual de depreciação, em fração (0,20 = 20% ao ano). |

## Retorno

Vida útil, em anos.

## Exemplo

```csharp
var anos = Contabil.VidaUtilPelaTaxa(0.2m); // 5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaDepreciacaoAnual` é menor ou igual a zero. |
