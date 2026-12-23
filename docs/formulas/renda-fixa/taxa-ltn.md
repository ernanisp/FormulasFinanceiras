<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaLTN

`RendaFixa.TaxaLTN` · [Renda fixa](README.md)

Calcula a taxa anual implícita no PU de uma LTN, pela regra da STN.

```csharp
public static decimal TaxaLTN(decimal valorNominal, decimal preco, int diasUteis)
```

## Como é calculado

Fórmula: `taxa = (valorNominal / PU)^(252/du) − 1`, base de 252 dias úteis, com o expoente 252/du truncado em 14 casas e a taxa truncada em 6 casas na forma percentual (8 na fração). Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), exemplo da LTN.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal pago no vencimento, em moeda; não pode ser negativo. |
| `preco` | `decimal` | PU da LTN, em moeda; precisa ser maior que zero. |
| `diasUteis` | `int` | Dias úteis da liquidação (inclusive) ao vencimento (exclusive); precisa ser maior que zero. |

## Retorno

Taxa anual, em fração (0,1436 = 14,36% a.a.), com 8 casas decimais.

## Exemplo

```csharp
var taxa = RendaFixa.TaxaLTN(1000m, 753.315323m, 532);
// taxa = 0,1436 (14,3600% a.a., exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorNominal` é negativo, `preco` é menor ou igual a zero, ou `diasUteis` é menor ou igual a zero. |
