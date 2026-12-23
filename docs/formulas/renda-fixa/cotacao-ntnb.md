<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CotacaoNTNB

`RendaFixa.CotacaoNTNB` · [Renda fixa](README.md)

Calcula a cotação da NTN-B (cupom de 6% a.a.), em %, pela taxa real, pela regra da STN.

```csharp
public static decimal CotacaoNTNB(decimal taxaRealAnual, ReadOnlySpan<int> diasUteisDosFluxos)
```

## Como é calculado

Fórmula: `cotação = Σ fluxo_i / (1 + taxa)^(du_i/252)` sobre a base 100, base de 252 dias úteis. O cupom do fluxo, `100 × (1,06^0,5 − 1)`, é arredondado em 6 casas (2,956301); a taxa é truncada em 6 casas na forma percentual (8 na fração), cada expoente em 14 casas, cada fluxo descontado arredondado em 10 casas e a cotação truncada em 4. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), Tabela 3 e exemplo da NTN-B.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaRealAnual` | `decimal` | Taxa real anual negociada, em fração (0,0829 = 8,29% a.a.); precisa ser maior que −1. |
| `diasUteisDosFluxos` | `ReadOnlySpan<int>` | du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento. |

## Retorno

Cotação, em % (97,0813 = 97,0813%), com 4 casas decimais.

## Exemplo

```csharp
var cotacao = RendaFixa.CotacaoNTNB(0.0829m, new[] { 61, 190, 314, 439, 564 });
// cotacao = 97,0813 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `diasUteisDosFluxos` é vazio, ou não é estritamente crescente e não negativo. |
| `ArgumentOutOfRangeException` | `taxaRealAnual` é menor ou igual a −1. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
