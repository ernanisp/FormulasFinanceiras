<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaDepreciacaoAnual

`Contabil.TaxaDepreciacaoAnual` · [Contábil](README.md)

Taxa anual de depreciação linear de uma vida útil em anos: `1 / vida útil`.

```csharp
public static decimal TaxaDepreciacaoAnual(decimal vidaUtilEmAnos)
```

## Como é calculado

Taxa anual = 1 / vida útil em anos. Por exemplo, 10 anos de vida útil correspondem a 0,10 (10% ao ano).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vidaUtilEmAnos` | `decimal` | Vida útil do bem, em anos. |

## Retorno

Taxa anual de depreciação, em fração (0,10 = 10% ao ano).

## Exemplo

```csharp
var taxa = Contabil.TaxaDepreciacaoAnual(10m); // 0,1
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `vidaUtilEmAnos` é menor ou igual a zero. |
