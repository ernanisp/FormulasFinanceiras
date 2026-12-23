<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorBoletoEmAtraso

`Bancario.ValorBoletoEmAtraso` · [Bancário](README.md)

Valor de um boleto pago em atraso: multa única mais juros simples pro rata dia sobre o valor.

```csharp
public static decimal ValorBoletoEmAtraso(decimal valorNominal, int diasDeAtraso, decimal percentualMulta, decimal taxaJurosMensal)
```

## Como é calculado

Multa, juros e o mês de 30 dias vêm do contrato ou do beneficiário, não de norma geral: a multa e a taxa de juros são obrigatórias. Sem atraso, o valor não muda. Valor = Nominal × (1 + multa + taxa mensal / 30 × dias de atraso).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorNominal` | `decimal` | Valor nominal do boleto, em moeda; não pode ser negativo. |
| `diasDeAtraso` | `int` | Dias corridos de atraso; não pode ser negativo. Com zero, devolve o valor nominal. |
| `percentualMulta` | `decimal` | Multa única, em fração do valor nominal (0,02 = 2%); não pode ser negativa. |
| `taxaJurosMensal` | `decimal` | Taxa de juros simples ao mês, em fração (0,01 = 1% a.m.); não pode ser negativa. |

## Retorno

O valor a pagar, em moeda.

## Exemplo

```csharp
// 1.000 + 2% de multa (20) + 1% a.m. pro rata por 10 dias (3,3333...)
decimal valor = Bancario.ValorBoletoEmAtraso(1000m, 10, 0.02m, 0.01m); // 1023,3333... (4 casas: 1023,3333)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorNominal`, `diasDeAtraso`, `percentualMulta` ou `taxaJurosMensal` é negativo. |
