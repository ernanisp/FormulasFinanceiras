<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IRRegressivo

`RendaFixa.IRRegressivo` · [Renda fixa](README.md)

Calcula o IR sobre o rendimento pela tabela regressiva. Rendimento negativo não gera imposto.

```csharp
public static decimal IRRegressivo(decimal rendimentoBruto, int diasCorridos)
```

## Como é calculado

Fórmula: `IR = máx(rendimentoBruto, 0) × alíquota(diasCorridos)`. Não desconta o IOF regressivo, que só existe antes do 30º dia; para resgates com menos de 30 dias, use `RendaFixa.TributarResgate`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `rendimentoBruto` | `decimal` | Rendimento bruto, em moeda (pode ser negativo). |
| `diasCorridos` | `int` | Prazo da aplicação, em dias corridos; não pode ser negativo. |

## Retorno

Imposto de renda devido, em moeda; zero se o rendimento for negativo ou nulo.

## Exemplo

```csharp
var ir = RendaFixa.IRRegressivo(1000m, 181);
// ir = 200
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `diasCorridos` é negativo. |
