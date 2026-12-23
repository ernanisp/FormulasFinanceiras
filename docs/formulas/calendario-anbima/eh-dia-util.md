<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# EhDiaUtil

`CalendarioAnbima.EhDiaUtil` · [Calendário ANBIMA](README.md)

Indica se a data é dia útil: não é sábado, domingo nem feriado nacional da ANBIMA.

```csharp
public static bool EhDiaUtil(DateOnly data)
```

## Como é calculado

Vale de `CalendarioAnbima.PrimeiroAno` a `CalendarioAnbima.UltimoAno`; o ano é validado em qualquer dia da semana, inclusive sábados e domingos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `data` | `DateOnly` | Data a verificar; o ano precisa estar entre 2025 e 2099. |

## Retorno

`true` se a data for dia útil; senão, `false`.

## Exemplo

```csharp
var util = CalendarioAnbima.EhDiaUtil(new DateOnly(2025, 6, 14));
// util = false (sábado)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | O ano de `data` está fora de 2025 a 2099. |
