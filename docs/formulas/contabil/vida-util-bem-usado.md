<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VidaUtilBemUsado

`Contabil.VidaUtilBemUsado` · [Contábil](README.md)

Calcula a vida útil fiscal de um bem adquirido usado, em anos.

```csharp
public static decimal VidaUtilBemUsado(decimal vidaUtilBemNovo, decimal tempoDeUso)
```

## Como é calculado

Fonte: RIR/2018 (Decreto 9.580/2018), art. 322: a taxa "será fixada tendo em vista o maior dos seguintes prazos: I - a metade da vida útil admissível para o bem adquirido novo; ou II - o restante da vida útil, considerada esta em relação à primeira instalação para utilização do bem". Fórmula: `máx(vidaUtilBemNovo / 2, vidaUtilBemNovo − tempoDeUso)`. A taxa anual é `Contabil.TaxaDepreciacaoAnual` do resultado.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vidaUtilBemNovo` | `decimal` | Vida útil admissível do bem novo, em anos (por exemplo, `Contabil.PrazoVidaUtilFiscal`). |
| `tempoDeUso` | `decimal` | Tempo desde a primeira instalação para utilização do bem, em anos. |

## Retorno

Vida útil do bem usado, em anos.

## Exemplo

```csharp
var restante = Contabil.VidaUtilBemUsado(10m, 3m); // 7
var metade = Contabil.VidaUtilBemUsado(10m, 8m); // 5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `vidaUtilBemNovo` é menor ou igual a zero, ou `tempoDeUso` é negativo. |
