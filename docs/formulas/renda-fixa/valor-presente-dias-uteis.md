<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresenteDiasUteis

`RendaFixa.ValorPresenteDiasUteis` · [Renda fixa](README.md)

Calcula o valor presente de um fluxo, descontado em base 252 dias úteis, em decimal cheio.

```csharp
public static decimal ValorPresenteDiasUteis(decimal fluxo, decimal taxaAnual, int diasUteis)
```

## Como é calculado

Fórmula: `VP = fluxo / (1 + taxa)^(du/252)`, com du contado da liquidação (inclusive) ao vencimento (exclusive). Conta genérica, sem os truncamentos da STN: para os títulos públicos use `RendaFixa.PrecoLTN`, `RendaFixa.PrecoLFT`, `RendaFixa.PrecoNTNB` e `RendaFixa.PrecoNTNF`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxo` | `decimal` | Valor do fluxo futuro, em moeda. |
| `taxaAnual` | `decimal` | Taxa anual de desconto, em fração (0,10 = 10% a.a.); precisa ser maior que −1. |
| `diasUteis` | `int` | Dias úteis até o fluxo (du); não pode ser negativo. |

## Retorno

Valor presente do fluxo, em moeda.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaAnual` é menor ou igual a −1, ou `diasUteis` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |
