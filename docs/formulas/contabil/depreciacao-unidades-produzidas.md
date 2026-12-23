<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DepreciacaoUnidadesProduzidas

`Contabil.DepreciacaoUnidadesProduzidas` · [Contábil](README.md)

Calcula a depreciação do período pelo método das unidades produzidas.

```csharp
public static decimal DepreciacaoUnidadesProduzidas(decimal custoAquisicao, decimal valorResidual, decimal producaoTotalEstimada, decimal producaoPeriodo)
```

## Como é calculado

Depreciação = ((custo de aquisição − valor residual) / produção total estimada) × produção do período. A depreciação acompanha o uso do bem, e não o tempo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custoAquisicao` | `decimal` | Custo de aquisição do bem, em moeda. |
| `valorResidual` | `decimal` | Valor residual esperado, em moeda. |
| `producaoTotalEstimada` | `decimal` | Produção total estimada durante a vida do bem, em unidades produzidas. |
| `producaoPeriodo` | `decimal` | Produção efetiva do período, em unidades produzidas. |

## Retorno

Depreciação do período, em moeda.

## Exemplo

```csharp
var cota = Contabil.DepreciacaoUnidadesProduzidas(10000m, 2000m, 8000m, 1000m); // 1000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `producaoTotalEstimada` é menor ou igual a zero, ou `producaoPeriodo` é negativa. |

## Nome na biblioteca original

- `FinancialFormulas.CalcUnitsOfProduction` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
