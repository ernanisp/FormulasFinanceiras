<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CotacaoLFT

`RendaFixa.CotacaoLFT` · [Renda fixa](README.md)

Calcula a cotação da LFT, em %, pelo ágio ou deságio sobre a Selic, pela regra da STN.

```csharp
public static decimal CotacaoLFT(decimal taxaAnual, int diasUteis)
```

## Como é calculado

Fórmula: `cotação = 100 / (1 + taxa)^(du/252)`, base de 252 dias úteis, com a taxa truncada em 6 casas na forma percentual (8 na fração), o expoente truncado em 14 casas e a cotação truncada em 4. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), Tabela 3 e exemplo da LFT.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaAnual` | `decimal` | Taxa anual de ágio ou deságio, em fração (−0,0002 = −0,02% a.a.); precisa ser maior que −1. |
| `diasUteis` | `int` | Dias úteis da liquidação (inclusive) ao vencimento (exclusive); não pode ser negativo. |

## Retorno

Cotação, em % (100,1158 = 100,1158%), com 4 casas decimais.

## Exemplo

```csharp
var cotacao = RendaFixa.CotacaoLFT(-0.0002m, 1459);
// cotacao = 100,1158 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaAnual` é menor ou igual a −1, ou `diasUteis` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |
