<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# FluxoCaixaLivreEmpresa

`AnaliseInvestimentos.FluxoCaixaLivreEmpresa` · [Análise de investimentos](README.md)

Calcula o fluxo de caixa livre para a empresa (FCFF).

```csharp
public static decimal FluxoCaixaLivreEmpresa(decimal ebit, decimal aliquotaImposto, decimal depreciacaoAmortizacao, decimal capex, decimal variacaoCapitalGiro)
```

## Como é calculado

FCFF = EBIT × (1 − alíquota) + Depreciação e amortização − CAPEX − Variação do capital de giro. Uma variação positiva do capital de giro reduz o fluxo. Nenhum argumento é validado: valores negativos são legítimos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ebit` | `decimal` | Resultado operacional antes de juros e impostos (EBIT), em moeda. |
| `aliquotaImposto` | `decimal` | Alíquota de imposto sobre o EBIT, em fração (0,25 = 25%). |
| `depreciacaoAmortizacao` | `decimal` | Depreciação e amortização do período, em moeda (despesa não caixa somada de volta). |
| `capex` | `decimal` | Investimento em ativos fixos do período (CAPEX), em moeda, como valor positivo. |
| `variacaoCapitalGiro` | `decimal` | Variação do capital de giro no período, em moeda; positiva quando aumenta. |

## Retorno

O fluxo de caixa livre da empresa, em moeda.

## Exemplo

```csharp
// 100 × (1 − 0,25) + 20 − 30 − 10
decimal fcff = AnaliseInvestimentos.FluxoCaixaLivreEmpresa(100m, 0.25m, 20m, 30m, 10m); // 55
```

## Nome na biblioteca original

- `CorporateFormulas.CalcFreeCashFlowToFirm` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
