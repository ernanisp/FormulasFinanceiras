<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RendimentoLiquidoRegressivo

`RendaFixa.RendimentoLiquidoRegressivo` · [Renda fixa](README.md)

Calcula o rendimento líquido, depois do IR da tabela regressiva.

```csharp
public static decimal RendimentoLiquidoRegressivo(decimal rendimentoBruto, int diasCorridos)
```

## Como é calculado

Fórmula: `líquido = rendimentoBruto − IR`. Rendimento negativo não gera imposto e sai inalterado. Não desconta o IOF regressivo (veja `RendaFixa.TributarResgate`).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `rendimentoBruto` | `decimal` | Rendimento bruto, em moeda (pode ser negativo). |
| `diasCorridos` | `int` | Prazo da aplicação, em dias corridos; não pode ser negativo. |

## Retorno

Rendimento depois do imposto, em moeda.

## Exemplo

```csharp
var liquido = RendaFixa.RendimentoLiquidoRegressivo(1000m, 181);
// liquido = 800
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `diasCorridos` é negativo. |
