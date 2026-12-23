<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DepreciacaoSomaDosDigitos

`Contabil.DepreciacaoSomaDosDigitos` · [Contábil](README.md)

Calcula a depreciação do período pelo método da soma dos dígitos dos anos.

```csharp
public static decimal DepreciacaoSomaDosDigitos(decimal custoAquisicao, decimal valorResidual, decimal vidaUtil, int periodo)
```

## Como é calculado

Depreciação = (custo − residual) × (vida útil − período + 1) × 2 / (vida útil × (vida útil + 1)). A cota cai em linha reta a cada período e a soma das cotas da vida útil dá custo − residual. Equivale à função SDA do Excel.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custoAquisicao` | `decimal` | Custo de aquisição do bem, em moeda. |
| `valorResidual` | `decimal` | Valor residual esperado ao fim da vida útil, em moeda. |
| `vidaUtil` | `decimal` | Vida útil do bem, em períodos (por exemplo, anos); precisa ser maior que zero. |
| `periodo` | `int` | Período da cota, na mesma unidade da vida útil; maior que zero e no máximo a vida útil. |

## Retorno

Depreciação do período, em moeda.

## Exemplo

```csharp
// Exemplo da função SDA do Excel: custo 30.000, residual 7.500, 10 anos
var primeiroAno = Math.Round(Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 1), 2); // 4090,91
var decimoAno = Math.Round(Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 10), 2); // 409,09
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `vidaUtil` ou `periodo` é menor ou igual a zero, ou `periodo` é maior que `vidaUtil`. |
