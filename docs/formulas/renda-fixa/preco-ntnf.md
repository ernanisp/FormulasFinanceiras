<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoNTNF

`RendaFixa.PrecoNTNF` · [Renda fixa](README.md)

Calcula o PU da NTN-F (cupom de 10% a.a.), pelos du de cada fluxo, pela regra da STN.

```csharp
public static decimal PrecoNTNF(decimal valorNominal, decimal taxaAnual, ReadOnlySpan<int> diasUteisDosFluxos)
```

## Como é calculado

Fórmula: `PU = Σ fluxo_i / (1 + taxa)^(du_i/252)`, base de 252 dias úteis. O cupom do fluxo, `valorNominal × (1,10^0,5 − 1)`, é arredondado em 5 casas (48,80885 por R$ 1.000); a taxa é truncada em 6 casas na forma percentual (8 na fração), cada expoente em 14 casas, cada fluxo descontado arredondado em 9 casas e o PU truncado em 6. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), Tabela 3 (base 1000) e exemplo da NTN-F.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal da NTN-F, em moeda (1.000). |
| `taxaAnual` | `decimal` | Taxa anual negociada, em fração (0,1366 = 13,66% a.a.); precisa ser maior que −1. |
| `diasUteisDosFluxos` | `ReadOnlySpan<int>` | du de cada pagamento, em ordem estritamente crescente e não negativos; o último é o vencimento. |

## Retorno

PU da NTN-F, em moeda, com 6 casas decimais.

## Exemplo

```csharp
var pu = RendaFixa.PrecoNTNF(1000m, 0.1366m, new[] { 28, 159, 281, 409, 532, 660, 784, 911, 1036, 1162, 1285, 1415 });
// pu = 903,075616 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `diasUteisDosFluxos` é vazio, ou não é estritamente crescente e não negativo. |
| `ArgumentOutOfRangeException` | `taxaAnual` é menor ou igual a −1. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
