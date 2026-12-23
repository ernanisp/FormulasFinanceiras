<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# GrauAlavancagemTotal

`IndicadoresFinanceiros.GrauAlavancagemTotal` · [Indicadores financeiros](README.md)

Grau de alavancagem total: GAO × GAF.

```csharp
public static decimal GrauAlavancagemTotal(decimal grauAlavancagemOperacional, decimal grauAlavancagemFinanceira)
```

## Como é calculado

GAT = GAO × GAF. Mede quanto o lucro após o resultado financeiro reage a variações nas vendas. Os graus são recebidos prontos (ver `IndicadoresFinanceiros.GrauAlavancagemOperacional` e `IndicadoresFinanceiros.GrauAlavancagemFinanceira`) e não são validados.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `grauAlavancagemOperacional` | `decimal` | Grau de alavancagem operacional, em vezes. |
| `grauAlavancagemFinanceira` | `decimal` | Grau de alavancagem financeira, em vezes. |

## Retorno

Grau em vezes.

## Exemplo

```csharp
var gat = IndicadoresFinanceiros.GrauAlavancagemTotal(2.5m, 1.6m); // 4
```
