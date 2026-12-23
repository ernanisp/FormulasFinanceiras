<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FatorAcumuladoCDI

`RendaFixa.FatorAcumuladoCDI` · [Renda fixa](README.md)

Calcula o Fator DI de uma sequência de taxas DI anuais, uma por dia útil, para uma aplicação que rende `percentualDoCDI` do CDI (1 = 100%), pela regra da B3.

```csharp
public static decimal FatorAcumuladoCDI(ReadOnlySpan<decimal> taxasDIAnuais, decimal percentualDoCDI = 1m)
```

## Como é calculado

O percentual incide sobre a taxa diária, e não sobre a taxa anual. Cada fator diário `1 + TDI × p` fica com 16 casas sem arredondamento. O produtório é truncado em 16 casas a cada fator acumulado, e o Fator DI final é arredondado em 8 casas. Fonte: Caderno de Fórmulas CDBs-DIs da B3 (28/06/2021), item 6.1, observações 1ª a 3ª. A B3 informa p com 2 casas na forma percentual; a função não arredonda a entrada (docs/parametros-regulatorios.md, item 6).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxasDIAnuais` | `ReadOnlySpan<decimal>` | Taxas DI anuais de cada dia útil, em fração (0,1365 = 13,65% a.a.); cada uma precisa ser maior que −1. |
| `percentualDoCDI` | `decimal` | Percentual do CDI contratado, em fração (1 = 100%, 1,10 = 110%); não pode ser negativo. |

## Retorno

Fator DI do período, com 8 casas decimais; 1 se a sequência for vazia.

## Exemplo

```csharp
var fator = RendaFixa.FatorAcumuladoCDI(new[] { 0.1365m, 0.1365m, 0.1315m, 0.1040m });
// fator = 1,00190018
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `percentualDoCDI` é negativo, ou alguma taxa de `taxasDIAnuais` é menor ou igual a −1. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
