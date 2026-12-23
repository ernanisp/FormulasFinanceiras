<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VPL

`AnaliseInvestimentos.VPL` · [Análise de investimentos](README.md)

Calcula o valor presente líquido de um projeto com investimento inicial e fluxos futuros.

```csharp
public static decimal VPL(decimal investimentoInicial, ReadOnlySpan<decimal> fluxos, decimal taxaDesconto)
```

## Como é calculado

VPL = −I + Σ FCt / (1 + k)^t, com t = 1 … n. Os fluxos são de fim de período: o primeiro fluxo de `fluxos` está no período 1 e o investimento inicial está no período 0, sem desconto. Sem fluxos, o resultado é −`investimentoInicial`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `investimentoInicial` | `decimal` | Investimento no período 0, em moeda, informado como valor positivo (é subtraído). |
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos de caixa dos períodos 1 a n, em moeda; entradas positivas e saídas negativas. |
| `taxaDesconto` | `decimal` | Taxa de desconto (k) por período, em fração (0,04 = 4%); precisa ser maior que −1. |

## Retorno

O valor presente líquido, em moeda.

## Exemplo

```csharp
// −100 + 110 / 1,1 = 0
decimal vpl = AnaliseInvestimentos.VPL(100m, new[] { 110m }, 0.1m); // 0
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaDesconto` é menor ou igual a −1 (−100%). |
| `OverflowException` | O fator de desconto acumulado ou o resultado não cabe em `Decimal` (taxa alta com muitos fluxos, ou taxa perto de −100%). |

## Nome na biblioteca original

- `CorporateFormulas.CalcNetPresentValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
