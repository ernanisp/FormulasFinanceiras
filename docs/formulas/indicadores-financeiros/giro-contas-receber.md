<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# GiroContasReceber

`IndicadoresFinanceiros.GiroContasReceber` · [Indicadores financeiros](README.md)

Calcula o giro das contas a receber.

```csharp
public static decimal GiroContasReceber(decimal receitaVendasPrazo, decimal contasReceberMedio)
```

## Como é calculado

Giro das contas a receber = receita de vendas a prazo / contas a receber médio. Quanto maior, mais rápido os clientes pagam.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `receitaVendasPrazo` | `decimal` | Receita de vendas a prazo do período, em moeda. |
| `contasReceberMedio` | `decimal` | Saldo médio de contas a receber do período, em moeda. |

## Retorno

Giro em vezes por período.

## Exemplo

```csharp
var giro = IndicadoresFinanceiros.GiroContasReceber(1200m, 300m); // 4
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `contasReceberMedio` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcReceivablesTurnoverRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `FinancialFormulas.CalcReceivablesTurnoverRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
