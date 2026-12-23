<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AntecipacaoDeRecebiveis

`Bancario.AntecipacaoDeRecebiveis` · [Bancário](README.md)

Valor líquido recebido ao antecipar recebíveis: cada título descontado a juros compostos pela taxa mensal, com o prazo em dias sobre um mês de 30 dias, menos a tarifa.

```csharp
public static decimal AntecipacaoDeRecebiveis(ReadOnlySpan<decimal> valores, ReadOnlySpan<int> diasAteVencimento, decimal taxaMensal, decimal tarifa = 0m)
```

## Como é calculado

Líquido = Σ Vk / (1 + i)^(dias k / 30) − Tarifa. Títulos com vencimento hoje (0 dia) não são descontados. Os valores dos títulos não são validados.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valores` | `ReadOnlySpan<decimal>` | Valor de face de cada título, em moeda. |
| `diasAteVencimento` | `ReadOnlySpan<int>` | Dias corridos até o vencimento de cada título, na mesma ordem e com o mesmo tamanho de `valores`; nenhum pode ser negativo. |
| `taxaMensal` | `decimal` | Taxa de desconto ao mês, em fração (0,02 = 2% a.m.); precisa ser maior que −1. |
| `tarifa` | `decimal` | Tarifa cobrada na operação, em moeda; não pode ser negativa. |

## Retorno

O valor líquido recebido, em moeda.

## Exemplo

```csharp
// vencimento hoje: sem desconto
decimal liquido = Bancario.AntecipacaoDeRecebiveis(new[] { 1000m }, new[] { 0 }, 0.05m); // 1000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `valores` e `diasAteVencimento` têm tamanhos diferentes. |
| `ArgumentOutOfRangeException` | `taxaMensal` é menor ou igual a −1 (−100%), `tarifa` é negativa, ou algum prazo em `diasAteVencimento` é negativo. |
| `OverflowException` | O fator de desconto não cabe em `Decimal` (taxa perto de −100% com prazos longos). |
