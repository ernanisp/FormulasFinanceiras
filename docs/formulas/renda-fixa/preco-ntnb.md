<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoNTNB

`RendaFixa.PrecoNTNB` · [Renda fixa](README.md)

Calcula o PU da NTN-B: VNA projetado × cotação, pela taxa real, pela regra da STN.

```csharp
public static decimal PrecoNTNB(decimal vnaProjetado, decimal taxaRealAnual, ReadOnlySpan<int> diasUteisDosFluxos)
```

## Como é calculado

Fórmula: `PU = VNA projetado × cotação / 100`, com o VNA truncado em 6 casas, a cotação de `RendaFixa.CotacaoNTNB` (4 casas) e o PU truncado em 6. O VNA projetado sai de `RendaFixa.VNAProjetadoNTNB`. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), Tabela 3 e exemplo da NTN-B.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vnaProjetado` | `decimal` | VNA projetado para a data de liquidação, em moeda. |
| `taxaRealAnual` | `decimal` | Taxa real anual negociada, em fração (0,0829 = 8,29% a.a.); precisa ser maior que −1. |
| `diasUteisDosFluxos` | `ReadOnlySpan<int>` | du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento. |

## Retorno

PU da NTN-B, em moeda, com 6 casas decimais.

## Exemplo

```csharp
var pu = RendaFixa.PrecoNTNB(1728.461136m, 0.0829m, new[] { 61, 190, 314, 439, 564 });
// pu = 1.678,012540 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `diasUteisDosFluxos` é vazio, ou não é estritamente crescente e não negativo. |
| `ArgumentOutOfRangeException` | `taxaRealAnual` é menor ou igual a −1. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
