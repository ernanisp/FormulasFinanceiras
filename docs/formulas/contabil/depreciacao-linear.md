<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DepreciacaoLinear

`Contabil.DepreciacaoLinear` · [Contábil](README.md)

Calcula a depreciação linear por período.

```csharp
public static decimal DepreciacaoLinear(decimal custoAquisicao, decimal valorResidual, decimal vidaUtil)
```

## Como é calculado

Depreciação por período = (custo de aquisição − valor residual) / vida útil. A cota é constante em todos os períodos; a vida útil e a cota usam a mesma unidade de tempo (por exemplo, anos).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custoAquisicao` | `decimal` | Custo de aquisição do bem, em moeda. |
| `valorResidual` | `decimal` | Valor residual esperado ao fim da vida útil, em moeda. |
| `vidaUtil` | `decimal` | Vida útil do bem, em períodos (por exemplo, anos). |

## Retorno

Depreciação por período, em moeda.

## Exemplo

```csharp
var cota = Contabil.DepreciacaoLinear(10000m, 2000m, 8m); // 1000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `vidaUtil` é menor ou igual a zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcStraightLineMethod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
