<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DiasUteis

`CalendarioAnbima.DiasUteis` · [Calendário ANBIMA](README.md)

Conta os dias úteis de `inicio` (inclusive) a `fim` (exclusive), a contagem `du` da base 252 dos títulos públicos.

```csharp
public static int DiasUteis(DateOnly inicio, DateOnly fim)
```

## Como é calculado

Se `fim` for igual a `inicio`, o resultado é zero. O ano de `inicio` e o do último dia contado (`fim − 1`) precisam estar entre 2025 e 2099.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `inicio` | `DateOnly` | Primeira data contada (inclusive), em geral a liquidação. |
| `fim` | `DateOnly` | Data final (exclusive), em geral o vencimento; não pode ser anterior a `inicio`. |

## Retorno

Quantidade de dias úteis no intervalo.

## Exemplo

```csharp
var du = CalendarioAnbima.DiasUteis(new DateOnly(2025, 7, 7), new DateOnly(2025, 7, 12));
// du = 5 (segunda a sexta)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `fim` é anterior a `inicio` (parâmetro `fim`). |
| `ArgumentOutOfRangeException` | `inicio` ou o último dia contado está fora de 2025 a 2099. |
