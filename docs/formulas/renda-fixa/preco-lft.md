<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoLFT

`RendaFixa.PrecoLFT` · [Renda fixa](README.md)

Calcula o PU da LFT: o VNA projetado vezes a cotação, pela regra da STN.

```csharp
public static decimal PrecoLFT(decimal vnaProjetado, decimal taxaAnual, int diasUteis)
```

## Como é calculado

Fórmula: `PU = VNA projetado × cotação / 100`, com o VNA truncado em 6 casas, a cotação de `RendaFixa.CotacaoLFT` (4 casas) e o PU truncado em 6. Com taxa zero a cotação é 100% e o PU é o próprio VNA. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), Tabela 3 e exemplo da LFT.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vnaProjetado` | `decimal` | Valor nominal atualizado (VNA) projetado para a liquidação, em moeda. |
| `taxaAnual` | `decimal` | Taxa anual de ágio ou deságio, em fração (−0,0002 = −0,02% a.a.); precisa ser maior que −1. |
| `diasUteis` | `int` | Dias úteis da liquidação (inclusive) ao vencimento (exclusive); não pode ser negativo. |

## Retorno

PU da LFT, em moeda, com 6 casas decimais.

## Exemplo

```csharp
var pu = RendaFixa.PrecoLFT(3451.215345m, -0.0002m, 1459);
// pu = 3.455,211852 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaAnual` é menor ou igual a −1, ou `diasUteis` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |
