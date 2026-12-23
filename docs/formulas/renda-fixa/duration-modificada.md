<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DurationModificada

`RendaFixa.DurationModificada` · [Renda fixa](README.md)

Calcula a duration modificada a partir da duration de Macaulay.

```csharp
public static decimal DurationModificada(decimal durationMacaulay, decimal taxaPorPeriodo)
```

## Como é calculado

`Dmod = D / (1 + taxa)`. Mede a sensibilidade do preço à taxa: uma alta de 1 ponto percentual na taxa por período derruba o preço em cerca de Dmod %. Sai na unidade de `durationMacaulay`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `durationMacaulay` | `decimal` | Duration de Macaulay, em períodos. |
| `taxaPorPeriodo` | `decimal` | Taxa ao vencimento por período, em fração (0,10 = 10%); precisa ser maior que −1. |

## Retorno

A duration modificada, em períodos.

## Exemplo

```csharp
var dmod = RendaFixa.DurationModificada(2.2m, 0.10m); // 2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaPorPeriodo` é menor ou igual a −1 (−100%). |
