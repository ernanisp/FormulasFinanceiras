<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DiasParaIR

`RendaFixa.DiasParaIR` · [Renda fixa](README.md)

Calcula o prazo da aplicação em dias corridos, para a tabela regressiva.

```csharp
public static int DiasParaIR(DateOnly dataAplicacao, DateOnly dataResgate)
```

## Como é calculado

Fórmula: `dias = dataResgate − dataAplicacao`, em dias corridos: exclui o dia da aplicação e inclui o do resgate. A Lei 11.033/2004, a IN RFB 1.585/2015 e o RIR não escrevem a regra; ela vem do CTN, art. 210, a mesma convenção da IN 1.585, art. 4º, I. Serve também para o IOF regressivo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dataAplicacao` | `DateOnly` | Data da aplicação. |
| `dataResgate` | `DateOnly` | Data do resgate; não pode ser anterior à data da aplicação. |

## Retorno

Número de dias corridos entre as duas datas.

## Exemplo

```csharp
var dias = RendaFixa.DiasParaIR(new DateOnly(2025, 1, 1), new DateOnly(2025, 6, 30));
// dias = 180
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `dataResgate` é anterior a `dataAplicacao` (parâmetro `dataResgate`). |
