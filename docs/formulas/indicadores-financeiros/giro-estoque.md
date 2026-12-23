<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# GiroEstoque

`IndicadoresFinanceiros.GiroEstoque` · [Indicadores financeiros](README.md)

Calcula o giro do estoque.

```csharp
public static decimal GiroEstoque(decimal cmvOuReceita, decimal estoqueMedio)
```

## Como é calculado

Giro do estoque = CMV (ou receita) / estoque médio. Quanto maior, mais rápido o estoque é renovado. Por convenção, o numerador é o custo das mercadorias vendidas (CMV) e o denominador, o estoque médio do período; usar a receita no lugar do CMV é uma aproximação aceita, mas os resultados não são comparáveis entre si.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `cmvOuReceita` | `decimal` | CMV (preferencial) ou receita do período, em moeda. |
| `estoqueMedio` | `decimal` | Estoque médio do período, em moeda. |

## Retorno

Giro em vezes por período.

## Exemplo

```csharp
var giro = IndicadoresFinanceiros.GiroEstoque(600m, 200m); // 3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `estoqueMedio` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcInventoryTurnoverRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcInventoryTurnover` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
