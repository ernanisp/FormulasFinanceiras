<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AdicionarDiasUteis

`CalendarioAnbima.AdicionarDiasUteis` · [Calendário ANBIMA](README.md)

Soma (ou subtrai, se negativo) dias úteis a uma data, que não precisa ser dia útil.

```csharp
public static DateOnly AdicionarDiasUteis(DateOnly data, int diasUteis)
```

## Como é calculado

Anda dia a dia, contando só os dias úteis; com `diasUteis` igual a zero devolve a própria data. O ano de `data` e o de cada dia de semana percorrido precisam estar entre 2025 e 2099.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `data` | `DateOnly` | Data de partida, que não precisa ser dia útil; o ano precisa estar entre 2025 e 2099. |
| `diasUteis` | `int` | Quantidade de dias úteis a somar; negativo subtrai. |

## Retorno

A data resultante, sempre um dia útil quando `diasUteis` é diferente de zero.

## Exemplo

```csharp
var data = CalendarioAnbima.AdicionarDiasUteis(new DateOnly(2025, 6, 16), 5);
// data = 2025-06-24
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | O ano de `data`, ou de algum dia de semana percorrido, está fora de 2025 a 2099. |
