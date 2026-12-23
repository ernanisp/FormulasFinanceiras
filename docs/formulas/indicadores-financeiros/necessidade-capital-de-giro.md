<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# NecessidadeCapitalDeGiro

`IndicadoresFinanceiros.NecessidadeCapitalDeGiro` · [Indicadores financeiros](README.md)

Necessidade de capital de giro: ativo cíclico (operacional) menos passivo cíclico.

```csharp
public static decimal NecessidadeCapitalDeGiro(decimal ativoCiclico, decimal passivoCiclico)
```

## Como é calculado

Necessidade de capital de giro = ativo cíclico − passivo cíclico. Positiva indica que a operação consome recursos; negativa, que gera recursos. Convenção de Assaf Neto (modelo Fleuriet); não há norma que a defina.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ativoCiclico` | `decimal` | Ativo cíclico (operacional), em moeda. |
| `passivoCiclico` | `decimal` | Passivo cíclico (operacional), em moeda. |

## Retorno

Valor em moeda, que pode ser negativo.

## Exemplo

```csharp
var ncg = IndicadoresFinanceiros.NecessidadeCapitalDeGiro(80000m, 50000m); // 30000
```
