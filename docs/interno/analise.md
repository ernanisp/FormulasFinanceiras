# Análise — Financial-Formulas-Library → FormulasFinanceiras (Fase 1)

> Fase 1, somente leitura. Base analisada: clone de
> `srbrettle/Financial-Formulas-Library-.NET-Standard`, commit `21950a7` (22/11/2019, Scott Brettle),
> versão `1.3.1` no `.csproj`. Data da análise: 25/09/2026.
>
> **Como os números foram obtidos.** As afirmações marcadas com 🔬 foram medidas: copiei os `.cs`
> originais, sem alteração, para um console `net10.0` fora do repositório (scratchpad) e rodei as
> chamadas. Os valores de referência "exatos" vêm de uma potência `decimal` por quadrados
> sucessivos (expoente inteiro), sem passar por `double`. Onde cito Excel/HP-12C, **comparei com a
> fórmula que essas ferramentas documentam, não com o software em execução**. Nenhum dos 157
> testes originais foi executado nesta fase: o projeto de testes é `netcoreapp2.1`, que não está
> instalado. Eles rodam na Fase 2.

## Sumário executivo

- **O inventário do prompt está correto:** 157 métodos `public static decimal` em 6 classes e 157
  `[Fact]`, exatamente 1 por método, todos no caminho feliz.
- **A matemática está, em geral, certa.** Das 157 fórmulas, 149 batem com a referência de
  livro-texto sem ressalva. Há 1 fórmula sem referência conhecida (`CalcInventoryConversionRatio`), 1
  cujo resultado depende de convenção não documentada (`CalcWeightedAverage`), 1 que exige
  crescimento em pontos percentuais (`CalcPegRatio`) e 5 variantes simplificadas que precisam ser
  documentadas (#56, #67, #72, S7, S11). Os valores esperados dos testes originais conferem com a
  referência nos casos recalculados.
- **Os problemas reais são de contrato, não de álgebra:** ausência de validação, exceções
  genéricas, `decimal` com precisão de `double`, taxa zero não tratada (o Excel trata), coleções não
  genéricas e **muitos duplicados semânticos**. O prompt lista 13 nomes repetidos; encontrei mais
  **17 grupos de funções com nomes diferentes e a mesma fórmula**.
- **Proposta:** reorganizar as 6 classes em 8 por domínio: `MatematicaFinanceira`, `Bancario`,
  `Contabil`, `IndicadoresFinanceiros`, `AnaliseInvestimentos`, `Acoes`, `RendaFixa` e
  `MercadoFinanceiro`. Isso elimina os duplicados de forma natural, e a API nova fica com cerca de
  120 métodos, antes das funções brasileiras.

---

## 1. Inventário dos 157 métodos

**Legenda.**
`dbl` = usa `Math.Pow/Log/Exp` via `double` (P = Pow, L = Log, E = Exp).
`Val` = valida entrada: **não em todos os 157**.
`Teste` = tem `[Fact]`: **sim em todos os 157**, sempre um caso feliz.
`Taxa` = forma esperada da taxa: **fr** = fração (0,04 = 4%), **pp** = pontos percentuais (4 = 4%),
**—** = não recebe taxa, **ind** = a unidade não importa (a fórmula é linear na taxa).
`Retorno`: **x** = índice/razão, **fr** = fração, **R$** = valor monetário, **dias**, **per** = nº de
períodos.
`BR` = aplicável no Brasil: **sim** / **adaptar** / **não**.

### 1.1 `BankingFormulas` (14)

| # | Método | Parâmetros | Fórmula | dbl | Val | Teste | Taxa | Retorno | BR |
|---|---|---|---|---|---|---|---|---|---|
| 1 | CalcAnnualPercentageYield | statedAnnualInterestRate, numberOfTimesCompounded | (1 + i/m)^m − 1 | P | não | sim | fr | fr | adaptar — é a "taxa efetiva a partir da nominal" (ex.: 12% a.a. capitalizados mensalmente) |
| 2 | CalcBalloonLoanPayment | presentValue, balloonAmount, ratePerPeriod, numberOfPeriods | (VP − B/(1+i)^n) · i / (1 − (1+i)^−n) | P | não | sim | fr | R$ | sim (parcela com balão/VRG) |
| 3 | CalcCompoundInterest | principal, ratePerPeriod, numberOfPeriods | C · ((1+i)^n − 1) — **só os juros** | P | não | sim | fr | R$ | sim |
| 4 | CalcContinuousCompounding | principal, rate, time | C · e^(i·t) — **montante**, não juros | E | não | sim | fr | R$ | sim (uso raro) |
| 5 | CalcDebtToIncomeRatio | monthlyDebtPayments, grossMonthlyIncome | parcelas / renda | — | não | sim | — | fr | sim (comprometimento de renda) |
| 6 | CalcBalloonBalanceOfLoan | presentValue, payment, ratePerPayment, numberOfPayments | VP(1+i)^n − PMT·((1+i)^n − 1)/i | P | não | sim | fr | R$ | sim — **duplicado do #8** |
| 7 | CalcLoanPayment | presentValue, ratePerPeriod, numberOfPeriods | i·VP / (1 − (1+i)^−n) | P | não | sim | fr | R$ | sim (parcela Price) |
| 8 | CalcRemainingBalanceOnLoan | presentValue, payment, ratePerPayment, numberOfPayments | igual ao #6 | P | não | sim | fr | R$ | sim (saldo devedor Price) |
| 9 | CalcLoanToDepositRatio | loans, deposits | empréstimos / depósitos | — | não | sim | — | x | sim |
| 10 | CalcLoanToValueRatio | loanAmount, valueOfCollateral | financiado / garantia | — | não | sim | — | fr | sim (LTV imobiliário) |
| 11 | CalcSimpleInterest | principal, rate, time | C·i·t | — | não | sim | ind | R$ | sim |
| 12 | CalcSimpleInterestRate | principal, interest, time | J / (C·t) | — | não | sim | — | fr | sim |
| 13 | CalcSimpleInterestPrincipal | interest, rate, time | J / (i·t) | — | não | sim | fr | R$ | sim |
| 14 | CalcSimpleInterestTime | principal, interest, rate | J / (i·C) | — | não | sim | fr | per | sim |

### 1.2 `CorporateFormulas` (25)

| # | Método | Parâmetros | Fórmula | dbl | Val | Teste | Taxa | Retorno | BR |
|---|---|---|---|---|---|---|---|---|---|
| 15 | CalcAssetToSalesRatio | totalAssets, salesRevenue | AT / receita | — | não | sim | — | x | sim |
| 16 | CalcAssetTurnoverRatio | salesRevenue, totalAssets | receita / AT | — | não | sim | — | x | sim (giro do ativo) |
| 17 | CalcAverageCollectionPeriod | receivablesTurnover | 365 / giro | — | não | sim | — | dias | adaptar (base de dias) |
| 18 | CalcContributionMargin | pricePerProduct, variableCostPerProduct | p − cv | — | não | sim | — | R$ | sim (MC unitária) |
| 19 | CalcCurrentRatio | currentAssets, currentLiabilities | AC / PC | — | não | sim | — | x | sim |
| 20 | CalcDaysInInventory | inventoryTurnover | 365 / giro | — | não | sim | — | dias | adaptar (base) |
| 21 | CalcDebtCoverageRatio | netOperatingIncome, debtService | ROL / serviço da dívida | — | não | sim | — | x | sim (ICSD) |
| 22 | CalcDebtRatio | totalLiabilities, totalAssets | PT / AT | — | não | sim | — | fr | sim |
| 23 | CalcDebtToEquityRatio | totalLiabilities, totalEquity | PT / PL | — | não | sim | — | x | sim (participação de capital de terceiros) |
| 24 | CalcDiscountedPaybackPeriod | initialInvestment, rate, periodicCashFlow | ln(1 / (1 − I·i/FC)) / ln(1+i) | L | não | sim | fr | per | adaptar — só vale para fluxo **constante** |
| 25 | CalcEquivalentAnnualAnnuity | netPresentValue, ratePerPeriod, numberOfPeriods | i·VPL / (1 − (1+i)^−n) | P | não | sim | fr | R$ | sim (VAUE) |
| 26 | CalcFreeCashFlowToEquity | netIncome, depreciationAndAmortization, capitalExpenditure, changeInWorkingCapital, netBorrowing | LL + D&A − ΔCG − Capex + captação líquida | — | não | sim | — | R$ | sim |
| 27 | CalcFreeCashFlowToFirm | ebit, taxRate, depreciationAndAmortization, capitalExpenditure, changeInWorkingCapital | EBIT(1−t) + D&A − Capex − ΔCG | — | não | sim | fr | R$ | adaptar (t = IRPJ + CSLL conforme o regime — `A CONFIRMAR`) |
| 28 | CalcInterestCoverageRatio | ebit, interestExpense | EBIT / despesa de juros | — | não | sim | — | x | sim |
| 29 | CalcInventoryTurnoverRatio | sales, inventory | vendas / estoque | — | não | sim | — | x | adaptar (no Brasil se usa mais CMV / estoque médio) |
| 30 | CalcNetPresentValue | initialInvestment, `ICollection` cashFlows, discountRate | −I + Σ FCₜ/(1+i)^t, t = 1..n | P | não | sim | fr | R$ | sim (= `VPL` do Excel − I; = NPV da HP-12C com CF0 = −I) |
| 31 | CalcNetProfitMargin | netIncome, salesRevenue | LL / receita | — | não | sim | — | fr | sim |
| 32 | CalcNetWorkingCapital | currentAssets, currentLiabilities | AC − PC | — | não | sim | — | R$ | sim (CCL) |
| 33 | CalcPaybackPeriod | initialInvestment, periodicCashFlow | I / FC | — | não | sim | — | per | adaptar (só fluxo constante) |
| 34 | CalcQuickRatio | quickAssets, currentLiabilities | ativos de liquidez rápida / PC | — | não | sim | — | x | adaptar (no Brasil: (AC − Estoques)/PC) |
| 35 | CalcReceivablesTurnoverRatio | salesRevenue, averageAccountsReceivable | receita / CR médio | — | não | sim | — | x | sim |
| 36 | CalcRetentionRatio | netIncome, dividends | (LL − Div) / LL | — | não | sim | — | fr | sim |
| 37 | CalcReturnOnAssets | netIncome, averageTotalAssets | LL / AT médio | — | não | sim | — | fr | sim |
| 38 | CalcReturnOnEquity | netIncome, averageStockholdersEquity | LL / PL médio | — | não | sim | — | fr | sim |
| 39 | CalcReturnOnInvestment | earnings, initialInvestment | (G − I) / I — `earnings` é o **valor obtido**, não o lucro | — | não | sim | — | fr | sim (nome do parâmetro engana) |

### 1.3 `FinancialFormulas` (47)

| # | Método | Parâmetros | Fórmula | dbl | Val | Teste | Taxa | Retorno | BR |
|---|---|---|---|---|---|---|---|---|---|
| 40 | CalcAssetTurnover | netSales, totalAssets | VL / AT | — | não | sim | — | x | sim — dup. #16 |
| 41 | CalcAverageCollectionPeriod | accountsReceivable, annualCreditSales | CR / (vendas a prazo / 365) | — | não | sim | — | dias | adaptar (PMR, base) |
| 42 | CalcCashConversionCycle | inventoryConversionPeriod, receivablesConversionPeriod, payablesConversionPeriod | PME + PMR − PMP | — | não | sim | — | dias | sim (ciclo financeiro) |
| 43 | CalcInventoryConversionPeriod | inventoryTurnoverRatio | 365 / giro | — | não | sim | — | dias | adaptar — dup. #20 |
| 44 | CalcInventoryConversionRatio | sales, costOfGoodsSold | **(vendas / 2) / CMV** ⚠ | — | não | sim | — | x | **não — fórmula sem referência (ver §2)** |
| 45 | CalcInventoryTurnover | sales, averageInventory | vendas / estoque médio | — | não | sim | — | x | adaptar — dup. #29 |
| 46 | CalcPayablesConversionPeriod | accountsPayable, purchases | (fornecedores / compras) · 365 | — | não | sim | — | dias | adaptar (PMP, base) |
| 47 | CalcReceivablesConversionPeriod | receivables, netSales | (CR / VL) · 365 | — | não | sim | — | dias | adaptar — mesma fórmula do #41 |
| 48 | CalcReceivablesTurnoverRatio | netCreditSales, averageNetReceivables | vendas a prazo / CR médio | — | não | sim | — | x | sim — dup. #35 |
| 49 | CalcAssets | liabilities, equity | P + PL | — | não | sim | — | R$ | sim |
| 50 | CalcEbit | revenue, operatingExpenses | receita − despesas operacionais | — | não | sim | — | R$ | sim (simplificado: as despesas precisam incluir o CMV) |
| 51 | CalcEquity | assets, liabilities | A − P | — | não | sim | — | R$ | sim |
| 52 | CalcGrossProfit | revenue, costOfGoodsSold | receita − CMV | — | não | sim | — | R$ | sim |
| 53 | CalcLiabilities | assets, equity | A − PL | — | não | sim | — | R$ | sim |
| 54 | CalcNetProfit | grossProfit, operatingExpenses, taxes, interest | LB − DO − tributos − juros | — | não | sim | — | R$ | sim |
| 55 | CalcOperatingProfit | grossProfit, operatingExpenses | LB − DO | — | não | sim | — | R$ | sim |
| 56 | CalcSalesRevenue | grossSales, salesOfReturnsAndAllowances | RB − devoluções/abatimentos | — | não | sim | — | R$ | adaptar — a receita líquida no Brasil também deduz os tributos sobre vendas (Lei 6.404/1976, art. 187, I) |
| 57 | CalcDebtEquityRatio | totalLiabilities, shareholderEquity | PT / PL | — | não | sim | — | x | sim — dup. #23 |
| 58 | CalcDebtRatio | totalLiabilities, totalAssets | PT / AT | — | não | sim | — | fr | sim — dup. #22 |
| 59 | CalcDebtServiceCoverageRatio | netOperatingIncome, totalDebtService | ROL / serviço da dívida | — | não | sim | — | x | sim — dup. #21 |
| 60 | CalcLongTermDebtEquityRatio | longTermLiabilities, equity | PNC / PL | — | não | sim | — | x | sim |
| 61 | CalcBookValue | acquisitionCost, depreciation | custo − depreciação acumulada | — | não | sim | — | R$ | sim |
| 62 | CalcDecliningBalance | depreciationRate, bookValueAtBeginningOfYear | taxa · VC no início do período | — | não | sim | fr | R$ | adaptar (aceito pelo CPC 27; dedutibilidade fiscal `A CONFIRMAR`) |
| 63 | CalcUnitsOfProduction | costOfAsset, residualValue, estimatedTotalProduction, actualProduction | (C − VR) / produção total · produção real | — | não | sim | — | R$ | sim |
| 64 | CalcStraightLineMethod | costOfFixedAsset, residualValue, usefulLifeOfAsset | (C − VR) / vida útil | — | não | sim | — | R$ | sim (a vida útil fiscal vem da IN RFB 1.700/2017, Anexo III) |
| 65 | CalcCashRatio | cash, marketableSecurities, currentLiabilities | (caixa + aplicações) / PC | — | não | sim | — | x | sim (liquidez imediata) |
| 66 | CalcCurrentRatio | currentAssets, currentLiabilities | AC / PC | — | não | sim | — | x | sim — dup. #19 |
| 67 | CalcOperatingCashFlowRatio | operatingCashFlow, totalDebts | FCO / **dívida total** | — | não | sim | — | x | adaptar (a definição usual divide pelo PC) |
| 68 | CalcQuickRatio | currentAssets, inventories, currentLiabilities | (AC − Estoques) / PC | — | não | sim | — | x | sim (liquidez seca) |
| 69 | CalcDividendCover | earningsPerShare, dividendsPerShare | LPA / DPA | — | não | sim | — | x | sim |
| 70 | CalcDividendsPerShare | dividendsPaid, numberOfShares | Div / ações | — | não | sim | — | R$ | sim — dup. S10 |
| 71 | CalcDividendYield | annualDividendPerShare, pricePerShare | DPA / preço | — | não | sim | — | fr | sim — dup. S9 |
| 72 | CalcEarningsPerShare | netEarnings, numberOfShares | LL / ações | — | não | sim | — | R$ | sim — dup. S11 |
| 73 | CalcPayoutRatio | dividends, earnings | Div / LL | — | não | sim | — | fr | sim |
| 74 | CalcPegRatio | pricePerEarnings, annualEpsGrowth | (P/L) / g | — | não | sim | **pp** | x | sim — **o crescimento precisa vir em pontos %** (ver §2) |
| 75 | CalcPriceSalesRatio | pricePerShare, revenuePerShare | preço / receita por ação | — | não | sim | — | x | sim |
| 76 | CalcEfficiencyRatio | nonInterestExpense, revenue | despesas não financeiras / receita | — | não | sim | — | fr | sim (índice de eficiência bancária) |
| 77 | CalcGrossProfitMargin | grossProfit, revenue | LB / receita | — | não | sim | — | fr | sim |
| 78 | CalcOperatingMargin | operatingIncome, revenue | LO / receita | — | não | sim | — | fr | sim |
| 79 | CalcProfitMargin | netProfit, revenue | LL / receita | — | não | sim | — | fr | sim |
| 80 | CalcReturnOnAssets | netIncome, totalAssets | LL / AT | — | não | sim | — | fr | sim — dup. #37 |
| 81 | CalcReturnOnCapital | ebit, taxRate, investedCapital | EBIT(1−t) / capital investido | — | não | sim | fr | fr | sim (é o ROIC) |
| 82 | CalcReturnOnEquity | netIncome, averageShareholderEquity | LL / PL médio | — | não | sim | — | fr | sim — dup. #38 |
| 83 | CalcReturnOnNetAssets | netIncome, fixedAssets, workingCapital | LL / (AF + CG) | — | não | sim | — | fr | sim |
| 84 | CalcRiskAdjustedReturnOnCapital | expectedReturn, economicCapital | retorno esperado / capital econômico | — | não | sim | — | fr | sim (RAROC, simplificado) |
| 85 | CalcReturnOnInvestment | gain, cost | (G − C) / C | — | não | sim | — | fr | sim — dup. #39 |
| 86 | CalcEbitda | ebit, depreciation, amortization | EBIT + D + A | — | não | sim | — | R$ | sim (LAJIDA; ver norma CVM em §5) |

### 1.4 `GeneralFinanceFormulas` (32)

| # | Método | Parâmetros | Fórmula | dbl | Val | Teste | Taxa | Retorno | BR |
|---|---|---|---|---|---|---|---|---|---|
| 87 | CalcFutureValueOfAnnuity | periodicPayment, ratePerPeriod, numberOfPeriods | PMT · ((1+i)^n − 1)/i | P | não | sim | fr | R$ | sim (Excel `VF`) |
| 88 | CalcFutureValueOfAnnuityWithContinuousCompounding | cashFlow, rate, time | FC · (e^(i·t) − 1)/(e^i − 1) | E | não | sim | fr | R$ | sim (uso raro) |
| 89 | CalcNumberOfPeriodsForFutureValueOfAnnuity | futureValueOfAnnuity, rate, payment | ln(1 + VF·i/PMT) / ln(1+i) | L | não | sim | fr | per | sim (Excel `NPER`) |
| 90 | CalcAnnuityPaymentPresentValue | presentValue, ratePerPeriod, numberOfPeriods | i·VP / (1 − (1+i)^−n) | P | não | sim | fr | R$ | sim — mesma fórmula de #7 e #25 |
| 91 | CalcAnnuityPaymentFutureValue | futureValue, ratePerPeriod, numberOfPeriods | i·VF / ((1+i)^n − 1) | P | não | sim | fr | R$ | sim |
| 92 | CalcNumberOfPeriodsForPresentValueOfAnnuity | presentValueOfAnnuity, rate, payment | ln((1 − VP·i/PMT)^−1) / ln(1+i) | L+P | não | sim | fr | per | sim |
| 93 | CalcPresentValueOfAnnuity | periodicPayment, ratePerPeriod, numberOfPeriods | PMT · (1 − (1+i)^−n)/i | P | não | sim | fr | R$ | sim (Excel `VP`) |
| 94 | CalcAverageCollectionPeriod | receivableTurnover | 365 / giro | — | não | sim | — | dias | adaptar — dup. #17 |
| 95 | CalcPresentValueAnnuityFactor | ratePerPeriod, numberOfPeriods | (1 − (1+i)^−n)/i | P | não | sim | fr | x | sim (FVP, a(n,i)) |
| 96 | CalcPresentValueOfAnnuityDue | periodicPayment, ratePerPeriod, numberOfPeriods | PMT + PMT·(1 − (1+i)^−(n−1))/i | P | não | sim | fr | R$ | sim (série antecipada, "1 + n") |
| 97 | CalcFutureValueOfAnnuityDue | periodicPayment, ratePerPeriod, numberOfPeriods | (1+i) · PMT · ((1+i)^n − 1)/i | P | não | sim | fr | R$ | sim |
| 98 | CalcAnnuityDuePaymentUsingPresentValue | presentValue, ratePerPeriod, numberOfPeriods | VP · i/(1 − (1+i)^−n) · 1/(1+i) | P | não | sim | fr | R$ | sim |
| 99 | CalcAnnuityDuePaymentUsingFutureValue | futureValue, ratePerPeriod, numberOfPeriods | VF · i/((1+i)^n − 1) · 1/(1+i) | P | não | sim | fr | R$ | sim |
| 100 | CalcDoublingTime | rateOfReturn | ln 2 / ln(1+i) | L | não | sim | fr | per | sim |
| 101 | CalcDoublingTimeWithContinuousCompounding | rate | ln 2 / i | L | não | sim | fr | per | sim |
| 102 | CalcDoublingTimeForSimpleInterest | rate | 1 / i | — | não | sim | fr | per | sim |
| 103 | CalcFutureValue | initialCashFlow, rateOfReturn, numberOfPeriods | VP · (1+i)^n | P | não | sim | fr | R$ | sim |
| 104 | CalcFutureValueWithContinuousCompounding | presentValue, rate, time | VP · e^(i·t) | E | não | sim | fr | R$ | sim — dup. #4 |
| 105 | CalcFutureValueFactor | ratePerPeriod, numberOfPeriods | (1+i)^n | P | não | sim | fr | x | sim |
| 106 | CalcFutureValueOfGrowingAnnuity | firstPayment, ratePerPeriod, growthRate, numberOfPeriods | P·((1+i)^n − (1+g)^n)/(i − g) | P | não | sim | fr | R$ | sim |
| 107 | CalcGrowingAnnuityPaymentFromPresentValue | presentValue, ratePerPeriod, growthRate, numberOfPeriods | VP · (i − g)/(1 − ((1+g)/(1+i))^n) | P | não | sim | fr | R$ | sim |
| 108 | CalcGrowingAnnuityPaymentFromFutureValue | futureValue, ratePerPeriod, growthRate, numberOfPeriods | VF · (i − g)/((1+i)^n − (1+g)^n) | P | não | sim | fr | R$ | sim |
| 109 | CalcPresentValueOfGrowingAnnuity | firstPayment, ratePerPeriod, growthRate, numberOfPeriods | P/(i − g) · (1 − ((1+g)/(1+i))^n) | P | não | sim | fr | R$ | sim |
| 110 | CalcPresentValueOfGrowingPerpetuity | dividendOrCouponAtFirstPeriod, discountRate, growthRate | D₁ / (i − g) | — | não | sim | fr | R$ | sim |
| 111 | CalcNumberOfPeriodsForPresentValueToReachFutureValue | futureValue, presentValue, ratePerPeriod | ln(VF/VP) / ln(1+i) | L | não | sim | fr | per | sim (**ordem VF, VP**) |
| 112 | CalcPresentValueOfPerpetuity | dividendOrCouponPerPeriod, discountRate | D / i | — | não | sim | fr | R$ | sim |
| 113 | CalcPresentValue | cashFlowAfterFirstPeriod, rateOfReturn, numberOfPeriods | VF / (1+i)^n — o nome do parâmetro engana: é o fluxo no período n | P | não | sim | fr | R$ | sim |
| 114 | CalculatePresentValueWithContinuousCompounding | cashFlow, rate, time | FC / e^(i·t) — **prefixo `Calculate`**, o único fora do padrão `Calc` | E | não | sim | fr | R$ | sim |
| 115 | CalcPresentValueFactor | rateOfReturn, numberOfPeriods | 1 / (1+i)^n | P | não | sim | fr | x | sim |
| 116 | CalcRuleOf72 | rate | 72 / (i·100) | — | não | sim | fr | per | sim (ver §2, item 7) |
| 117 | CalcRateRequiredToDoubleByRuleOf72 | lengthOfTime | (72 / n) / 100 | — | não | sim | — | fr | sim |
| 118 | CalcWeightedAverage | `ICollection<KeyValuePair<decimal,decimal>>` | Σ chave·valor — **não divide por Σ pesos** | — | não | sim | — | x | sim, depois de corrigir (ver §2, item 6) |

> Numeração só para referência cruzada neste documento: #1–#118 nas quatro primeiras classes,
> S1–S37 em `StocksBondsFormulas` e M1–M2 em `FinancialMarketsFormulas`.

### 1.5 `StocksBondsFormulas` (37)

| # | Método | Parâmetros | Fórmula | dbl | Val | Teste | Taxa | Retorno | BR |
|---|---|---|---|---|---|---|---|---|---|
| S1 | CalcBidAskSpread | bid, ask | ask − bid | — | não | sim | — | R$ | sim |
| S2 | CalcBondEquivalentYield | faceValue, bondPrice, daysToMaturity | ((F − P)/P) · (365/d) | — | não | sim | — | fr | adaptar (base 365 fixa; renda fixa no Brasil usa 252 d.u.) |
| S3 | CalcBookValuePerShare | totalCommonStockholdersEquity, numberOfCommonShares | PL / ações | — | não | sim | — | R$ | sim (VPA) |
| S4 | CalcCapitalAssetPricingModel | riskFreeRate, beta, returnOnTheMarket | Rf + β·(Rm − Rf) | — | não | sim | ind | fr | sim |
| S5 | CalcCapitalGainsYield | initialStockPrice, endingStockPrice | (P₁ − P₀)/P₀ | — | não | sim | — | fr | sim |
| S6 | CalcCurrentYield | annualCoupons, currentBondPrice | cupons / preço | — | não | sim | — | fr | sim |
| S7 | CalcDilutedEarningsPerShare | netIncome, averageShares, otherConvertibleInstruments | LL / (ações + conversíveis) | — | não | sim | — | R$ | adaptar (simplificado: não deduz dividendos preferenciais nem soma de volta os juros dos conversíveis; ver CPC 41) |
| S8 | CalcDividendPayoutRatio | dividends, netIncome | Div / LL | — | não | sim | — | fr | sim — dup. #73 |
| S9 | CalcDividendYield | dividendsForThePeriod, initialPriceForThePeriod | Div / P₀ | — | não | sim | — | fr | sim — dup. #71 |
| S10 | CalcDividendsPerShare | dividends, numberOfShares | Div / ações | — | não | sim | — | R$ | sim — dup. #70 |
| S11 | CalcEarningsPerShare | netIncome, weightedAverageOutstandingShares | LL / média ponderada de ações | — | não | sim | — | R$ | sim — dup. #72 |
| S12 | CalcEquityMultiplier | totalAssets, stockholdersEquity | AT / PL | — | não | sim | — | x | sim |
| S13 | CalcEquityMultiplier | equityRatio | 1 / (PL/AT) | — | não | sim | — | x | sim (overload) |
| S14 | CalcEstimatedEarnings | forecastedSales, forecastedExpenses | V − D | — | não | sim | — | R$ | sim |
| S15 | CalcEstimatedEarningsWithProfitMargin | projectedSales, projectedNetProfitMargin | V · margem | — | não | sim | fr | R$ | sim |
| S16 | CalcGeometricMeanReturn | `ICollection` ratesOfReturn | (Π(1+rₖ))^(1/n) − 1; **coleção vazia → 0** | P | não | sim | fr | fr | sim |
| S17 | CalcHoldingPeriodReturn | `ICollection` percentagePeriodReturns | Π(1+rₖ) − 1 | — | não | sim | fr | fr | sim |
| S18 | CalcHoldingPeriodReturn | periodicRate, numberOfPeriods | (1+i)^n − 1 | P | não | sim | fr | fr | sim (= taxa equivalente para n períodos) |
| S19 | CalcHoldingPeriodReturn | earnings, assetAppreciation, initialInvestment | (rendimentos + valorização)/I | — | não | sim | — | fr | sim |
| S20 | CalcNetAssetValue | fundAssets, fundLiabilities, outstandingShares | (A − P)/cotas | — | não | sim | — | R$ | sim (valor da cota) |
| S21 | CalcPreferredStockValue | dividend, discountRate | D / i | — | não | sim | fr | R$ | adaptar (ações PN brasileiras não pagam dividendo fixo) |
| S22 | CalcRateOfReturn | dividend, price | D / P | — | não | sim | — | fr | sim — é o dividend yield com outro nome |
| S23 | CalcPriceToBookValueRatio | marketPricePerShare, bookValuePerShare | P / VPA | — | não | sim | — | x | sim (P/VPA) |
| S24 | CalcPriceToEarningsRatio | pricePerShare, earningsPerShare | P / LPA | — | não | sim | — | x | sim (P/L) |
| S25 | CalcPriceToSalesRatio | pricePerShare, salesPerShare | P / receita por ação | — | não | sim | — | x | sim — dup. #75 |
| S26 | CalcRiskPremium | assetOrInvestmentReturn, riskFreeReturn | R − Rf | — | não | sim | ind | fr | sim |
| S27 | CalcStockPresentValueWithConstantGrowth | estimatedDividendsForNextPeriod, requiredRateOfReturn, growthRate | D₁ / (k − g) | — | não | sim | fr | R$ | sim (Gordon) — dup. #110 |
| S28 | CalcGrowthRate | retentionRate, returnOnEquity | b · ROE | — | não | sim | — | fr | sim |
| S29 | CalcRequiredRateOfReturn | dividendYield, growthRate | DY + g | — | não | sim | ind | fr | sim |
| S30 | CalcStockPresentValueWithZeroGrowth | dividendsPerPeriod, requiredRateOfReturn | D / k | — | não | sim | fr | R$ | sim — dup. #112, S21 |
| S31 | CalcTaxEquivalentYield | taxFreeYield, taxRate | r / (1 − t) | — | não | sim | fr | fr | sim (LCI/LCA × CDB) |
| S32 | CalcTotalStockReturnPercentage | initialStockPrice, endingStockPrice, dividends | ((P₁ − P₀) + D)/P₀ | — | não | sim | — | fr | sim |
| S33 | CalcTotalStockReturnCash | initialStockPrice, endingStockPrice, dividends | (P₁ − P₀) + D | — | não | sim | — | R$ | sim |
| S34 | CalcTotalStockReturnFromYields | dividendYield, capitalGainsYield | DY + GC | — | não | sim | ind | fr | sim |
| S35 | CalcApproxYieldToMaturity | couponOrInterestPayment, faceValue, price, yearsToMaturity | (C + (F − P)/n) / ((F + P)/2) | — | não | sim | — | fr | sim (aproximação) |
| S36 | CalcZeroCouponBondValue | faceValue, rateOrYield, timeToMaturity | F / (1+i)^t | P | não | sim | fr | R$ | sim — base da LTN com t = du/252 |
| S37 | CalcZeroCouponBondYield | faceValue, presentValue, timeToMaturity | (F/P)^(1/t) − 1 | P | não | sim | — | fr | sim |

### 1.6 `FinancialMarketsFormulas` (2)

| # | Método | Parâmetros | Fórmula | dbl | Val | Teste | Taxa | Retorno | BR |
|---|---|---|---|---|---|---|---|---|---|
| M1 | CalcRateOfInflation | initialConsumerPriceIndex, endingConsumerPriceIndex | (I₁ − I₀)/I₀ | — | não | sim | — | fr | sim (variação do IPCA/IGP-M entre números-índice) |
| M2 | CalcRealRateOfReturn | nominalRate, inflationRate | (1+i)/(1+π) − 1 | — | não | sim | fr | fr | sim (Fisher) |

**Totais:** 14 + 25 + 47 + 32 + 37 + 2 = **157**. **39 métodos** passam por `double`, com 51
chamadas `Math.*` em 42 linhas. As "42 ocorrências" do prompt são linhas, não chamadas.

---

## 2. Verificação das fórmulas e dos "problemas já identificados"

### 2.1 Referências usadas

- **Matemática financeira:** Assaf Neto, *Matemática Financeira e suas Aplicações*, e a
  documentação das funções `VP`, `VF`, `PGTO`, `NPER`, `VPL` e `EFETIVA` do Excel pt-BR.
- **Análise de balanços:** Assaf Neto, *Estrutura e Análise de Balanços*; Matarazzo, *Análise
  Financeira de Balanços*.
- **Ações e renda fixa:** Damodaran, *Investment Valuation*; CFA Institute, *Fixed Income*
  (fórmula aproximada de YTM, BEY).
- **HP-12C:** convenção de fluxo de caixa com CF0 e sinais.

`A CONFIRMAR`: as edições exatas das obras. Não consultei os livros nesta sessão; as fórmulas
acima são as canônicas e amplamente reproduzidas. Para cada valor esperado novo, a Fase 6 vai
registrar a fonte verificável, como a planilha Excel ou a Calculadora do Cidadão.

### 2.2 Divergências e ressalvas por fórmula

| Método | Situação | Exemplo numérico 🔬 | Proposta |
|---|---|---|---|
| `CalcInventoryConversionRatio` (#44) | **Sem referência.** "(vendas/2)/CMV" não corresponde a nenhum indicador que eu conheça. Parece uma confusão com estoque médio = (EI + EF)/2. | (500, 200) → 1,25. Um giro de estoque pela definição usual (CMV/estoque médio) não recebe esses dois argumentos. | **Removido** na Fase 3 (decisão §8.5), sem wrapper. |
| `CalcWeightedAverage` (#118) | Σ chave·valor sem dividir por Σ pesos. Não documenta qual lado do `KeyValuePair` é o peso. O teste usa pesos que somam 1. | Valores (0,06; 0,05; 0,02) e pesos (2; 2; 4): devolve **0,30**; a média ponderada correta é **0,0375** (8× menor). | API nova `MediaPonderada(valores, pesos)` normalizada. O wrapper antigo mantém o comportamento antigo. |
| `CalcPegRatio` (#74) | A convenção de mercado divide o P/L pelo crescimento **em pontos %** (15% → 15). Com fração, o resultado sai 100× maior. É a única função da biblioteca que espera pp. | P/L 15, crescimento 10%: `(15; 0,10)` → **150**; `(15; 10)` → **1,5** (valor usual). | API nova recebe fração e multiplica por 100 internamente, documentado. |
| `CalcRuleOf72` (#116) | O XML doc diz "Rate Expressed as a Whole Number", mas o código espera **fração** e multiplica por 100. | `(0,04)` → 18 ✅; `(4)` → 0,18 ❌. Quem segue a doc erra 100×. | Manter a entrada em fração, que é a convenção uniforme; corrigir a doc. |
| `CalcDiscountedPaybackPeriod` (#24) | Correta, mas só para fluxo constante. Se I·i ≥ FC, o projeto nunca se paga; o `double` vira NaN/∞ e o cast lança `OverflowException`. | (4000; 0,04; 1000) → 4,4454 ✅ (= `NPER(4%;1000;-4000)`). (4000; 0,04; 160) → `OverflowException`. | Validar e lançar exceção clara ("o fluxo não cobre os juros"). Na Fase 4, criar `PaybackDescontado(fluxos)` para fluxos irregulares. |
| Todas as de série uniforme (#2, 6, 7, 8, 25, 87, 89–93, 95–99) | **Taxa zero lança `DivideByZeroException`.** O Excel usa o limite: `PGTO(0;10;1000) = −100`. | `CalcLoanPayment(1000; 0; 10)` → `DivideByZeroException`; o Excel dá 100. | Tratar i = 0 com a fórmula-limite (VP/n, PMT·n etc.). **Muda o resultado** de exceção para valor; teste e fonte na Fase 3. |
| `CalcOperatingCashFlowRatio` (#67) | Variante: divide por dívida total. A definição mais comum divide pelo passivo circulante. | — | Manter, com nome explícito (`FluxoCaixaOperacionalSobreDivida`) e doc. |
| `CalcDilutedEarningsPerShare` (S7), `CalcEarningsPerShare` (#72, S11) | Simplificadas: não deduzem dividendos preferenciais (CPC 41). | — | Documentar; parâmetro opcional `dividendosPreferenciais = 0`. |
| `CalcSalesRevenue` (#56) | Não deduz os tributos sobre vendas, que integram as deduções no Brasil (Lei 6.404/1976, art. 187, I). | — | Parâmetro opcional `tributosSobreVendas = 0`. |
| `CalcReturnOnInvestment` (#39, #85) | A fórmula está certa, mas o parâmetro `earnings` sugere lucro e na verdade é o **valor obtido**. Quem passa o lucro recebe ROI errado. | ROI com lucro 100 sobre investimento 1000: `(100; 1000)` → **−0,9**; o esperado era 0,1. | Renomear para `valorObtido`. |
| `CalcPresentValue` (#113) | O parâmetro `cashFlowAfterFirstPeriod` é o fluxo no período n. | — | Renomear para `valorFuturo`. |
| `CalcEquivalentAnnualAnnuity` (#25) | O XML doc cita um parâmetro "Equivalent Annuity Cash Flow" que não existe. | — | Corrigir a doc. |
| `CalcCompoundInterest` (#3) × `CalcContinuousCompounding` (#4) | Nomes paralelos com contratos diferentes: o primeiro devolve **juros**, o segundo o **montante**. | (1000; 0,07; 10): 967,15 × 2.013,75. | Nomes explícitos: `JurosCompostos` × `ValorFuturoCapitalizacaoContinua`. |
| `CalcGeometricMeanReturn` (S16) | Coleção vazia devolve 0 silenciosamente. Retornos ≤ −100% dão raiz de negativo → NaN → `OverflowException`. | `{−0,5; −0,9; 0,2; −2}` → `OverflowException`. | Vazio → `ArgumentException`. rₖ ≤ −1 → `ArgumentOutOfRangeException`. |
| `CalcHoldingPeriodReturn(ICollection)` (S17) | O `if (count > 0)` é inócuo: com coleção vazia o produto é 1, e 1 − 1 = 0. | — | Remover e validar. |

**Conferência dos valores esperados dos testes originais** 🔬. Recalculei por uma via independente
os casos não triviais: VPL (45.714,99 — idêntico ao exato até a 23ª casa), APY (0,0407415), payback
descontado (4,445), FV de anuidade contínua (3.012,84), VP antecipado (2.108,83) e YTM aproximado
(0,1125). **Todos conferem.** Os demais são aritmética de uma linha e foram conferidos por
inspeção. Vários testes usam entradas sem sentido econômico, como margem líquida de 400% em
`CalcNetProfitMargin(1000000, 250000)` e P/L 1,25 com lucro por ação 400. Isso não é erro, mas os
casos não servem como exemplo de uso.

### 2.3 Itens 1–9 do prompt: confirmação ou refutação

| Item | Veredito | Evidência 🔬 |
|---|---|---|
| **1. Precisão falsa com `decimal`** | **Confirmado, com ressalva de magnitude.** A conversão `(decimal)double` preserva no máximo **15 dígitos significativos**, então o resultado nunca é mais preciso que isso, embora o tipo exiba 28 dígitos. Nos valores do dia a dia o erro fica abaixo de R$ 0,01; ele aparece em montantes grandes e prazos longos. NaN/∞ → `OverflowException` com a mensagem genérica "Value was either too large or too small for a Decimal": confirmado. | `(decimal)Math.Pow(1.01, 12)` = 1,12682503013197 × exato 1,126825030131969720661201. `CalcFutureValue(1e9; 1%; 360)` = 35.949.641.327,**685** × exato 35.949.641.327,**684**92… → erro de **R$ 0,00008** (corrigido na Fase 3: esta análise tinha registrado ,685920 e R$ 0,08 por engano; ver `docs/mudancas-de-resultado.md`). Os "gêmeos" #6 e #8 diferem em 2,5·10⁻¹¹ só pela posição do cast. Overflow: `CalcFutureValue(1; 0,5; 200)`, `CalcDoublingTime(−1)`, `CalcFutureValue(100; −1,5; 0,5)`. |
| **2. Sem validação de entrada** | **Confirmado, e pior que o descrito:** além das exceções genéricas, há **resultados errados em silêncio.** | Divisor zero → `DivideByZeroException` (`CalcCurrentRatio(1; 0)`). Coleção nula → `NullReferenceException`. Silenciosos: taxa −150% com n = 2 dá **25,00** (`CalcFutureValue(100; −1,5; 2)`); n negativo dá parcela **negativa** (`CalcLoanPayment(1000; 1%; −10)` = −95,58); g > r na perpetuidade dá **valor presente negativo** (−500). |
| **3. Coleções não genéricas** | **Confirmado.** | `CalcNetPresentValue(…, new int[]{50, 60}, …)` → `InvalidCastException: Unable to cast 'System.Int32' to 'System.Decimal'`. O mesmo acontece com `double[]`. Com `object[]` misto, falha no elemento inválido. `List<decimal>` funciona, mas com boxing por elemento. |
| **4. Nomes duplicados** | **Confirmado: 13 nomes.** Encontrei **17 grupos adicionais de duplicados semânticos** com nomes diferentes (§3.2). O caso `CalcQuickRatio` está correto: as duas versões dão o mesmo número quando `quickAssets = AC − Estoques`. | `CalcLoanPayment`, `CalcAnnuityPaymentPresentValue` e `CalcEquivalentAnnualAnnuity` devolvem 123,29094433013656314288504269, bit a bit iguais. |
| **5. 365 fixo** | **Confirmado e ampliado:** são **8 métodos**, não 2. | #17, #20, #41, #43, #46, #47, #94, S2. |
| **6. `CalcWeightedAverage`** | **Confirmado.** O teste passa só porque os pesos somam 1. A função também não diz se o peso é a `Key` ou o `Value`; o produto comuta, então isso só importa depois da normalização. | Pesos 2/2/4 → 0,30 em vez de 0,0375. |
| **7. Convenção de taxa** | **Refutado em parte.** `CalcRuleOf72` **é coerente** com a convenção de fração (recebe 0,04 e converte para 4 para aplicar a regra); o erro está no XML doc. A inconsistência real é `CalcPegRatio`, que exige pontos %. As fórmulas lineares (CAPM, prêmio de risco, juros simples) aceitam qualquer unidade, desde que todos os argumentos usem a mesma; o teste do CAPM usa `(1; 1,5; 5)` em pontos %. | Ver §2.2. |
| **8. Funções ausentes** | **Confirmado.** Não há TIR, TIRM, XVPL/XTIR, tabelas Price/SAC/SACRE, dias úteis, taxa equivalente genérica, desconto comercial/racional nem payback para fluxo irregular. | — |
| **9. Pacote** | **Confirmado.** O `.csproj` não define `PackageId`, então vale o `AssemblyName` `FinancialFormulas`, que existe no nuget.org (HTTP 200). Os IDs `FormulasFinanceiras` e `Athia.FormulasFinanceiras` **estão livres** (HTTP 404, consulta de 25/09/2026). `GeneratePackageOnBuild = true` gera `.nupkg` a cada build, o que vale remover. | — |

**Achados adicionais, fora da lista do prompt:**

- **A1 — Taxa zero** não é suportada em 15+ métodos de série uniforme (§2.2). É a divergência mais
  relevante frente ao Excel e à HP-12C.
- **A2 — Sinais:** o Excel e a HP-12C usam convenção de fluxo com sinal (VP positivo → PGTO
  negativo). A biblioteca usa tudo positivo. Isso é aceitável, mas precisa ser documentado em
  `convencoes.md` para quem compara com planilha.
- **A3 — Determinismo entre SOs:** `Math.Pow` pode diferir no último ulp entre Windows e Linux. O
  golden master da Fase 2 é gerado no Windows e o CI roda em `ubuntu-latest`, então os métodos da
  via `double` devem ser comparados com **tolerância relativa de 1·10⁻¹²**, não por igualdade exata.
- **A4 — `GeneratePackageOnBuild`** e `PackageLicenseUrl`/`PackageIconUrl` estão obsoletos no NuGet
  moderno.

---

## 3. Duplicados

### 3.1 Os 13 nomes repetidos

| Nome | Versões | Implementações iguais? | Proposta |
|---|---|---|---|
| `CalcAverageCollectionPeriod` | Corporate(giro), GeneralFinance(giro), Financial(CR, vendas) | As duas "por giro" são idênticas; a de CR/vendas é outra forma do mesmo indicador (PMR). | **Manter:** `PrazoMedioRecebimento(contasReceber, receitaVendas, base)` e `PrazoMedioRecebimentoPorGiro(giro, base)`. **Obsolete:** as 3 originais. |
| `CalcCurrentRatio` | Corporate, Financial | Idênticas | `IndiceLiquidezCorrente`; as duas originais viram obsolete. |
| `CalcDebtRatio` | Corporate, Financial | Idênticas | `EndividamentoGeral`. |
| `CalcDividendYield` | Financial(DPA anual, preço), StocksBonds(div. período, preço inicial) | Mesma fórmula; muda só a semântica do período | `DividendYield(dividendosPorAcao, preco)`, com doc "use os dividendos dos últimos 12 meses". |
| `CalcDividendsPerShare` | Financial, StocksBonds | Idênticas | `DividendoPorAcao`. |
| `CalcEarningsPerShare` | Financial(nº ações), StocksBonds(média ponderada) | Mesma fórmula | `LPA(lucroLiquido, mediaPonderadaAcoes)`, como pede o CPC 41. |
| `CalcEquityMultiplier` | (AT, PL) e (PL/AT) | Equivalentes | `MultiplicadorAlavancagem(ativoTotal, patrimonioLiquido)`. A versão de 1 argumento vira obsolete sem substituto (é 1/x). |
| `CalcHoldingPeriodReturn` | (coleção), (taxa, n), (rendimentos, valorização, investimento) | **3 conceitos diferentes** sob 1 nome | `RetornoAcumulado(retornos)`; (taxa, n) → `TaxaEquivalente(taxa, 1, n)`; o 3º → `RetornoPeriodo(rendimentos, valorizacao, investimentoInicial)`. |
| `CalcQuickRatio` | Corporate(ativos rápidos, PC), Financial(AC, Estoques, PC) | Mesmo indicador em formas diferentes | **Manter a Financial**, que é a definição brasileira: `IndiceLiquidezSeca(ativoCirculante, estoques, passivoCirculante)`. A Corporate vira obsolete. |
| `CalcReceivablesTurnoverRatio` | Corporate, Financial | Idênticas | `GiroContasReceber`. |
| `CalcReturnOnAssets` | AT médio × AT | Idênticas | `ROA(lucroLiquido, ativoTotal)`, com doc sobre usar o ativo médio. |
| `CalcReturnOnEquity` | Corporate, Financial | Idênticas | `ROE`. |
| `CalcReturnOnInvestment` | (earnings, I), (gain, cost) | Idênticas | `ROI(valorObtido, custoInvestimento)`. |

### 3.2 Duplicados semânticos (nomes diferentes, mesma fórmula) — não listados no prompt

| Grupo | Métodos | Proposta |
|---|---|---|
| Parcela de série uniforme | `CalcLoanPayment`, `CalcAnnuityPaymentPresentValue`, `CalcEquivalentAnnualAnnuity` | Um núcleo interno único. Públicos: `MatematicaFinanceira.PagamentoPorValorPresente` (Excel `PGTO`), `Bancario.ParcelaPrice` (mesmo núcleo, nome de domínio) e `AnaliseInvestimentos.ValorAnualUniformeEquivalente` (conceito distinto: recebe VPL). |
| Saldo devedor | `CalcBalloonBalanceOfLoan`, `CalcRemainingBalanceOnLoan` | `Bancario.SaldoDevedor`. |
| Montante contínuo | `CalcContinuousCompounding`, `CalcFutureValueWithContinuousCompounding` | `ValorFuturoCapitalizacaoContinua`. |
| Participação de capital de terceiros | `CalcDebtToEquityRatio`, `CalcDebtEquityRatio` | `ParticipacaoCapitalTerceiros`. |
| Giro do ativo | `CalcAssetTurnoverRatio`, `CalcAssetTurnover` | `GiroAtivo`. |
| Giro de estoque | `CalcInventoryTurnoverRatio`, `CalcInventoryTurnover` | `GiroEstoque(cmvOuReceita, estoqueMedio)`. |
| PME por giro | `CalcDaysInInventory`, `CalcInventoryConversionPeriod` | `PrazoMedioEstocagemPorGiro`. |
| PMR | `CalcAverageCollectionPeriod(CR, V)`, `CalcReceivablesConversionPeriod` | `PrazoMedioRecebimento`. |
| ICSD | `CalcDebtCoverageRatio`, `CalcDebtServiceCoverageRatio` | `IndiceCoberturaServicoDivida`. |
| P/Receita | `CalcPriceSalesRatio`, `CalcPriceToSalesRatio` | `PrecoSobreReceita`. |
| Payout | `CalcPayoutRatio`, `CalcDividendPayoutRatio` | `Payout`. |
| Margem líquida | `CalcNetProfitMargin`, `CalcProfitMargin` | `MargemLiquida`. |
| Perpetuidade | `CalcPresentValueOfPerpetuity`, `CalcPreferredStockValue`, `CalcStockPresentValueWithZeroGrowth` | `ValorPresentePerpetuidade`. |
| Perpetuidade crescente / Gordon | `CalcPresentValueOfGrowingPerpetuity`, `CalcStockPresentValueWithConstantGrowth` | `ValorPresentePerpetuidadeCrescente`, com `Acoes.ModeloGordon` como alias de domínio. |
| Dividend yield | `CalcRateOfReturn` (S22) = `CalcDividendYield` | `CalcRateOfReturn` vira obsolete e aponta para `DividendYield`. |
| Taxa acumulada | `CalcHoldingPeriodReturn(taxa, n)` = `CalcFutureValueFactor − 1` = `CalcCompoundInterest(1, i, n)` | `TaxaEquivalente`. |
| Variação percentual | `CalcCapitalGainsYield`, `CalcRateOfInflation` (mesma forma (b−a)/a) | Manter os dois nomes de domínio sobre um núcleo `VariacaoPercentual`. |

**Regra geral proposta:** cada fórmula tem **um** núcleo interno. Um alias público de domínio só
existe quando o público muda (por exemplo, `ParcelaPrice` para o crédito e `PagamentoPorValorPresente`
para quem vem do Excel). Todo nome antigo vira wrapper `[Obsolete("Use X")]` no namespace de
compatibilidade (Fase 5), **preservando o comportamento antigo**, inclusive a média ponderada não
normalizada.

---

## 4. Mapa de convenções

O mapa por método está nas colunas **Taxa** e **Retorno** do inventário (§1). Resumo:

| Convenção | Situação atual | Proposta |
|---|---|---|
| Formato de taxa | **Fração** em todas as funções não lineares. Exceção: `CalcPegRatio` (pp). As lineares aceitam qualquer unidade. | Fração em toda a API, documentada em cada `<param>`. PEG converte internamente. |
| Base de dias | 365 fixo em 8 métodos; `CalcBondEquivalentYield` também. | `enum BaseDias { Corridos360, Corridos365, Uteis252 }` como parâmetro opcional, com **default `Corridos365`** para preservar o resultado. |
| Período da taxa × prazo | Não documentado; o chamador precisa casar "taxa por período" com "número de períodos". | Documentar e oferecer `TaxaEquivalente` para converter. |
| Retorno "%" | Toda função de índice devolve **fração** (0,25 = 25%); nenhuma devolve ×100. | Manter fração; formatação pt-BR com `P2` fica na camada de apresentação (Guia de Uso). |
| Sinal | Tudo positivo; não segue a convenção de fluxo do Excel. | Manter e documentar (achado A2). |
| Arredondamento | Nenhum: devolve o `decimal` cru. Os testes arredondam com `AwayFromZero`. | Não arredondar dentro das fórmulas. Os helpers `ArredondarMoeda` (2 casas, `AwayFromZero`) e as tabelas Price/SAC arredondam por parcela, `A CONFIRMAR` a convenção bancária. |
| Precisão | 15 dígitos significativos na via `double` (39 métodos); exato na via `decimal` pura. | `MatematicaDecimal.Potencia` exata para expoente inteiro (Fase 3). |

---

## 5. Lacunas para o Brasil

Tudo abaixo é **novo** (Fase 4). A coluna "Base normativa" cita a norma que conheço. **Nenhuma
alíquota, prazo ou teto será codificado sem confirmar o texto vigente**; os itens `A CONFIRMAR`
ficam listados em `docs/parametros-regulatorios.md`.

| Área | Função | Base normativa / referência | Status |
|---|---|---|---|
| Mat. financeira | TIR (Newton-Raphson + bisseção), TIRM, XVPL/XTIR | Excel `TIR`, `MTIR`, `XVPL`, `XTIR` | Sem regra legal |
| Mat. financeira | Taxa equivalente, nominal ↔ efetiva, taxa over (×30, base 252) | Assaf Neto; convenção de mercado | Sem regra legal |
| Mat. financeira | Desconto comercial × racional, simples e composto | Assaf Neto | Sem regra legal |
| Crédito | Tabelas Price, SAC, SACRE (parcela, juros, amortização, saldo) | SACRE: **não confirmado**, sem fonte oficial da fórmula nem do recálculo (convenção por parâmetro) | Arredondamento por parcela: **convenção**, sem norma geral (política por parâmetro) |
| Crédito | CET | Res. CMN 3.517/2007 **revogada** pela Res. CMN 4.881/2020, arts. 3º, 4º e 11 (**confirmado na fonte primária em 30/09/2026**) | Confirmado; base de 365 dias e arts. 5º e 6º a ler |
| Crédito | IOF crédito PF/PJ (diário + adicional, teto de dias) | Decreto 6.306/2007 (RIOF), art. 7º. **Valores do Decreto 12.499/2025 lidos no Planalto em 30/09/2026** (PF/PJ 0,0082%, Simples/MEI 0,00274%, adicional 0,38%); **`A CONFIRMAR` a situação no STF** (ADC 96, DL 176/2025) | Pesquisado; tabela por vigência, sem alíquota fixa no código |
| Crédito | Atraso de boleto: multa + mora pro rata die + correção | Multa de 2% nas relações de consumo: CDC, art. 52, §1º. Mora: CC, art. 406, **alterado pela Lei 14.905/2024 (Selic − IPCA como taxa legal)**. `A CONFIRMAR` a aplicação a boletos entre empresas. | `A CONFIRMAR`; percentuais sempre como parâmetro |
| Crédito | Antecipação de recebíveis / desconto de duplicatas | Desconto comercial + IOF (ver acima) | Depende do IOF |
| Investimentos | Calendário de dias úteis | Feriados nacionais: Lei 662/1949, Lei 6.802/1980 (12/out), **Lei 14.759/2023 (20/nov, nacional desde 2024)**. Carnaval e Corpus Christi não são feriados nacionais em lei, mas não são dias úteis no calendário ANBIMA/B3. | Lista ANBIMA 2025–2029 confirmada em 30/09/2026; `A CONFIRMAR` 2030 (Carnaval); feriados extras injetáveis |
| Investimentos | % do CDI / Selic por fator diário | Metodologia B3 do DI: fator diário (1 + CDI)^(1/252), com truncamento em casas específicas (8 e 16) | Confirmado em 15/10/2026 no caderno da B3, item 6.1 (ver `parametros-regulatorios.md`, item 6) |
| Investimentos | PU e taxa de LTN, NTN-F, LFT, NTN-B | Metodologia de cálculo do Tesouro Nacional (Tesouro Direto) | Confirmado em 15/10/2026 na Tabela 3 da STN (ver `parametros-regulatorios.md`, item 5) |
| Investimentos | IR regressivo em renda fixa (22,5 / 20 / 17,5 / 15%) | Lei 11.033/2004, art. 1º; IN RFB 1.585/2015, art. 46; RIR, arts. 790 e 793 | **Confirmado em 30/09/2026** (Lei 11.033 compilada; MP 1.303/2025 com vigência encerrada). Base líquida do IOF e contagem de dias pelo CTN, art. 210, em 15/10/2026 (ver `parametros-regulatorios.md`, item 3) |
| Investimentos | IOF regressivo < 30 dias | Decreto 6.306/2007, art. 32 e anexo (tabela regressiva) | Confirmado em 15/10/2026 no texto compilado (ver `parametros-regulatorios.md`, item 10) |
| Investimentos | Correção por índice (IPCA, IGP-M, INPC) | Série informada pelo chamador; pro rata `A CONFIRMAR` por contrato | Sem alíquota |
| Investimentos | Comparador CDB × LCI/LCA | Isenção de PF: Lei 11.033/2004, art. 3º. **Confirmado em 30/09/2026** (art. 3º; a MP 1.303/2025 não tem eficácia) | Reaproveita `CalcTaxEquivalentYield` |
| Contábil | Depreciação linear pela tabela RFB; soma dos dígitos dos anos | IN RFB 1.700/2017, Anexo III; CPC 27 (métodos, item 62 `A CONFIRMAR`) | Taxas da tabela `A CONFIRMAR` |
| Contábil | Ponto de equilíbrio contábil, econômico e financeiro | Livro-texto (custos) | Sem regra legal |
| Contábil | NCG, ciclo operacional e financeiro (PMR, PME, PMP) | Modelo Fleuriet; reaproveita `CalcCashConversionCycle` | Sem regra legal |
| Contábil | Análise vertical/horizontal, GAO, GAF | Livro-texto | Sem regra legal |
| Contábil | EBITDA/LAJIDA "CVM" | ICVM 527/2012, **revogada pela Res. CVM 156/2022 (art. 10), confirmado em 15/10/2026**: resultado líquido + tributos sobre o lucro + despesas financeiras líquidas + depreciações, amortizações e exaustões (art. 3º, I). A Res. CVM 237/2025 revoga a 156 em 01/01/2027 (CPC 51) | Só documentação |
| Contábil | Receita líquida com tributos sobre vendas | Lei 6.404/1976, art. 187, I (sem alteração); **reforma tributária (EC 132/2023, LC 214/2025): cronograma do IBS, da CBS e do IS confirmado em 15/10/2026** (ADCT, arts. 125 a 129; LC 214, art. 12). Apresentação do IBS e da CBS na DRE (dedução ou fora da receita bruta) sem norma: não confirmada | Tributos como parâmetro, nunca alíquota fixa |

---

## 6. Proposta de nomenclatura pt-BR

### 6.1 Pacote e namespace — **decidido: opção A**

| Opção | PackageId | Namespace raiz | Prós | Contras |
|---|---|---|---|---|
| A | `FormulasFinanceiras` | `FormulasFinanceiras` | Curto, neutro, bom para open source | Nome genérico; qualquer pessoa pode registrar um parecido |
| B | `Athia.FormulasFinanceiras` | `Athia.FormulasFinanceiras` | Prefixo reservável no nuget.org (ID prefix reservation); deixa clara a mantenedora | Amarra o pacote à empresa |

Os dois IDs estão livres. Namespace de compatibilidade proposto: `<raiz>.Compatibilidade`, com os
wrappers `[Obsolete]` de nomes em inglês e as classes antigas.

### 6.2 Classes (reorganização)

| Nova classe | Conteúdo | Origem |
|---|---|---|
| `MatematicaFinanceira` | Juros simples/compostos, VP/VF, fatores, séries uniformes, antecipadas e crescentes, perpetuidades, NPER, duplicação, regra de 72, taxa efetiva/equivalente, médias | GeneralFinance (quase toda) + Banking (juros) + StocksBonds (médias/retorno acumulado) |
| `Bancario` | Parcela Price, balão, saldo devedor, LTV, comprometimento de renda, empréstimos/depósitos, índice de eficiência, RAROC. Na Fase 4: SAC/SACRE/CET/IOF/boleto | Banking + 2 da Financial |
| `Contabil` | DRE (receita líquida, lucro bruto/operacional/líquido, EBIT, EBITDA), equação patrimonial, depreciação, valor contábil, margem de contribuição | Financial (basic/depreciation) + Corporate |
| `IndicadoresFinanceiros` | Liquidez, endividamento, rentabilidade (margens, ROA, ROE, ROI, ROIC), atividade (giros, PMR, PME, PMP, ciclos) | Corporate + Financial — **concentra os duplicados** |
| `AnaliseInvestimentos` | VPL, payback, payback descontado, VAUE, FCFE, FCFF. Na Fase 4: TIR/TIRM/XVPL/XTIR | Corporate (substitui `Corporativo`, que é genérico demais) |
| `Acoes` | LPA, LPA diluído, VPA, P/L, P/VPA, PSR, DY, payout, CAPM, Gordon, retorno total, crescimento sustentável | StocksBonds + Financial (market) |
| `RendaFixa` | Zero-cupom, YTM aproximado, current yield, BEY, taxa equivalente tributada. Na Fase 4: Tesouro, CDI, IR/IOF regressivo | StocksBonds |
| `MercadoFinanceiro` | Inflação, taxa real (Fisher), prêmio de risco, spread, valor da cota | FinancialMarkets + StocksBonds |

Motivo: o original separa "Corporate" de "Financial" sem critério claro, e é daí que vem a maior
parte dos duplicados. Agrupar por **domínio de uso** coloca cada fórmula em um lugar óbvio. Separar
`Acoes` de `RendaFixa` prepara o terreno para Tesouro/CDI, que é a maior parte da Fase 4.

### 6.3 Métodos: nome atual → novo

Convenções: sem prefixo `Calc`; parâmetros em camelCase pt-BR; siglas consagradas mantidas (`VPL`,
`TIR`, `EBIT`, `EBITDA`, `CAPM`, `LPA`, `VPA`, `ROA`, `ROE`, `ROI`, `ROIC`, `LTV`, `RAROC`, `PEG`).
`P/L` e `P/VPA` viram `PrecoSobreLucro` e `PrecoSobreValorPatrimonial`, porque `PL` colidiria com
patrimônio líquido. ⚠ = obsoleto na API nova (só wrapper de compatibilidade). 🔀 = ordem de
parâmetros alterada.

**Banking → Bancario / MatematicaFinanceira**

| Atual | Novo |
|---|---|
| CalcAnnualPercentageYield | `MatematicaFinanceira.TaxaEfetivaDeNominal(taxaNominal, capitalizacoesPorPeriodo)` |
| CalcBalloonLoanPayment | `Bancario.ParcelaComBalao(valorFinanciado, valorBalao, taxaPorPeriodo, numeroParcelas)` |
| CalcCompoundInterest | `MatematicaFinanceira.JurosCompostos(capital, taxaPorPeriodo, numeroPeriodos)` |
| CalcContinuousCompounding | ⚠ → `MatematicaFinanceira.ValorFuturoCapitalizacaoContinua` |
| CalcDebtToIncomeRatio | `Bancario.ComprometimentoDeRenda(parcelasMensais, rendaBrutaMensal)` |
| CalcBalloonBalanceOfLoan | ⚠ → `Bancario.SaldoDevedor` |
| CalcLoanPayment | `Bancario.ParcelaPrice(valorFinanciado, taxaPorPeriodo, numeroParcelas)` |
| CalcRemainingBalanceOnLoan | `Bancario.SaldoDevedor(valorFinanciado, parcela, taxaPorPeriodo, parcelasPagas)` |
| CalcLoanToDepositRatio | `Bancario.EmprestimosSobreDepositos(emprestimos, depositos)` |
| CalcLoanToValueRatio | `Bancario.LTV(valorFinanciado, valorGarantia)` |
| CalcSimpleInterest | `MatematicaFinanceira.JurosSimples(capital, taxaPorPeriodo, numeroPeriodos)` |
| CalcSimpleInterestRate | `MatematicaFinanceira.TaxaJurosSimples(capital, juros, numeroPeriodos)` |
| CalcSimpleInterestPrincipal | `MatematicaFinanceira.CapitalJurosSimples(juros, taxaPorPeriodo, numeroPeriodos)` |
| CalcSimpleInterestTime | `MatematicaFinanceira.PrazoJurosSimples(capital, juros, taxaPorPeriodo)` |

**Corporate → IndicadoresFinanceiros / AnaliseInvestimentos / Contabil / Acoes**

| Atual | Novo |
|---|---|
| CalcAssetToSalesRatio | `IndicadoresFinanceiros.AtivoSobreReceita(ativoTotal, receitaLiquida)` |
| CalcAssetTurnoverRatio | `IndicadoresFinanceiros.GiroAtivo(receitaLiquida, ativoTotal)` |
| CalcAverageCollectionPeriod | ⚠ → `IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro(giroContasReceber, baseDias = Corridos365)` |
| CalcContributionMargin | `Contabil.MargemContribuicaoUnitaria(precoVendaUnitario, custoVariavelUnitario)` |
| CalcCurrentRatio | `IndicadoresFinanceiros.IndiceLiquidezCorrente(ativoCirculante, passivoCirculante)` |
| CalcDaysInInventory | ⚠ → `IndicadoresFinanceiros.PrazoMedioEstocagemPorGiro(giroEstoque, baseDias = Corridos365)` |
| CalcDebtCoverageRatio | ⚠ → `IndicadoresFinanceiros.IndiceCoberturaServicoDivida` |
| CalcDebtRatio | `IndicadoresFinanceiros.EndividamentoGeral(passivoTotal, ativoTotal)` |
| CalcDebtToEquityRatio | `IndicadoresFinanceiros.ParticipacaoCapitalTerceiros(capitalTerceiros, patrimonioLiquido)` |
| CalcDiscountedPaybackPeriod | `AnaliseInvestimentos.PaybackDescontadoFluxoConstante(investimentoInicial, taxaDesconto, fluxoPorPeriodo)` |
| CalcEquivalentAnnualAnnuity | `AnaliseInvestimentos.ValorAnualUniformeEquivalente(vpl, taxaPorPeriodo, numeroPeriodos)` |
| CalcFreeCashFlowToEquity | `AnaliseInvestimentos.FluxoCaixaLivreAcionista(lucroLiquido, depreciacaoAmortizacao, capex, variacaoCapitalGiro, captacaoLiquida)` |
| CalcFreeCashFlowToFirm | `AnaliseInvestimentos.FluxoCaixaLivreEmpresa(ebit, aliquotaImposto, depreciacaoAmortizacao, capex, variacaoCapitalGiro)` |
| CalcInterestCoverageRatio | `IndicadoresFinanceiros.CoberturaDeJuros(ebit, despesaJuros)` |
| CalcInventoryTurnoverRatio | `IndicadoresFinanceiros.GiroEstoque(cmvOuReceita, estoqueMedio)` |
| CalcNetPresentValue | `AnaliseInvestimentos.VPL(investimentoInicial, ReadOnlySpan<decimal> fluxos, taxaDesconto)` + overload `IEnumerable<decimal>` |
| CalcNetProfitMargin | `IndicadoresFinanceiros.MargemLiquida(lucroLiquido, receitaLiquida)` |
| CalcNetWorkingCapital | `IndicadoresFinanceiros.CapitalCirculanteLiquido(ativoCirculante, passivoCirculante)` |
| CalcPaybackPeriod | `AnaliseInvestimentos.PaybackSimplesFluxoConstante(investimentoInicial, fluxoPorPeriodo)` |
| CalcQuickRatio (2 args) | ⚠ → `IndicadoresFinanceiros.IndiceLiquidezSeca` (3 args) |
| CalcReceivablesTurnoverRatio | `IndicadoresFinanceiros.GiroContasReceber(receitaVendasPrazo, contasReceberMedio)` |
| CalcRetentionRatio | `Acoes.IndiceRetencao(lucroLiquido, dividendos)` |
| CalcReturnOnAssets | `IndicadoresFinanceiros.ROA(lucroLiquido, ativoTotal)` |
| CalcReturnOnEquity | `IndicadoresFinanceiros.ROE(lucroLiquido, patrimonioLiquido)` |
| CalcReturnOnInvestment | `IndicadoresFinanceiros.ROI(valorObtido, custoInvestimento)` |

**Financial → Contabil / IndicadoresFinanceiros / Acoes / Bancario**

| Atual | Novo |
|---|---|
| CalcAssetTurnover | ⚠ → `GiroAtivo` |
| CalcAverageCollectionPeriod (CR, vendas) | `IndicadoresFinanceiros.PrazoMedioRecebimento(contasReceber, receitaVendas, baseDias = Corridos365)` |
| CalcCashConversionCycle | `IndicadoresFinanceiros.CicloFinanceiro(pme, pmr, pmp)` |
| CalcInventoryConversionPeriod | ⚠ → `PrazoMedioEstocagemPorGiro` |
| CalcInventoryConversionRatio | ✖ **removido** (sem referência, ver §2.2 e §8.5) |
| CalcInventoryTurnover | ⚠ → `GiroEstoque` |
| CalcPayablesConversionPeriod | `IndicadoresFinanceiros.PrazoMedioPagamento(fornecedores, compras, baseDias = Corridos365)` |
| CalcReceivablesConversionPeriod | ⚠ → `PrazoMedioRecebimento` |
| CalcReceivablesTurnoverRatio | ⚠ → `GiroContasReceber` |
| CalcAssets | `Contabil.AtivoTotal(passivo, patrimonioLiquido)` |
| CalcEbit | `Contabil.EBIT(receita, despesasOperacionais)` |
| CalcEquity | `Contabil.PatrimonioLiquido(ativo, passivo)` |
| CalcGrossProfit | `Contabil.LucroBruto(receitaLiquida, custoMercadoriasVendidas)` |
| CalcLiabilities | `Contabil.PassivoTotal(ativo, patrimonioLiquido)` |
| CalcNetProfit | `Contabil.LucroLiquido(lucroBruto, despesasOperacionais, tributos, despesasFinanceiras)` |
| CalcOperatingProfit | `Contabil.LucroOperacional(lucroBruto, despesasOperacionais)` |
| CalcSalesRevenue | `Contabil.ReceitaLiquida(receitaBruta, devolucoesEAbatimentos, tributosSobreVendas = 0)` |
| CalcDebtEquityRatio | ⚠ → `ParticipacaoCapitalTerceiros` |
| CalcDebtRatio | ⚠ → `EndividamentoGeral` |
| CalcDebtServiceCoverageRatio | `IndicadoresFinanceiros.IndiceCoberturaServicoDivida(resultadoOperacionalLiquido, servicoDivida)` |
| CalcLongTermDebtEquityRatio | `IndicadoresFinanceiros.EndividamentoLongoPrazoSobrePL(passivoNaoCirculante, patrimonioLiquido)` |
| CalcBookValue | `Contabil.ValorContabil(custoAquisicao, depreciacaoAcumulada)` |
| CalcDecliningBalance | `Contabil.DepreciacaoSaldoDecrescente(taxaDepreciacao, valorContabilInicioPeriodo)` |
| CalcUnitsOfProduction | `Contabil.DepreciacaoUnidadesProduzidas(custoAquisicao, valorResidual, producaoTotalEstimada, producaoPeriodo)` |
| CalcStraightLineMethod | `Contabil.DepreciacaoLinear(custoAquisicao, valorResidual, vidaUtil)` |
| CalcCashRatio | `IndicadoresFinanceiros.IndiceLiquidezImediata(disponibilidades, aplicacoesCurtoPrazo, passivoCirculante)` |
| CalcCurrentRatio | ⚠ → `IndiceLiquidezCorrente` |
| CalcOperatingCashFlowRatio | `IndicadoresFinanceiros.FluxoCaixaOperacionalSobreDivida(fluxoCaixaOperacional, dividaTotal)` |
| CalcQuickRatio (3 args) | `IndicadoresFinanceiros.IndiceLiquidezSeca(ativoCirculante, estoques, passivoCirculante)` |
| CalcDividendCover | `Acoes.CoberturaDividendos(lpa, dividendoPorAcao)` |
| CalcDividendsPerShare | `Acoes.DividendoPorAcao(dividendos, numeroAcoes)` |
| CalcDividendYield | `Acoes.DividendYield(dividendosPorAcao, precoAcao)` |
| CalcEarningsPerShare | ⚠ → `Acoes.LPA` |
| CalcPayoutRatio | `Acoes.Payout(dividendos, lucroLiquido)` |
| CalcPegRatio | `Acoes.PEG(precoSobreLucro, crescimentoLpa)` — **crescimento em fração** (converte internamente) |
| CalcPriceSalesRatio | ⚠ → `PrecoSobreReceita` |
| CalcEfficiencyRatio | `Bancario.IndiceEficiencia(despesasNaoFinanceiras, receitas)` |
| CalcGrossProfitMargin | `IndicadoresFinanceiros.MargemBruta(lucroBruto, receitaLiquida)` |
| CalcOperatingMargin | `IndicadoresFinanceiros.MargemOperacional(lucroOperacional, receitaLiquida)` |
| CalcProfitMargin | ⚠ → `MargemLiquida` |
| CalcReturnOnAssets | ⚠ → `ROA` |
| CalcReturnOnCapital | `IndicadoresFinanceiros.ROIC(ebit, aliquotaImposto, capitalInvestido)` |
| CalcReturnOnEquity | ⚠ → `ROE` |
| CalcReturnOnNetAssets | `IndicadoresFinanceiros.RetornoSobreAtivoLiquido(lucroLiquido, ativoFixo, capitalGiro)` |
| CalcRiskAdjustedReturnOnCapital | `Bancario.RAROC(retornoEsperado, capitalEconomico)` |
| CalcReturnOnInvestment | ⚠ → `ROI` |
| CalcEbitda | `Contabil.EBITDA(ebit, depreciacao, amortizacao)` |

**GeneralFinance → MatematicaFinanceira**

| Atual | Novo |
|---|---|
| CalcFutureValueOfAnnuity | `ValorFuturoSerieUniforme(pagamento, taxaPorPeriodo, numeroPeriodos)` |
| CalcFutureValueOfAnnuityWithContinuousCompounding | `ValorFuturoSerieCapitalizacaoContinua(pagamento, taxa, prazo)` |
| CalcNumberOfPeriodsForFutureValueOfAnnuity | `NumeroPeriodosSeriePorValorFuturo(valorFuturo, taxaPorPeriodo, pagamento)` |
| CalcAnnuityPaymentPresentValue | `PagamentoPorValorPresente(valorPresente, taxaPorPeriodo, numeroPeriodos)` |
| CalcAnnuityPaymentFutureValue | `PagamentoPorValorFuturo(valorFuturo, taxaPorPeriodo, numeroPeriodos)` |
| CalcNumberOfPeriodsForPresentValueOfAnnuity | `NumeroPeriodosSeriePorValorPresente(valorPresente, taxaPorPeriodo, pagamento)` |
| CalcPresentValueOfAnnuity | `ValorPresenteSerieUniforme(pagamento, taxaPorPeriodo, numeroPeriodos)` |
| CalcAverageCollectionPeriod | ⚠ → `IndicadoresFinanceiros.PrazoMedioRecebimentoPorGiro` |
| CalcPresentValueAnnuityFactor | `FatorValorPresenteSerie(taxaPorPeriodo, numeroPeriodos)` |
| CalcPresentValueOfAnnuityDue | `ValorPresenteSerieAntecipada(pagamento, taxaPorPeriodo, numeroPeriodos)` |
| CalcFutureValueOfAnnuityDue | `ValorFuturoSerieAntecipada(pagamento, taxaPorPeriodo, numeroPeriodos)` |
| CalcAnnuityDuePaymentUsingPresentValue | `PagamentoAntecipadoPorValorPresente(valorPresente, taxaPorPeriodo, numeroPeriodos)` |
| CalcAnnuityDuePaymentUsingFutureValue | `PagamentoAntecipadoPorValorFuturo(valorFuturo, taxaPorPeriodo, numeroPeriodos)` |
| CalcDoublingTime | `TempoDuplicacao(taxaPorPeriodo)` |
| CalcDoublingTimeWithContinuousCompounding | `TempoDuplicacaoCapitalizacaoContinua(taxa)` |
| CalcDoublingTimeForSimpleInterest | `TempoDuplicacaoJurosSimples(taxaPorPeriodo)` |
| CalcFutureValue | `ValorFuturo(valorPresente, taxaPorPeriodo, numeroPeriodos)` |
| CalcFutureValueWithContinuousCompounding | `ValorFuturoCapitalizacaoContinua(valorPresente, taxa, prazo)` |
| CalcFutureValueFactor | `FatorValorFuturo(taxaPorPeriodo, numeroPeriodos)` |
| CalcFutureValueOfGrowingAnnuity | `ValorFuturoSerieCrescente(primeiroPagamento, taxaPorPeriodo, taxaCrescimento, numeroPeriodos)` |
| CalcGrowingAnnuityPaymentFromPresentValue | `PrimeiroPagamentoSerieCrescentePorValorPresente(valorPresente, taxaPorPeriodo, taxaCrescimento, numeroPeriodos)` |
| CalcGrowingAnnuityPaymentFromFutureValue | `PrimeiroPagamentoSerieCrescentePorValorFuturo(valorFuturo, taxaPorPeriodo, taxaCrescimento, numeroPeriodos)` |
| CalcPresentValueOfGrowingAnnuity | `ValorPresenteSerieCrescente(primeiroPagamento, taxaPorPeriodo, taxaCrescimento, numeroPeriodos)` |
| CalcPresentValueOfGrowingPerpetuity | `ValorPresentePerpetuidadeCrescente(primeiroFluxo, taxaDesconto, taxaCrescimento)` |
| CalcNumberOfPeriodsForPresentValueToReachFutureValue | 🔀 `NumeroPeriodos(valorPresente, valorFuturo, taxaPorPeriodo)` — o original é (VF, VP, i); na API nova VP vem sempre antes de VF |
| CalcPresentValueOfPerpetuity | `ValorPresentePerpetuidade(fluxoPorPeriodo, taxaDesconto)` |
| CalcPresentValue | `ValorPresente(valorFuturo, taxaPorPeriodo, numeroPeriodos)` |
| CalculatePresentValueWithContinuousCompounding | `ValorPresenteCapitalizacaoContinua(valorFuturo, taxa, prazo)` |
| CalcPresentValueFactor | `FatorValorPresente(taxaPorPeriodo, numeroPeriodos)` |
| CalcRuleOf72 | `RegraDos72(taxaPorPeriodo)` |
| CalcRateRequiredToDoubleByRuleOf72 | `TaxaParaDobrarRegraDos72(numeroPeriodos)` |
| CalcWeightedAverage | `MediaPonderada(ReadOnlySpan<decimal> valores, ReadOnlySpan<decimal> pesos)` — **normalizada** |

**StocksBonds → Acoes / RendaFixa / MatematicaFinanceira / MercadoFinanceiro**

| Atual | Novo |
|---|---|
| CalcBidAskSpread | `MercadoFinanceiro.SpreadCompraVenda(melhorOfertaCompra, melhorOfertaVenda)` |
| CalcBondEquivalentYield | `RendaFixa.RentabilidadeAnualizadaSimples(valorFace, preco, diasAteVencimento, baseDias = Corridos365)` |
| CalcBookValuePerShare | `Acoes.VPA(patrimonioLiquido, numeroAcoes)` |
| CalcCapitalAssetPricingModel | `Acoes.CAPM(taxaLivreRisco, beta, retornoMercado)` |
| CalcCapitalGainsYield | `Acoes.GanhoCapital(precoInicial, precoFinal)` |
| CalcCurrentYield | `RendaFixa.RendimentoCorrente(cuponsAnuais, precoAtual)` |
| CalcDilutedEarningsPerShare | `Acoes.LPADiluido(lucroLiquido, mediaPonderadaAcoes, acoesPotenciais, dividendosPreferenciais = 0)` |
| CalcDividendPayoutRatio | ⚠ → `Payout` |
| CalcDividendYield | ⚠ → `DividendYield` |
| CalcDividendsPerShare | ⚠ → `DividendoPorAcao` |
| CalcEarningsPerShare | `Acoes.LPA(lucroLiquido, mediaPonderadaAcoes, dividendosPreferenciais = 0)` |
| CalcEquityMultiplier (AT, PL) | `IndicadoresFinanceiros.MultiplicadorAlavancagem(ativoTotal, patrimonioLiquido)` |
| CalcEquityMultiplier (índice) | ⚠ sem substituto (é 1/x) |
| CalcEstimatedEarnings | `Acoes.LucroEstimado(receitaProjetada, despesasProjetadas)` |
| CalcEstimatedEarningsWithProfitMargin | `Acoes.LucroEstimadoPorMargem(receitaProjetada, margemLiquidaProjetada)` |
| CalcGeometricMeanReturn | `MatematicaFinanceira.MediaGeometricaRetornos(ReadOnlySpan<decimal> retornos)` |
| CalcHoldingPeriodReturn (coleção) | `MatematicaFinanceira.RetornoAcumulado(ReadOnlySpan<decimal> retornosPorPeriodo)` |
| CalcHoldingPeriodReturn (taxa, n) | ⚠ → `MatematicaFinanceira.TaxaEquivalente(taxa, periodosOrigem: 1, periodosDestino: n)` |
| CalcHoldingPeriodReturn (3 args) | `Acoes.RetornoPeriodo(rendimentos, valorizacao, investimentoInicial)` |
| CalcNetAssetValue | `MercadoFinanceiro.ValorCota(ativos, passivos, numeroCotas)` |
| CalcPreferredStockValue | ⚠ → `ValorPresentePerpetuidade` |
| CalcRateOfReturn | ⚠ → `DividendYield` |
| CalcPriceToBookValueRatio | `Acoes.PrecoSobreValorPatrimonial(preco, vpa)` |
| CalcPriceToEarningsRatio | `Acoes.PrecoSobreLucro(preco, lpa)` |
| CalcPriceToSalesRatio | `Acoes.PrecoSobreReceita(preco, receitaPorAcao)` |
| CalcRiskPremium | `MercadoFinanceiro.PremioRisco(retornoAtivo, taxaLivreRisco)` |
| CalcStockPresentValueWithConstantGrowth | `Acoes.ModeloGordon(dividendoProximoPeriodo, taxaRetornoExigida, taxaCrescimento)` |
| CalcGrowthRate | `Acoes.TaxaCrescimentoSustentavel(indiceRetencao, roe)` |
| CalcRequiredRateOfReturn | `Acoes.TaxaRetornoExigida(dividendYield, taxaCrescimento)` |
| CalcStockPresentValueWithZeroGrowth | ⚠ → `ValorPresentePerpetuidade` |
| CalcTaxEquivalentYield | `RendaFixa.TaxaEquivalenteTributada(taxaIsenta, aliquotaIR)` |
| CalcTotalStockReturnPercentage | `Acoes.RetornoTotal(precoInicial, precoFinal, dividendos)` |
| CalcTotalStockReturnCash | `Acoes.RetornoTotalEmValor(precoInicial, precoFinal, dividendos)` |
| CalcTotalStockReturnFromYields | `Acoes.RetornoTotalPorComponentes(dividendYield, ganhoCapital)` |
| CalcApproxYieldToMaturity | `RendaFixa.TaxaAoVencimentoAproximada(cupom, valorFace, preco, anosAteVencimento)` |
| CalcZeroCouponBondValue | `RendaFixa.PrecoZeroCupom(valorFace, taxa, prazo)` |
| CalcZeroCouponBondYield | `RendaFixa.TaxaZeroCupom(valorFace, preco, prazo)` |

**FinancialMarkets → MercadoFinanceiro**

| Atual | Novo |
|---|---|
| CalcRateOfInflation | `MercadoFinanceiro.TaxaInflacao(numeroIndiceInicial, numeroIndiceFinal)` |
| CalcRealRateOfReturn | `MercadoFinanceiro.TaxaReal(taxaNominal, taxaInflacao)` |

**Contagem:** as 157 linhas acima resultam em **29 ⚠ obsoletos**, **1 ✖ removido** e **127 nomes na API nova**,
sobre cerca de 115 núcleos, porque alguns aliases de domínio compartilham núcleo.

---

## 7. Plano das Fases 2–7

A estimativa está em **sessões de trabalho do agente**, cada uma com cerca de 2–4 h, mais a sua
revisão. Os commits seguem Conventional Commits em pt-BR.

| Fase | Entregas | Estimativa | Riscos e dependências |
|---|---|---|---|
| **2. Rede de segurança** | Testes em `net10.0` + xUnit v3; rodar os 157 originais; golden master (cerca de 157 métodos × 8–12 entradas, gravado em `tests/FormulasFinanceiras.Testes/Caracterizacao/*.json`) com tolerância na via `double` (A3); remover o CI legado; criar GitHub Actions (ubuntu, SDK 10, coverlet) | 1 sessão, ~6 commits | Depende das decisões do §8. A lib continua `netstandard2.0`. |
| **3. Modernização** | `net10.0`/C# 14; `MatematicaDecimal` (potência exata + fallback `double` checado); validação com mensagens em pt-BR; `ReadOnlySpan<decimal>`; `BaseDias`; taxa zero pelo limite; resolução de duplicados em núcleos; Benchmarks (original do NuGet 1.3.1 × nova) | 2–3 sessões | **Muda resultados:** a precisão sobe de 15 para 28 dígitos e a taxa zero deixa de lançar exceção. Cada mudança entra com teste vermelho → verde e com a fonte. O golden master vai registrar divergências na 13ª–15ª casa: todas justificadas pela potência exata. |
| **4. Funções brasileiras** | TIR/TIRM/XVPL/XTIR, taxas, descontos; Price/SAC/SACRE; CET; IOF; boleto; recebíveis; calendário de d.u.; CDI/Selic; Tesouro (LTN, NTN-F, LFT, NTN-B); IR/IOF regressivo; índices; CDB × LCI; depreciação RFB; ponto de equilíbrio; NCG; GAO/GAF | 4–6 sessões (a maior fase) | **Bloqueio parcial:** em 30/09/2026 foram confirmados CET, IR regressivo, isenções e calendário ANBIMA 2025–2029. Seguem pendentes IOF (situação no STF), Tesouro (LFT e LTN), CDI (seção da B3) e calendário 2030; SACRE e arredondamento são parâmetro obrigatório. Ver `docs/parametros-regulatorios.md`. Sem confirmação, a função sai com parâmetro obrigatório em vez de valor default. |
| **5. Tradução pt-BR** | Renomeação conforme o §6; namespace `.Compatibilidade` com os 157 nomes antigos `[Obsolete]`; XML doc completo em pt-BR (summary, remarks com fórmula, param com unidade, returns, exception, example) | 1–2 sessões | Os wrappers garantem que o golden master original continua passando. |
| **6. Testes** | `[Theory]` + `[MemberData]` por método (típico, bordas, inválidos); os 8 cenários Brasil com fonte; propriedades (CsCheck — prefiro a FsCheck por ser C# nativo); cobertura ≥ 90% no CI | 2–3 sessões | Os valores esperados dos cenários Brasil precisam de fonte externa (Calculadora do Cidadão, planilha). Vou gerar a planilha de conferência em `.xlsx` para você validar no Excel. |
| **7. Documentação** | README pt-BR, GUIA-DE-USO por perfil, CONVENCOES, PARAMETROS-REGULATORIOS, CHANGELOG | 1–2 sessões | — |
| **Total** | | **11–17 sessões** | |

---

## 8. Decisões (aprovadas em 25/09/2026)

1. **Pacote e namespace:** opção A — PackageId e namespace raiz `FormulasFinanceiras`; camada de
   compatibilidade em `FormulasFinanceiras.Compatibilidade`.
2. **Reorganização em 8 classes** (§6.2): aprovada.
3. **Duplicados** (§3): aprovada a regra "um núcleo por fórmula + aliases de domínio só quando o
   público muda".
4. **Mudanças de resultado da Fase 3** (a)–(d): aprovadas, cada uma com teste vermelho → verde e
   fonte.
5. **`CalcInventoryConversionRatio`:** **removido** (não vira `[Obsolete]`). A remoção acontece na
   Fase 3 junto com a reorganização; até lá o teste original continua rodando e o método fica
   fora do golden master. É quebra de contrato e vai registrada no CHANGELOG.
6. **Repositório:** em aberto. Fork atual: `ernanicl/Financial-Formulas-Library-.NET-Standard`.
   Proposta: repositório novo e independente (não fork do GitHub), preservando o histórico de
   commits do autor original, com crédito no README, LICENSE e NOTICE. O `origin` local passa a
   se chamar `upstream`.
7. **Commits:** sem trailer `Co-authored-by` de IA.
