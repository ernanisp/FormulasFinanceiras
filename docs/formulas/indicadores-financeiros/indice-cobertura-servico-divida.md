<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IndiceCoberturaServicoDivida

`IndicadoresFinanceiros.IndiceCoberturaServicoDivida` · [Indicadores financeiros](README.md)

Calcula o índice de cobertura do serviço da dívida.

```csharp
public static decimal IndiceCoberturaServicoDivida(decimal resultadoOperacionalLiquido, decimal servicoDivida)
```

## Como é calculado

Cobertura do serviço da dívida = resultado operacional líquido / serviço da dívida. O serviço da dívida é a soma de juros e amortizações do período. Quanto maior, melhor; abaixo de 1 a operação não gera o suficiente para pagar a dívida do período.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `resultadoOperacionalLiquido` | `decimal` | Resultado operacional líquido do período, em moeda. |
| `servicoDivida` | `decimal` | Serviço da dívida do período (juros + amortizações), em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var indice = IndicadoresFinanceiros.IndiceCoberturaServicoDivida(900m, 300m); // 3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `servicoDivida` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcDebtCoverageRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcDebtServiceCoverageRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
