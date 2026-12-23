<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# GrauAlavancagemFinanceira

`IndicadoresFinanceiros.GrauAlavancagemFinanceira` · [Indicadores financeiros](README.md)

Grau de alavancagem financeira: EBIT / (EBIT − despesas financeiras).

```csharp
public static decimal GrauAlavancagemFinanceira(decimal ebit, decimal despesasFinanceiras)
```

## Como é calculado

GAF = EBIT / (EBIT − despesas financeiras), em que o denominador é o lucro antes do imposto. Quanto maior, mais o lucro por ação reage a variações no EBIT; igual a 1 quando não há despesa financeira.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ebit` | `decimal` | Resultado operacional antes de juros e impostos (EBIT), em moeda. |
| `despesasFinanceiras` | `decimal` | Despesas financeiras do período, em moeda. |

## Retorno

Grau em vezes.

## Exemplo

```csharp
var gaf = IndicadoresFinanceiros.GrauAlavancagemFinanceira(6000m, 2000m); // 1,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando o lucro antes do imposto (`ebit` − `despesasFinanceiras`) é zero; o nome do parâmetro informado é `lucroAntesDoImposto`. |
