<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# XVPL

`AnaliseInvestimentos.XVPL` · [Análise de investimentos](README.md)

Calcula o valor presente líquido de fluxos em datas quaisquer, base de 365 dias corridos (Excel `XVPL`).

```csharp
public static decimal XVPL(ReadOnlySpan<decimal> fluxos, ReadOnlySpan<DateOnly> datas, decimal taxaAnual)
```

## Como é calculado

XVPL = Σ FCi / (1 + k)^((di − d0) / 365). O primeiro fluxo (na primeira data) não é descontado. Nenhuma data pode ser anterior à primeira.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxos de caixa, em moeda; entradas positivas e saídas negativas. Não pode ser vazio. |
| `datas` | `ReadOnlySpan<DateOnly>` | Data de cada fluxo, na mesma ordem e com o mesmo tamanho de `fluxos`. |
| `taxaAnual` | `decimal` | Taxa de desconto anual, em fração (0,09 = 9%); precisa ser maior que −1. |

## Retorno

O valor presente líquido na primeira data, em moeda.

## Exemplo

```csharp
var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) }; // 365 dias
decimal valor = AnaliseInvestimentos.XVPL(new[] { -100m, 110m }, datas, 0.1m); // 0
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaAnual` é menor ou igual a −1 (−100%). |
| `ArgumentException` | `fluxos` é vazio, `fluxos` e `datas` têm tamanhos diferentes, ou alguma data é anterior à primeira. |
| `OverflowException` | O fator de desconto não cabe em `Decimal` (taxa perto de −100% com datas distantes). |
