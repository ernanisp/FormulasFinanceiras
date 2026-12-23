<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TributarResgate

`RendaFixa.TributarResgate` · [Renda fixa](README.md)

Calcula o IOF regressivo e o IR da tabela regressiva de um resgate de renda fixa.

```csharp
public static TributacaoResgate TributarResgate(decimal valorAplicado, decimal valorResgate, int diasCorridos)
```

## Como é calculado

`IOF` por `RendaFixa.IOFRegressivo`; `IR = máx(rendimento − IOF, 0) × alíquota(diasCorridos)`, porque a base do IR é "a diferença positiva entre o valor da alienação, líquido do IOF, quando couber, e o valor da aplicação financeira" (IN RFB 1.585/2015, art. 46, § 1º; RIR, art. 793). Sem arredondamento. Quem chama decide se a operação está sujeita ao IOF (art. 32, § 2º).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorAplicado` | `decimal` | Valor aplicado, em moeda; não pode ser negativo. |
| `valorResgate` | `decimal` | Valor do resgate, em moeda; não pode ser negativo. |
| `diasCorridos` | `int` | Prazo da aplicação, em dias corridos (veja `RendaFixa.DiasParaIR`); precisa ser pelo menos 1 quando há rendimento (0 é aceito sem rendimento). |

## Retorno

O rendimento bruto, o IOF, o IR e o rendimento líquido.

## Exemplo

```csharp
var r = RendaFixa.TributarResgate(10000m, 11000m, 10);
// r.IOF = 660; r.IR = 76,5 ((1.000 − 660) × 22,5%); r.RendimentoLiquido = 263,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorAplicado` ou `valorResgate` é negativo, `diasCorridos` é negativo, ou é menor que 1 com rendimento. |
