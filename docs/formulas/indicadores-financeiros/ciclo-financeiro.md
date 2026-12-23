<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CicloFinanceiro

`IndicadoresFinanceiros.CicloFinanceiro` · [Indicadores financeiros](README.md)

Calcula o ciclo financeiro (tempo entre pagar fornecedores e receber dos clientes).

```csharp
public static decimal CicloFinanceiro(decimal prazoMedioEstocagem, decimal prazoMedioRecebimento, decimal prazoMedioPagamento)
```

## Como é calculado

Ciclo financeiro = prazo médio de estocagem + prazo médio de recebimento − prazo médio de pagamento. Quanto menor, menor a necessidade de financiar o giro; negativo indica que os fornecedores financiam toda a operação. Os três prazos devem estar na mesma unidade.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `prazoMedioEstocagem` | `decimal` | Prazo médio de estocagem, em dias. |
| `prazoMedioRecebimento` | `decimal` | Prazo médio de recebimento, em dias. |
| `prazoMedioPagamento` | `decimal` | Prazo médio de pagamento, em dias. |

## Retorno

Ciclo financeiro em dias, que pode ser negativo.

## Exemplo

```csharp
var ciclo = IndicadoresFinanceiros.CicloFinanceiro(60m, 90m, 45m); // 105
```

## Nome na biblioteca original

- `FinancialFormulas.CalcCashConversionCycle` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
