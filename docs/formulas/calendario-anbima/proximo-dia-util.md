<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ProximoDiaUtil

`CalendarioAnbima.ProximoDiaUtil` · [Calendário ANBIMA](README.md)

Devolve a própria data, se for dia útil; senão, o dia útil seguinte.

```csharp
public static DateOnly ProximoDiaUtil(DateOnly data)
```

## Como é calculado

Avança de um em um dia até achar um dia útil.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `data` | `DateOnly` | Data de partida; o ano precisa estar entre 2025 e 2099. |

## Retorno

A primeira data, a partir de `data` (inclusive), que seja dia útil.

## Exemplo

```csharp
var proximo = CalendarioAnbima.ProximoDiaUtil(new DateOnly(2025, 6, 14));
// proximo = 2025-06-16 (o sábado avança para a segunda-feira)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Alguma data consultada está fora de 2025 a 2099. |
