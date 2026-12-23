<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FluxoCaixaOperacionalSobreDivida

`IndicadoresFinanceiros.FluxoCaixaOperacionalSobreDivida` · [Indicadores financeiros](README.md)

Calcula o fluxo de caixa operacional sobre a dívida total.

```csharp
public static decimal FluxoCaixaOperacionalSobreDivida(decimal fluxoCaixaOperacional, decimal dividaTotal)
```

## Como é calculado

Fluxo de caixa operacional sobre dívida = fluxo de caixa operacional / dívida total. Quanto maior, mais rápido a geração de caixa da operação consegue quitar a dívida (0,25 = quitaria 25% da dívida por período).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxoCaixaOperacional` | `decimal` | Fluxo de caixa operacional do período, em moeda. |
| `dividaTotal` | `decimal` | Dívida total, em moeda. |

## Retorno

Índice em fração.

## Exemplo

```csharp
var indice = IndicadoresFinanceiros.FluxoCaixaOperacionalSobreDivida(50m, 200m); // 0,25
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `dividaTotal` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcOperatingCashFlowRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
