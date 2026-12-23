<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FatorDiarioDI

`RendaFixa.FatorDiarioDI` · [Renda fixa](README.md)

Calcula o fator de um dia útil de uma taxa DI anual, pela regra da B3.

```csharp
public static decimal FatorDiarioDI(decimal taxaDIAnual)
```

## Como é calculado

Fórmula: `fator = 1 + TDI`, com `TDI = (1 + DI)^(1/252) − 1` arredondada em 8 casas, base de 252 dias úteis. Fonte: Caderno de Fórmulas CDBs-DIs da B3 (28/06/2021), item 6.1. A B3 usa a taxa DI com 2 casas na forma percentual (4 na fração); a função não arredonda a entrada. Regra de empate do arredondamento não escrita no caderno: aqui, meio para longe de zero (docs/parametros-regulatorios.md, item 6).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaDIAnual` | `decimal` | Taxa DI anual, em fração (0,1365 = 13,65% a.a.); precisa ser maior que −1. |

## Retorno

Fator diário, com 8 casas decimais.

## Exemplo

```csharp
var fator = RendaFixa.FatorDiarioDI(0.1365m);
// fator = 1,00050788
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaDIAnual` é menor ou igual a −1 (−100%). |
