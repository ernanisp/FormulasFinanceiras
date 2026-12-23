<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrecoLTN

`RendaFixa.PrecoLTN` · [Renda fixa](README.md)

Calcula o PU da LTN: o valor nominal descontado pela taxa anual, pela regra da STN.

```csharp
public static decimal PrecoLTN(decimal valorNominal, decimal taxaAnual, int diasUteis)
```

## Como é calculado

Fórmula: `PU = valorNominal / (1 + taxa)^(du/252)`, base de 252 dias úteis, com a taxa truncada em 6 casas na forma percentual (8 na fração), o expoente du/252 truncado em 14 casas e o PU truncado em 6. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais Ofertados nos Leilões Primários (STN), Tabela 3 e exemplo da LTN (docs/parametros-regulatorios.md, item 5).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal pago no vencimento, em moeda (1.000 na LTN). |
| `taxaAnual` | `decimal` | Taxa anual negociada, em fração (0,1436 = 14,36% a.a.); precisa ser maior que −1. |
| `diasUteis` | `int` | Dias úteis da liquidação (inclusive) ao vencimento (exclusive); não pode ser negativo. |

## Retorno

PU da LTN, em moeda, com 6 casas decimais.

## Exemplo

```csharp
var pu = RendaFixa.PrecoLTN(1000m, 0.1436m, 532);
// pu = 753,315323 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaAnual` é menor ou igual a −1, ou `diasUteis` é negativo. |
| `OverflowException` | O fator de desconto ou de capitalização não cabe em `Decimal` (por exemplo, taxa negativa ou muito alta com prazo longo). |
