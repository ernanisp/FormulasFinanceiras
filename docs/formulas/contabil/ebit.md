<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# EBIT

`Contabil.EBIT` · [Contábil](README.md)

Calcula o EBIT (lucro antes dos juros e do imposto de renda).

```csharp
public static decimal EBIT(decimal receita, decimal despesasOperacionais)
```

## Como é calculado

EBIT = receita − despesas operacionais.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `receita` | `decimal` | Receita considerada, em moeda. |
| `despesasOperacionais` | `decimal` | Despesas operacionais (incluindo custos), em moeda. |

## Retorno

EBIT, em moeda.

## Exemplo

```csharp
var ebit = Contabil.EBIT(1000m, 800m); // 200
```

## Nome na biblioteca original

- `FinancialFormulas.CalcEbit` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
