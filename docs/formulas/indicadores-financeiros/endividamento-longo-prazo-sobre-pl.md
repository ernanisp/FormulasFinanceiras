<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# EndividamentoLongoPrazoSobrePL

`IndicadoresFinanceiros.EndividamentoLongoPrazoSobrePL` · [Indicadores financeiros](README.md)

Calcula o endividamento de longo prazo sobre o patrimônio líquido.

```csharp
public static decimal EndividamentoLongoPrazoSobrePL(decimal passivoNaoCirculante, decimal patrimonioLiquido)
```

## Como é calculado

Endividamento de longo prazo sobre PL = passivo não circulante / patrimônio líquido. Quanto menor, menor o peso das dívidas de longo prazo frente ao capital próprio.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `passivoNaoCirculante` | `decimal` | Passivo não circulante, em moeda. |
| `patrimonioLiquido` | `decimal` | Patrimônio líquido, em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var indice = IndicadoresFinanceiros.EndividamentoLongoPrazoSobrePL(300m, 600m); // 0,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `patrimonioLiquido` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcLongTermDebtEquityRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
