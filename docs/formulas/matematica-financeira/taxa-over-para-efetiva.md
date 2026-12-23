<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaOverParaEfetiva

`MatematicaFinanceira.TaxaOverParaEfetiva` · [Matemática financeira](README.md)

Converte a taxa over mensal em taxa efetiva de um prazo em dias úteis.

```csharp
public static decimal TaxaOverParaEfetiva(decimal taxaOverMensal, int diasUteis)
```

## Como é calculado

i_ef = (1 + over / 30)^du − 1. Convenção do mercado brasileiro (Assaf Neto): taxa nominal ao mês sobre 30 dias corridos, capitalizada por dia útil.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaOverMensal` | `decimal` | Taxa over ao mês, em fração (0,024 = 2,4% a.m. over). |
| `diasUteis` | `int` | Prazo, em dias úteis. Não pode ser negativo. |

## Retorno

Taxa efetiva do prazo, em fração.

## Exemplo

```csharp
var taxa = MatematicaFinanceira.TaxaOverParaEfetiva(0.024m, 1); // 0,0008
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `diasUteis` é negativo ou quando a taxa por dia útil (`taxaOverMensal` / 30) é menor ou igual a −1. |
