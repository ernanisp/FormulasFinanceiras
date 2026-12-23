<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RegraDos72

`MatematicaFinanceira.RegraDos72` · [Matemática financeira](README.md)

Estima pela regra dos 72 o tempo para um capital dobrar.

```csharp
public static decimal RegraDos72(decimal taxaPorPeriodo)
```

## Como é calculado

n ≈ 72 / (taxa em %). É uma aproximação para juros compostos; para o valor exato use `MatematicaFinanceira.TempoDuplicacao`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaPorPeriodo` | `decimal` | Taxa de juros por período, em fração (0,06 = 6%). Precisa ser maior que zero. |

## Retorno

Tempo estimado de duplicação, em períodos da mesma unidade de tempo da taxa.

## Exemplo

```csharp
var periodos = MatematicaFinanceira.RegraDos72(0.06m); // 12
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaPorPeriodo` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcRuleOf72` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
