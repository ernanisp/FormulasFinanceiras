<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CoberturaDeJuros

`IndicadoresFinanceiros.CoberturaDeJuros` · [Indicadores financeiros](README.md)

Calcula a cobertura de juros: quantas vezes o resultado operacional paga as despesas de juros.

```csharp
public static decimal CoberturaDeJuros(decimal ebit, decimal despesaJuros)
```

## Como é calculado

Cobertura de juros = EBIT / despesa de juros. Quanto maior, mais folgada a capacidade de pagar juros; abaixo de 1 o EBIT não cobre os juros.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ebit` | `decimal` | Resultado operacional antes de juros e impostos (EBIT), em moeda. |
| `despesaJuros` | `decimal` | Despesa de juros do período, em moeda. |

## Retorno

Índice em vezes.

## Exemplo

```csharp
var cobertura = IndicadoresFinanceiros.CoberturaDeJuros(600m, 200m); // 3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `despesaJuros` é zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcInterestCoverageRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
