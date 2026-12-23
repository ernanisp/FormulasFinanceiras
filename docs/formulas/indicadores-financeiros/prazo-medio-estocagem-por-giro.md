<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrazoMedioEstocagemPorGiro

`IndicadoresFinanceiros.PrazoMedioEstocagemPorGiro` · [Indicadores financeiros](README.md)

Calcula o prazo médio de estocagem a partir do giro do estoque.

```csharp
public static decimal PrazoMedioEstocagemPorGiro(decimal giroEstoque, BaseDias baseDias = BaseDias.Corridos365)
```

## Como é calculado

Prazo médio de estocagem = dias do ano / giro do estoque. Quanto menor, menos tempo o estoque fica parado. O giro deve ser anual para ser coerente com `baseDias`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `giroEstoque` | `decimal` | Giro anual do estoque, em vezes (ver `IndicadoresFinanceiros.GiroEstoque`). |
| `baseDias` | `BaseDias` | Base de dias do ano (360, 365 ou 252); padrão 365 corridos. |

## Retorno

Prazo em dias.

## Exemplo

```csharp
var prazo = IndicadoresFinanceiros.PrazoMedioEstocagemPorGiro(6m, BaseDias.Corridos360); // 60
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `baseDias` não é um valor definido de `BaseDias` ou quando `giroEstoque` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcDaysInInventory` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcInventoryConversionPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
