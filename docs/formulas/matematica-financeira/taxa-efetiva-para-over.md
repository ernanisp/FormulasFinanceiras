<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaEfetivaParaOver

`MatematicaFinanceira.TaxaEfetivaParaOver` · [Matemática financeira](README.md)

Converte uma taxa efetiva de um prazo em dias úteis na taxa over mensal equivalente.

```csharp
public static decimal TaxaEfetivaParaOver(decimal taxaEfetiva, int diasUteis)
```

## Como é calculado

over = ((1 + i)^(1/du) − 1) × 30. Operação inversa de `MatematicaFinanceira.TaxaOverParaEfetiva`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaEfetiva` | `decimal` | Taxa efetiva do prazo, em fração (0,1 = 10%). Precisa ser maior que −1 (−100%). |
| `diasUteis` | `int` | Prazo ao qual a taxa efetiva se refere, em dias úteis. Precisa ser maior que zero. |

## Retorno

Taxa over ao mês, em fração.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaEfetiva` é menor ou igual a −1 ou quando `diasUteis` é menor ou igual a zero. |
