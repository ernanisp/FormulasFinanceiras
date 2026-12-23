<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VariacaoPrecoEstimada

`RendaFixa.VariacaoPrecoEstimada` · [Renda fixa](README.md)

Estima a variação percentual do preço de um título para uma variação da taxa.

```csharp
public static decimal VariacaoPrecoEstimada(decimal durationModificada, decimal convexidade, decimal variacaoTaxa)
```

## Como é calculado

`ΔP / P ≈ −Dmod × Δy + ½ × C × Δy²`. Sem a convexidade (zero), é a aproximação linear pela duration. A duration, a convexidade e a variação da taxa precisam estar na mesma unidade de período.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `durationModificada` | `decimal` | Duration modificada, em períodos. |
| `convexidade` | `decimal` | Convexidade, em períodos ao quadrado (zero para ignorar). |
| `variacaoTaxa` | `decimal` | Variação da taxa por período, em fração (0,01 = alta de 1 ponto percentual). |

## Retorno

A variação estimada do preço, em fração (−0,02 = queda de 2%).

## Exemplo

```csharp
// −2 × 0,01 + 0,5 × 10 × 0,01²
var variacao = RendaFixa.VariacaoPrecoEstimada(2m, 10m, 0.01m); // -0,0195
```

## Erros

| Exceção | Quando |
|---|---|
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
