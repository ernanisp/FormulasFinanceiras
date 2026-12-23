<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrazoMedioPagamento

`IndicadoresFinanceiros.PrazoMedioPagamento` · [Indicadores financeiros](README.md)

Calcula o prazo médio de pagamento aos fornecedores.

```csharp
public static decimal PrazoMedioPagamento(decimal fornecedores, decimal compras, BaseDias baseDias = BaseDias.Corridos365)
```

## Como é calculado

Prazo médio de pagamento = fornecedores / compras × dias do ano. Quanto maior, mais prazo a empresa obtém dos fornecedores. As compras devem ser anuais para a conversão em dias ser coerente com `baseDias`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fornecedores` | `decimal` | Saldo de fornecedores (de preferência médio), em moeda. |
| `compras` | `decimal` | Compras do período anual, em moeda. |
| `baseDias` | `BaseDias` | Base de dias do ano (360, 365 ou 252); padrão 365 corridos. |

## Retorno

Prazo em dias.

## Exemplo

```csharp
var prazo = IndicadoresFinanceiros.PrazoMedioPagamento(300m, 1200m, BaseDias.Corridos360); // 90
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `compras` é zero ou quando `baseDias` não é um valor definido de `BaseDias`. |

## Nome na biblioteca original

- `FinancialFormulas.CalcPayablesConversionPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
