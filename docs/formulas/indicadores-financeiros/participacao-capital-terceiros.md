<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ParticipacaoCapitalTerceiros

`IndicadoresFinanceiros.ParticipacaoCapitalTerceiros` · [Indicadores financeiros](README.md)

Calcula a participação de capital de terceiros em relação ao patrimônio líquido.

```csharp
public static decimal ParticipacaoCapitalTerceiros(decimal capitalTerceiros, decimal patrimonioLiquido)
```

## Como é calculado

Participação de capital de terceiros = capital de terceiros / patrimônio líquido. Quanto menor, menor a dependência de recursos de terceiros frente aos próprios.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `capitalTerceiros` | `decimal` | Capital de terceiros (passivo exigível), em moeda. |
| `patrimonioLiquido` | `decimal` | Patrimônio líquido, em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var indice = IndicadoresFinanceiros.ParticipacaoCapitalTerceiros(600m, 400m); // 1,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `patrimonioLiquido` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcDebtToEquityRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcDebtEquityRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
