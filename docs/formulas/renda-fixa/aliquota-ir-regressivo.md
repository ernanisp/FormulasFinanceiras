<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AliquotaIRRegressivo

`RendaFixa.AliquotaIRRegressivo` · [Renda fixa](README.md)

Obtém a alíquota da tabela regressiva de IR para um prazo em dias corridos.

```csharp
public static decimal AliquotaIRRegressivo(int diasCorridos)
```

## Como é calculado

Faixas: até 180 dias, 22,5%; de 181 a 360, 20%; de 361 a 720, 17,5%; acima de 720, 15% (Lei 11.033/2004, art. 1º; IN RFB 1.585/2015, art. 46). Contagem dos dias em `RendaFixa.DiasParaIR`. O IOF regressivo dos resgates em menos de 30 dias está em `RendaFixa.TributarResgate`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `diasCorridos` | `int` | Prazo da aplicação, em dias corridos; não pode ser negativo. |

## Retorno

Alíquota de IR, em fração (0,15 = 15%).

## Exemplo

```csharp
var aliquota = RendaFixa.AliquotaIRRegressivo(181);
// aliquota = 0,20
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `diasCorridos` é negativo. |
