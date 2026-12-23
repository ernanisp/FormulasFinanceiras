<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrazoMedioRecebimentoPorGiro

`IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro` · [Indicadores financeiros](README.md)

Calcula o prazo médio de recebimento a partir do giro das contas a receber.

```csharp
public static decimal PrazoMedioRecebimentoPorGiro(decimal giroContasReceber, BaseDias baseDias = BaseDias.Corridos365)
```

## Como é calculado

Prazo médio de recebimento = dias do ano / giro das contas a receber. Quanto menor, mais rápido a empresa recebe. O giro deve ser anual para ser coerente com `baseDias`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `giroContasReceber` | `decimal` | Giro anual das contas a receber, em vezes (ver `IndicadoresFinanceiros.GiroContasReceber`). |
| `baseDias` | `BaseDias` | Base de dias do ano (360, 365 ou 252); padrão 365 corridos. |

## Retorno

Prazo em dias.

## Exemplo

```csharp
var prazo = IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro(4m, BaseDias.Corridos360); // 90
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `baseDias` não é um valor definido de `BaseDias` ou quando `giroContasReceber` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcAverageCollectionPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `GeneralFinanceFormulas.CalcAverageCollectionPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
