<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AliquotaIOFRegressivo

`RendaFixa.AliquotaIOFRegressivo` · [Renda fixa](README.md)

Obtém o limite do IOF regressivo, em fração do rendimento, para um prazo em dias corridos.

```csharp
public static decimal AliquotaIOFRegressivo(int diasCorridos)
```

## Como é calculado

Tabela do anexo do Decreto 6.306/2007 (art. 32): 96% no 1º dia, caindo até 3% no 29º e 0% a partir do 30º. O anexo começa no dia 1, então resgate no mesmo dia não está na tabela. Dias contados como em `RendaFixa.DiasParaIR`. As hipóteses de alíquota zero do art. 32, § 2º (LCA, CRA, debêntures, CRI, renda variável, entre outras) ficam a cargo de quem chama.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `diasCorridos` | `int` | Prazo da aplicação, em dias corridos; precisa ser pelo menos 1. |

## Retorno

Limite do IOF, em fração do rendimento (0,96 = 96%).

## Exemplo

```csharp
var limite = RendaFixa.AliquotaIOFRegressivo(10);
// limite = 0,66
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `diasCorridos` é menor que 1. |
