<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaEfetivaDeAntecipacao

`Bancario.TaxaEfetivaDeAntecipacao` · [Bancário](README.md)

Taxa mensal efetiva de uma antecipação: o que saiu de valor de face contra o que entrou.

```csharp
public static decimal TaxaEfetivaDeAntecipacao(decimal valorFace, decimal valorLiquido, decimal prazoMedioEmDias)
```

## Como é calculado

Taxa = (Valor de face / Valor líquido)^(30 / prazo médio em dias) − 1, em juros compostos sobre um mês de 30 dias.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFace` | `decimal` | Valor de face total dos títulos, em moeda; precisa ser maior que zero. |
| `valorLiquido` | `decimal` | Valor líquido recebido, em moeda; precisa ser maior que zero. |
| `prazoMedioEmDias` | `decimal` | Prazo médio até o vencimento, em dias corridos; precisa ser maior que zero. |

## Retorno

A taxa efetiva mensal, em fração (0,1 = 10% a.m.).

## Exemplo

```csharp
// (1100 / 1000)^(30 / 30) − 1
decimal taxa = Bancario.TaxaEfetivaDeAntecipacao(1100m, 1000m, 30m); // 0,1
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorFace`, `valorLiquido` ou `prazoMedioEmDias` é menor ou igual a zero. |
