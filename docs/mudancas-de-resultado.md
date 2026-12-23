# Mudanças de resultado em relação ao 1.3.1

Este documento lista tudo o que a biblioteca devolve de forma diferente do pacote original
`FinancialFormulas 1.3.1` (Scott Brettle). Cada mudança foi aprovada na Fase 1 (`docs/interno/analise.md`,
§8) e entra com três coisas: o motivo, a fonte do valor correto e um teste que falhava antes.

**Como conferir.** O golden master (`tests/FormulasFinanceiras.Testes/Caracterizacao/*.json`) guarda 1.997 casos gravados a
partir do pacote 1.3.1 publicado. O replay exige o mesmo resultado, ou a mesma exceção, em todos
eles. As únicas exceções aceitas são as divergências aprovadas em
`tests/FormulasFinanceiras.Testes/Caracterizacao/Divergencias.cs`, e cada regra precisa explicar pelo menos um caso. O teste
`Divergencias_CadaRegraExplicaAoMenosUmCaso` imprime os casos de cada regra:

```bash
dotnet test --project tests/FormulasFinanceiras.Testes/FormulasFinanceiras.Testes.csproj -c Release --output detailed
```

| Regra no golden master | Decisão | Casos | Resumo |
|---|---|---|---|
| `a-potencia-exata` | 4(a) | 1 | Potência inteira em decimal; o 1.3.1 perdia dígitos a partir do 13º |
| `3-prazo-medio-recebimento-unificado` | 3 | 3 | Um só arredondamento no PMR; muda a última casa |
| `b-taxa-zero-limite` | 4(b) | 18 | Taxa zero devolve o limite em vez de `DivideByZeroException` |
| `c-excecao-generica-vira-argument-exception` | 4(c) | 123 | Exceção genérica vira `ArgumentException` com mensagem em pt-BR |
| `c-resultado-silencioso-vira-excecao` | 4(c) | 101 | Número sem sentido vira exceção |
| **Total** | | **246 de 1.997** | Os outros 1.751 casos são idênticos ao 1.3.1 (com tolerância relativa de 1e-12 nos métodos que passam por `double`) |

---

## (a) Potência com expoente inteiro exata

**Antes.** `(1 + i)^n` era calculado com `Math.Pow` em `double` e convertido para `decimal`, o que
guarda no máximo 15 dígitos significativos.

**Agora.** `Internos/MatematicaDecimal.Potencia` calcula a parte inteira do expoente por quadrados
sucessivos em `decimal` (~28 dígitos). Só a parte fracionária, quando existe, passa por `double`.
Exponencial, logaritmo e expoente fracionário continuam em `double`, com NaN e infinito convertidos
em `OverflowException` com mensagem em pt-BR.

**Fonte do valor correto.** A própria fórmula, calculada em aritmética racional exata
(`tests/FormulasFinanceiras.Testes/Referencia/Racional.cs`, `BigInteger`), sem nenhum arredondamento.

**Prova.** `Precisao/PotenciaExataTests` exige 20 dígitos significativos em 28 fórmulas; 24 falhavam
no código anterior. `Precisao/MatematicaDecimalTests` cobre a potência isolada.

**Efeito prático.** Na maioria dos casos a diferença aparece depois da 15ª casa significativa e fica
dentro da tolerância do golden master. O caso que passou dela:

| Chamada | 1.3.1 | Agora | Exato |
|---|---|---|---|
| `CalcAnnualPercentageYield(0,04; 360)` | 0,04080846145338 | 0,0408084614534388091184572133 | 0,04080846145343880911845723… |
| `CalcFutureValue(1e9; 0,01; 360)` (fora do golden master) | 35.949.641.327,685 | 35.949.641.327,684920562698817881 | 35.949.641.327,68492056269881790400… |

> Correção do `docs/interno/analise.md` (§2.3, item 1): o valor exato de `CalcFutureValue(1e9; 1%; 360)` é
> 35.949.641.327,68492…, e o erro do 1.3.1 é de **R$ 0,00008**, não R$ 0,08 como registrado na Fase 1.

## Decisão 3: prazo médio de recebimento unificado

**Antes.** Duas implementações do mesmo indicador, cada uma arredondando duas vezes:
`CalcAverageCollectionPeriod(CR, vendas) = CR / (vendas / 365)` e
`CalcReceivablesConversionPeriod(CR, vendas) = (CR / vendas) · 365`.

**Agora.** Um núcleo só, `IndicadoresFinanceiros.PrazoMedioRecebimento = CR · dias / vendas`, com um
só arredondamento.

**Fonte.** `CR · 365 / vendas` em aritmética racional exata.

**Prova.** `Precisao/UnificacaoDuplicadosTests` exige 28 dígitos; 4 de 10 casos falhavam antes. No
golden master mudam 3 casos, só na última casa. Exemplo: `CalcAverageCollectionPeriod(1000; 1)`
passa de 365000,00000000000000000000529 para 365000.

## (b) Taxa zero pelo limite

**Antes.** Com taxa zero, 18 métodos de série uniforme dividiam por zero e lançavam
`DivideByZeroException`.

**Agora.** Devolvem o limite quando i → 0:

| Métodos (nome original) | Limite |
|---|---|
| `CalcLoanPayment`, `CalcAnnuityPaymentPresentValue`, `CalcEquivalentAnnualAnnuity`, `CalcAnnuityDuePaymentUsingPresentValue` | VP / n |
| `CalcAnnuityPaymentFutureValue`, `CalcAnnuityDuePaymentUsingFutureValue` | VF / n |
| `CalcPresentValueOfAnnuity`, `CalcFutureValueOfAnnuity`, `CalcPresentValueOfAnnuityDue`, `CalcFutureValueOfAnnuityDue` | PMT · n |
| `CalcPresentValueAnnuityFactor` | n |
| `CalcNumberOfPeriodsForFutureValueOfAnnuity` | VF / PMT |
| `CalcNumberOfPeriodsForPresentValueOfAnnuity` | VP / PMT |
| `CalcBalloonLoanPayment` | (VP − balão) / n |
| `CalcRemainingBalanceOnLoan`, `CalcBalloonBalanceOfLoan` | VP − PMT · k |
| `CalcFutureValueOfAnnuityWithContinuousCompounding` | PMT · t |
| `CalcDiscountedPaybackPeriod` | I / F (o payback simples) |

**Fontes.** A documentação das funções VP, VF, PGTO e NPER do Excel (Microsoft Support): "se taxa
for 0, então (pgto * nper) + vp + vf = 0". Para as duas últimas linhas, sem equivalente no Excel, o
limite matemático: (e^(r·t) − 1)/(e^r − 1) → t e ln(1/(1 − I·r/F))/ln(1 + r) → I/F.

**Prova.** `Mudancas/TaxaZeroTests`: os 18 casos de limite falhavam com `DivideByZeroException`. Os
18 testes de continuidade (taxa 1e-8) já passavam no código antigo, o que confirma os limites de
forma independente. No golden master, a regra exige que o valor com taxa 0 esteja a menos de 0,01%
da própria fórmula calculada com taxa 1e-8.

## (c) Validação de argumentos

**Antes.** Não havia validação. Entradas inválidas davam uma exceção genérica
(`DivideByZeroException`, `OverflowException` com "Value was either too large or too small for a
Decimal", `NullReferenceException`, `InvalidCastException`) ou, pior, um número sem sentido em
silêncio.

**Agora.** `Internos/Validar` lança `ArgumentException` ou `ArgumentOutOfRangeException` com o nome do
parâmetro e mensagem em pt-BR. O princípio é rejeitar só o que a fórmula não consegue calcular ou o
que daria um número sem sentido. **O sinal de valores contábeis não é validado**: patrimônio
líquido, lucro e fluxo de caixa negativos continuam aceitos.

| Regra | Onde se aplica | Exemplo no 1.3.1 |
|---|---|---|
| Divisor zero | Toda razão (indicadores, múltiplos, por ação) e as fórmulas que dividem por um argumento | `CalcCurrentRatio(1; 0)` → `DivideByZeroException` |
| Soma no denominador igual a zero | `RetornoSobreAtivoLiquido` (AF + CG), `LPADiluido` (ações + potenciais), `TaxaAoVencimentoAproximada` (face + preço), séries crescentes (i = g) | `CalcFutureValueOfGrowingAnnuity(1000; 5%; 5%; 10)` → `DivideByZeroException` |
| Taxa composta > −100% | Toda fórmula com (1 + i)^n, ln(1 + i) ou 1 + i no denominador, incluindo crescimento e inflação | `CalcFutureValue(100; −1,5; 2)` → 25,00 |
| Prazo e número de períodos ≥ 0 | Juros, valor presente e futuro, fatores, séries, capitalização contínua, zero-cupom, saldo devedor, taxa equivalente | `CalcPresentValue(1000; 4%; −10)` → 1.480,24 |
| Número de períodos > 0 onde a fórmula divide por ele | Parcelas (Price, com balão, antecipada, crescente), taxa e capital de juros simples, regra dos 72 inversa | `CalcLoanPayment(1000; 1%; −10)` → −95,58 |
| Taxa > 0 | Perpetuidade simples, tempo de duplicação (as três variantes), regra dos 72 | `CalcPresentValueOfPerpetuity(1000; −2%)` → −50.000 |
| Taxa de desconto > crescimento | Perpetuidade crescente e modelo de Gordon | `CalcPresentValueOfGrowingPerpetuity(100; 5%; 7%)` → −5.000 |
| Fluxo por período > 0 e I·i < F | Payback simples e descontado | `CalcDiscountedPaybackPeriod(4000; 4%; 160)` → `OverflowException` |
| PMT cobre os juros (VP·i < PMT) | NPER por valor presente | `CalcNumberOfPeriodsForPresentValueOfAnnuity(10000; 10%; 500)` → `OverflowException` |
| VP e VF com o mesmo sinal | NPER de valor único | — |
| Capitalizações > 0 | Taxa efetiva a partir da nominal | `CalcAnnualPercentageYield(4%; −10)` → 0,0409 |
| Vida útil e produção estimada > 0; produção do período ≥ 0 | Depreciação linear e por unidades produzidas | `CalcStraightLineMethod(1000; 400; −10)` → −60 |
| Valor de face ≥ 0, preço > 0, prazo > 0 | Taxa de zero-cupom | `CalcZeroCouponBondYield(1000; −500; 0,5)` → 3 |
| Alíquota < 100% | Taxa equivalente tributada | `CalcTaxEquivalentYield(5%; 1)` → `DivideByZeroException` |
| Coleção não nula e só com `decimal` | Todas as coleções da API original | `CalcNetPresentValue(…; new int[]{50, 60}; …)` → `InvalidCastException` |
| Média geométrica com pelo menos um retorno | `CalcGeometricMeanReturn` | `[]` → 0 |
| Retorno por período ≥ −100% | Retorno acumulado e média geométrica | `CalcHoldingPeriodReturn([−1,2; 0,1])` → −1,22 |

**Prova.** `Mudancas/ValidacaoTests`: 14 de 15 testes falhavam antes. O que passava confere que
valores contábeis negativos continuam aceitos. No golden master:

- **123 casos** trocam exceção genérica por `ArgumentException`. Nenhum resultado válido se perde,
  porque o 1.3.1 já lançava exceção nesses casos.
- **101 casos** trocam um número sem sentido por exceção. A regra confere que o valor apontado pela
  exceção (`ActualValue`) é um argumento do próprio caso e viola a condição da mensagem. Uma
  mutação que passava a rejeitar prazo 0, que é válido, foi detectada.

## (d) Média ponderada normalizada (só na API nova)

`MatematicaFinanceira.MediaPonderada(valores, pesos)` divide pela soma dos pesos. Com valores
0,06/0,05/0,02 e pesos 2/2/4, dá 0,0375. **`CalcWeightedAverage` continua igual ao 1.3.1** (soma dos
produtos, 0,30), como decidido na Fase 1. Teste: `Nucleos/ApiNovaTests`.

## Removido

`CalcInventoryConversionRatio` saiu sem substituto (decisão 5): a fórmula (vendas / 2) / CMV não
corresponde a nenhum indicador conhecido. Para giro de estoque, use `CalcInventoryTurnover`.

## Correções da auditoria de 29/10/2026

Funções criadas depois do 1.3.1, então não há resultado do pacote original para comparar. O que
mudou é o resultado das versões anteriores deste repositório.

### C-02: `TaxaSeriePorValorPresente` com 0 < n < 1

- **Antes:** a bisseção parava no limite inicial `(PMT + VF) / (VP − limite)`, que só contém a raiz
  quando n ≥ 1. VP 1, PMT 0, n 0,5 e VF 100 devolvia 100.
- **Depois:** 9999, que é 100^(1/0,5) − 1. O limite superior dobra até o valor ficar abaixo de VP e a
  raiz é conferida pelo resíduo relativo (≤ 1e-6), com `ArgumentException` se não zerar.
- **Fonte do valor:** forma fechada VF × (1 + i)^−n = VP, que dá i = (VF / VP)^(1/n) − 1.
- **Testes:** `TaxaSerie_ComMenosDeUmPeriodo_*` e `TaxaSerie_DaParcela_VoltaATaxaComPeriodoFracionario`.

### C-03: `TIR`, `XTIR` e CET com fluxos longos

- **Antes:** fluxos `[-1000, 10 × 70, -5]` com chute 5 ou −0,999, e `[-100, 3 × 78, -50]` com chute
  −0,99 ou 50, lançavam `ArithmeticException` ("Function does not accept floating point
  Not-a-Number values"), porque `Math.Sign(NaN)` roda antes do teste de NaN na varredura.
- **Depois:** a varredura e a bisseção ignoram pontos não finitos. O resultado é uma raiz (valor
  presente ≈ 0, conferido no teste) ou `ArgumentException`. As raízes dos casos que já funcionavam
  não mudam.
- **Testes:** `TIR_FluxosLongos*_NaoLancaArithmeticException` em `TirTests`.

### C-11: `VPL` com fator de desconto fora do intervalo

- **Antes:** `VPL(0, 30 × [1], −0,99)` lançava `DivideByZeroException` (o fator acumulado arredonda
  para zero) e `VPL(0, 40 × [1], 10)` lançava `OverflowException` com a mensagem padrão em inglês.
- **Depois:** os dois casos lançam `OverflowException` com a mensagem pt-BR do `MatematicaDecimal`
  ("O resultado excede o intervalo representável por decimal…"). Nenhum valor devolvido muda.
- **Testes:** `VPL_ComFatorForaDoIntervalo_LancaOverflowComMensagemEmPortugues`.

### C-12: `TabelaSAC` e `TabelaPrice` com arredondamento grosseiro

- **Antes:** `TabelaSAC(100, 0,01, 40, Arredondar(0, AwayFromZero))` amortizava 3 por parcela
  (100/40 = 2,5 arredondado para cima), passava do principal e terminava com saldo −17.
  `TabelaPrice` tinha o mesmo defeito (`TabelaPrice(10, 0,02, 7, Arredondar(0, …))`;
  `TabelaPrice(5, 0,001, 360, Arredondar(2, …))`).
- **Depois:** amortização = mín(valor arredondado, saldo). O saldo nunca fica negativo, a soma das
  amortizações é o principal, e as parcelas depois que o saldo zera valem zero. Com `PoliticaArredondamento.Nenhuma`
  e com arredondamentos que já fechavam, nada muda.
- **Testes:** `SAC_ComArredondamentoGrosseiro_*` e `Price_ComArredondamentoGrosseiro_*`.

### C-13: `TributarResgate` e `IOFRegressivo` com 0 dia

- **Antes:** `TributarResgate(1000, 1000, 0)` lançava `ArgumentOutOfRangeException`, vinda de
  `AliquotaIOFRegressivo`, que exige pelo menos 1 dia.
- **Depois:** sem rendimento (resgate ≤ aplicado), 0 dia devolve IOF 0 e IR 0, sem consultar a
  tabela. Com rendimento, 0 dia continua lançando, porque o anexo do Decreto 6.306/2007 (art. 32)
  começa no dia 1 e nenhuma norma lida define a alíquota do mesmo dia. Dias negativos continuam
  rejeitados.
- **Fonte:** o IOF incide sobre o rendimento (Decreto 6.306/2007, art. 32, caput), então sem
  rendimento não há base.
- **Testes:** `TributarResgate_NoMesmoDia*`.

### C-15: séries crescentes com taxa de crescimento igual à de desconto

- **Antes:** `ValorPresenteSerieCrescente(110, 0,1, 0,1, 5)` e as outras três funções lançavam
  `ArgumentException` ("não pode ser igual"), embora o limite exista.
- **Depois:** devolvem o limite quando g = i (decisão D-5, coerente com a taxa zero, decisão 4b):
  VP = n·P1/(1 + i); VF = n·P1·(1 + i)^(n − 1); P1 por VP = VP·(1 + i)/n; P1 por VF =
  VF/(n·(1 + i)^(n − 1)). O exemplo acima dá 500. Nenhum resultado com g ≠ i muda.
- **Fonte:** limite de cada soma Σ P1·(1 + g)^(k−1) quando g → i, termo a termo (cada parcela vale
  P1/(1 + i) no VP e P1·(1 + i)^(n−1) no VF). O teste confere a continuidade com g = i ± 1e-6.
- **Golden master:** nenhum caso do 1.3.1 tem i = g, então não há regra nova em `Divergencias.cs`.
- **Testes:** `SerieCrescenteTaxaIgualTests`; `ValidacaoTests` perdeu a asserção da exceção.
- **Precisão:** perto de i = g com n fracionário, a fórmula geral perde dígitos por cancelamento
  (passa por `Math.Pow`); o limite exato é mais preciso que os vizinhos.

### Achados novos da etapa 2 (família do C-11): `TIRM`, `XVPL` e `AntecipacaoDeRecebiveis`

- **Antes:** com taxa −0,999 e 80 fluxos (`TIRM`), 360 fluxos mensais (`XVPL`) ou um prazo de
  10.800 dias (`AntecipacaoDeRecebiveis`), a potência do fator de desconto arredondava para zero no
  decimal e a divisão lançava `DivideByZeroException`.
- **Depois:** `OverflowException` com a mensagem pt-BR do `MatematicaDecimal` (auxiliar
  `DividirPorFator`). Nenhum valor devolvido muda.
- **Testes:** `TIRM_ComFatorDeDescontoQueZera_*`, `XVPL_ComFatorDeDescontoQueZera_*` e
  `Antecipacao_ComFatorDeDescontoQueZera_*`. Foram achados pelo `BordasDeColecoesTests` (C-04).
- **Mesma causa em 11 funções sem Span**, achadas depois que o gerador do `RobustezDeArgumentosTests`
  passou a cobrir 60 combinações distintas (antes só 12): `ValorPresente`, `DescontoRacionalComposto`,
  `FatorValorPresente`, `ValorPresenteCapitalizacaoContinua`, `ParcelaComBalao`,
  `PrimeiroPagamentoSerieCrescentePorValorFuturo` (com i = g), `PrecoZeroCupom`,
  `ValorPresenteDiasUteis`, `PrecoLTN`, `PrecoLFT` e `CotacaoLFT`. Ex.: `ValorPresente(−1; −0,5; 1000)`
  lançava `DivideByZeroException`; agora `OverflowException` em pt-BR. Nenhum valor devolvido muda.

## O que não mudou

- Exponencial, logaritmo e potência de expoente fracionário continuam em `double` (~15 dígitos):
  capitalização contínua, NPER, payback descontado, tempo de duplicação, média geométrica e
  taxa de zero-cupom com prazo não inteiro.
- Os nomes antigos mantêm as convenções do 1.3.1 onde a API nova muda: `CalcPegRatio` espera o
  crescimento em pontos percentuais, `CalcWeightedAverage` não normaliza,
  `CalcNumberOfPeriodsForPresentValueToReachFutureValue` recebe (VF, VP, i) e os prazos médios usam
  365 dias.
