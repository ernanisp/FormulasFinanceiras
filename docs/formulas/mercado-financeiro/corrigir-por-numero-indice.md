<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CorrigirPorNumeroIndice

`MercadoFinanceiro.CorrigirPorNumeroIndice` · [Mercado financeiro](README.md)

Corrige um valor pela razão entre o número-índice final e o inicial.

```csharp
public static decimal CorrigirPorNumeroIndice(decimal valor, decimal numeroIndiceInicial, decimal numeroIndiceFinal)
```

## Como é calculado

Valor corrigido = valor × (número-índice final / número-índice inicial).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valor` | `decimal` | Valor a corrigir, em moeda. |
| `numeroIndiceInicial` | `decimal` | Número-índice na data-base do valor, adimensional. |
| `numeroIndiceFinal` | `decimal` | Número-índice na data de correção, adimensional. |

## Retorno

Valor corrigido, em moeda.

## Exemplo

```csharp
var corrigido = MercadoFinanceiro.CorrigirPorNumeroIndice(1000m, 100m, 110m); // 1100
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `numeroIndiceInicial` é zero. |
