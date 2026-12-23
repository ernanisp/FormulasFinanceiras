<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorDaFirmaSobreEBITDA

`Acoes.ValorDaFirmaSobreEBITDA` · [Ações](README.md)

Calcula o múltiplo valor da firma sobre EBITDA (EV/EBITDA).

```csharp
public static decimal ValorDaFirmaSobreEBITDA(decimal valorDaFirma, decimal ebitda)
```

## Como é calculado

EV/EBITDA = valor da firma / EBITDA. Indica quantos anos de geração operacional de caixa o negócio vale; ao contrário do P/L, não depende da estrutura de capital. O valor da firma vem de `Acoes.ValorDaFirma`, na data da análise, e o EBITDA, de `Contabil.EBITDA`, em geral dos últimos 12 meses.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorDaFirma` | `decimal` | Valor da firma (EV), em moeda. |
| `ebitda` | `decimal` | EBITDA do período, em moeda. |

## Retorno

Múltiplo EV/EBITDA, em vezes.

## Exemplo

```csharp
var multiplo = Acoes.ValorDaFirmaSobreEBITDA(1300m, 260m); // 5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `ebitda` é zero. |
