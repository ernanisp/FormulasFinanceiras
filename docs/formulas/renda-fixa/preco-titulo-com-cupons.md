<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoTituloComCupons

`RendaFixa.PrecoTituloComCupons` · [Renda fixa](README.md)

Calcula o PU de um título com cupons semestrais, em decimal cheio: cada cupom, e o valor base no último fluxo, descontados pela taxa anual.

```csharp
public static decimal PrecoTituloComCupons(decimal valorBase, decimal taxaCupomAnual, decimal taxaAnual, ReadOnlySpan<int> diasUteisDosFluxos)
```

## Como é calculado

Fórmula: `PU = Σ fluxo_i / (1 + taxa)^(du_i/252)`, com `fluxo_i = cupom` e, no último fluxo, `cupom + valorBase`. Base de 252 dias úteis. Conta genérica, sem os truncamentos da STN: para a NTN-F e a NTN-B use `RendaFixa.PrecoNTNF` e `RendaFixa.PrecoNTNB`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorBase` | `decimal` | Valor nominal ou VNA projetado, em moeda. |
| `taxaCupomAnual` | `decimal` | Taxa anual do cupom, em fração (0,10 = 10% a.a.); precisa ser maior que −1. |
| `taxaAnual` | `decimal` | Taxa anual de desconto (rendimento negociado), em fração; precisa ser maior que −1. |
| `diasUteisDosFluxos` | `ReadOnlySpan<int>` | du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento. |

## Retorno

PU do título, em moeda.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `diasUteisDosFluxos` é vazio, ou não é estritamente crescente e não negativo (parâmetro `diasUteisDosFluxos`). |
| `ArgumentOutOfRangeException` | `taxaCupomAnual` ou `taxaAnual` é menor ou igual a −1. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
