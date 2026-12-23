<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CupomSemestral

`RendaFixa.CupomSemestral` · [Renda fixa](README.md)

Calcula o cupom semestral equivalente a uma taxa anual, em decimal cheio.

```csharp
public static decimal CupomSemestral(decimal valorBase, decimal taxaCupomAnual)
```

## Como é calculado

Fórmula: `cupom = valorBase × ((1 + taxa)^(1/2) − 1)`. Conta genérica, sem os arredondamentos da STN: o cupom que a STN paga sai de `RendaFixa.CupomPagoTesouro`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorBase` | `decimal` | Valor nominal (NTN-F) ou VNA (NTN-B), em moeda. |
| `taxaCupomAnual` | `decimal` | Taxa anual do cupom, em fração (0,10 = 10% a.a.); precisa ser maior que −1. |

## Retorno

Valor do cupom semestral, em moeda.

## Exemplo

```csharp
var cupom = RendaFixa.CupomSemestral(1000m, RendaFixa.TaxaCupomNTNF);
// cupom arredondado a 6 casas: 48,808848
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaCupomAnual` é menor ou igual a −1. |
