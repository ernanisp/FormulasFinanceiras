<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# WACC

`AnaliseInvestimentos.WACC` · [Análise de investimentos](README.md)

Calcula o custo médio ponderado de capital (WACC).

```csharp
public static decimal WACC(decimal valorCapitalProprio, decimal valorDivida, decimal custoCapitalProprio, decimal custoDivida, decimal aliquotaImposto)
```

## Como é calculado

WACC = E / (E + D) × Ke + D / (E + D) × Kd × (1 − alíquota). Os pesos são os valores de capital próprio (E) e de dívida (D), de preferência a valor de mercado. O fator (1 − alíquota) desconta o benefício fiscal dos juros, que são dedutíveis; a alíquota é a da empresa e fica a cargo de quem chama. É a taxa que desconta o `AnaliseInvestimentos.FluxoCaixaLivreEmpresa` no valuation. O custo do capital próprio pode vir do `Acoes.CAPM`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorCapitalProprio` | `decimal` | Valor do capital próprio (E), em moeda; não pode ser negativo. |
| `valorDivida` | `decimal` | Valor da dívida onerosa (D), em moeda; não pode ser negativo. |
| `custoCapitalProprio` | `decimal` | Custo do capital próprio (Ke), em fração (0,15 = 15%). |
| `custoDivida` | `decimal` | Custo da dívida antes do imposto (Kd), em fração (0,10 = 10%). |
| `aliquotaImposto` | `decimal` | Alíquota de imposto sobre o lucro que os juros reduzem, em fração (0,34 = 34%). |

## Retorno

O custo médio ponderado de capital, em fração (0,1164 = 11,64%).

## Exemplo

```csharp
// 600 / 1000 × 15% + 400 / 1000 × 10% × (1 − 34%)
decimal wacc = AnaliseInvestimentos.WACC(600m, 400m, 0.15m, 0.10m, 0.34m); // 0,1164
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorCapitalProprio` ou `valorDivida` é negativo. |
| `ArgumentException` | A soma de `valorCapitalProprio` e `valorDivida` é zero (parâmetro `valorDivida`). |
