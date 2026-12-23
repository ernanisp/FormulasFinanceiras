<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrazoMedioRecebimento

`IndicadoresFinanceiros.PrazoMedioRecebimento` · [Indicadores financeiros](README.md)

Calcula o prazo médio de recebimento a partir das contas a receber e da receita.

```csharp
public static decimal PrazoMedioRecebimento(decimal contasReceber, decimal receitaVendas, BaseDias baseDias = BaseDias.Corridos365)
```

## Como é calculado

Prazo médio de recebimento = contas a receber × dias do ano / receita de vendas. Quanto menor, mais rápido a empresa recebe. A multiplicação ocorre antes da divisão para haver um só arredondamento (ver Precisao/UnificacaoDuplicadosTests). O período da receita deve ser anual para a conversão em dias ser coerente com `baseDias`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `contasReceber` | `decimal` | Saldo de contas a receber (de preferência médio), em moeda. |
| `receitaVendas` | `decimal` | Receita de vendas do período anual, em moeda. |
| `baseDias` | `BaseDias` | Base de dias do ano (360, 365 ou 252) usada para converter a razão em dias; padrão 365 corridos. |

## Retorno

Prazo em dias.

## Exemplo

```csharp
var prazo = IndicadoresFinanceiros.PrazoMedioRecebimento(250m, 1000m, BaseDias.Corridos360); // 90
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `baseDias` não é um valor definido de `BaseDias` ou quando `receitaVendas` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcAverageCollectionPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcReceivablesConversionPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
