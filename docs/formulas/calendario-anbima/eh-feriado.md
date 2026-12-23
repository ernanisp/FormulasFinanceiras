<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# EhFeriado

`CalendarioAnbima.EhFeriado` · [Calendário ANBIMA](README.md)

Indica se a data é feriado nacional da ANBIMA.

```csharp
public static bool EhFeriado(DateOnly data)
```

## Como é calculado

Considera os feriados fixos e os móveis (a partir da Páscoa): Carnaval (segunda e terça), Sexta-feira Santa e Corpus Christi. Feriado em fim de semana não é deslocado e aqui também conta como feriado. Só vale de `CalendarioAnbima.PrimeiroAno` a `CalendarioAnbima.UltimoAno`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `data` | `DateOnly` | Data a verificar; o ano precisa estar entre 2025 e 2099. |

## Retorno

`true` se a data for feriado; senão, `false`.

## Exemplo

```csharp
var feriado = CalendarioAnbima.EhFeriado(new DateOnly(2025, 3, 5));
// feriado = false
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | O ano de `data` está fora de 2025 a 2099. |
