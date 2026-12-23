<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FluxoCaixaLivreAcionista

`AnaliseInvestimentos.FluxoCaixaLivreAcionista` · [Análise de investimentos](README.md)

Calcula o fluxo de caixa livre para o acionista (FCFE).

```csharp
public static decimal FluxoCaixaLivreAcionista(decimal lucroLiquido, decimal depreciacaoAmortizacao, decimal capex, decimal variacaoCapitalGiro, decimal captacaoLiquida)
```

## Como é calculado

FCFE = Lucro líquido + Depreciação e amortização − Variação do capital de giro − CAPEX + Captação líquida. Uma variação positiva do capital de giro (aumento da necessidade de capital) reduz o fluxo; a captação líquida é a dívida nova menos as amortizações. Nenhum argumento é validado: valores negativos são legítimos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `depreciacaoAmortizacao` | `decimal` | Depreciação e amortização do período, em moeda (despesa não caixa somada de volta). |
| `capex` | `decimal` | Investimento em ativos fixos do período (CAPEX), em moeda, como valor positivo. |
| `variacaoCapitalGiro` | `decimal` | Variação do capital de giro no período, em moeda; positiva quando aumenta. |
| `captacaoLiquida` | `decimal` | Captação líquida de dívida no período (novas dívidas menos amortizações), em moeda. |

## Retorno

O fluxo de caixa livre do acionista, em moeda.

## Exemplo

```csharp
// 100 + 20 − 10 − 30 + 5
decimal fcfe = AnaliseInvestimentos.FluxoCaixaLivreAcionista(100m, 20m, 30m, 10m, 5m); // 85
```

## Nome na biblioteca original

- `CorporateFormulas.CalcFreeCashFlowToEquity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
