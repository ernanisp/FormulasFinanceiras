# Parâmetros regulatórios

> Registro dos itens `A CONFIRMAR` de `docs/interno/analise.md` §5. Fonte inicial: pesquisa do ChatGPT em
> 30/09/2026. Em 30/09/2026 os itens foram conferidos nas fontes primárias (Planalto, BCB, ANBIMA,
> STN), por leitura das páginas oficiais com um resumidor automático. Onde o resumo saiu incoerente,
> o item ficou como **Pesquisado**, com a pendência anotada.

## Como ler o status

| Status | Significado |
|---|---|
| **Confirmado** | O trecho da norma foi lido na fonte primária e bate com a pesquisa. Pode ser codificado como parâmetro versionado, com a fonte no XML doc. |
| **Pesquisado** | A pesquisa cita norma, artigo e vigência, mas há pendência de conferência (descrita na coluna de pendências). Codificar só o que a pendência não afeta. |
| **Convenção** | Não é norma. A função recebe o valor como parâmetro obrigatório, sem padrão. |
| **Não confirmado** | Sem fonte. Não implementar padrão. |

Regra do projeto: nenhum valor sai sem norma citada. Antes de codificar um item **Pesquisado**, feche
a pendência, troque o status para **Confirmado** e anote a data.

## Itens

| # | Item | Status | Resumo para codificar | Fonte | Pendência |
|---|---|---|---|---|---|
| 1 | IOF crédito | Pesquisado | PF 0,0082% a.d.; PJ 0,0082% a.d.; Simples/MEI até R$ 30 mil 0,00274% a.d.; adicional 0,38%. Teto de 365 dias só quando a base não é o somatório de saldos diários (art. 7º, §1º); prazo indeterminado com principal definido usa principal × 365 (§14). Vigência por data do fato gerador. | Decreto 6.306/2007, art. 7º, com Decretos 12.466, 12.467 (revogados) e 12.499/2025 | Valores, §1º, §12, §14 e §15 conferidos no Planalto em 30/09/2026. O texto consolidado mostra a cadeia 0,0041% → 0,0082% (Dec. 12.466) → sustado pelo DL 176/2025 → 0,0082% (Dec. 12.499), com a nota "Vide DL 176/2025 e ADC 96". **Situação no STF (conferida em 29/10/2026 no portal do STF e na decisão):** em 16/07/2025 o relator (Min. Alexandre de Moraes), "ad referendum do Plenário", determinou "o retorno da eficácia do Decreto 12.499/2025, com efeitos ex tunc", mantendo "somente a suspensão do art. 7º, §§ 15, 23 e 24, do Decreto 6.306/2007, na redação conferida pelos Decretos 12.466, 12.467 e 12.499/2025", e deu interpretação conforme ao Decreto Legislativo 176/2025, que mantém suspensa a eficácia salvo nesse ponto. Os §§ 15, 23 e 24 tratam do IOF sobre as operações de "risco sacado" ("forfait"), então as alíquotas diárias e a adicional de 0,38% seguem em vigor. Em 18/07/2025 o relator esclareceu que o aumento não se aplica às operações feitas durante o período de suspensão do decreto. Último andamento da cópia de 29/10/2026: 26/08/2026 (petição); a PGR manifestou-se em 07/07/2026; não há referendo do Plenário, julgamento de mérito nem acórdão. É decisão cautelar monocrática: pode mudar. |
| 2 | CET | **Confirmado** (parcial) | A Res. CMN 3.517/2007 foi **revogada** pela Res. CMN 4.881/2020 (vigente desde 01/02/2021). TIR do fluxo, taxa anual, 2 casas, NBR 5891. Indexadores variáveis não entram como previsão. | Res. CMN 4.881/2020, arts. 3º, 4º e 11 | Art. 3º, art. 4º (I e II) e art. 11, I conferidos em 30/09/2026. Em 01/10/2026 o art. 4º foi lido no PDF oficial: expoente `(dj − d0)/365`, intervalos em dias corridos, taxa anual com 2 casas pela NBR 5891, FC0 já deduzido das despesas pagas antecipadamente. Art. 5º lido (indexadores variáveis não entram). **Regra de empate da NBR 5891 (ABNT) não lida**; art. 6º sem trecho lido. |
| 3 | IR regressivo | **Confirmado** (alíquotas e base); contagem **fundamentada** (15/10/2026) | 22,5% (até 180 dias), 20% (181–360), 17,5% (361–720), 15% (acima de 720). Base: valor da alienação **líquido do IOF** menos o valor aplicado. Rendimentos periódicos (cupons) tributados no pagamento, com a alíquota pelo prazo desde a aplicação ou aquisição. Contagem: `resgate − aplicação` (exclui o dia de início, inclui o do vencimento). A MP 1.303/2025 consta como "vigência encerrada". Fundos seguem a Lei 14.754/2023, outro motor. | Lei 11.033/2004, art. 1º; IN RFB 1.585/2015, art. 46, I a IV, §§ 1º, 4º e 5º; RIR (Decreto 9.580/2018), arts. 790 e 793; CTN, art. 210 | A contagem não está escrita em nenhuma norma do IR: vem do CTN, art. 210, e da mesma convenção na IN 1.585, art. 4º, I (ver a sessão de 15/10/2026). Lei 14.754/2023 não conferida. |
| 4 | Isenção LCI/LCA/CRI/CRA | **Confirmado** | Isentos para PF (art. 3º, II e IV). Debênture incentivada é 0% pela Lei 12.431/2011, art. 2º, I, para emissões até 31/12/2030. **Não** codificar "5% para emissões de 2026": o texto existe na MP 1.303, que consta como "Vigência encerrada". | Lei 11.033/2004, art. 3º; Lei 12.431/2011, art. 2º | Conferido em 30/09/2026. Lei 15.270/2025 não conferida. |
| 5 | Tesouro Direto | **Confirmado** (15/10/2026) | Base du/252, `du` = liquidação inclusive e vencimento exclusive. Tabela 3 da STN (A = arredondar, T = truncar): taxa T-6 na forma percentual (8 casas na fração); expoente du/252 T-14; PU T-6; cotação T-4 (LFT, NTN-B); VNA e VNA projetado T-6; fator acumulado da Selic A-16; fator acumulado do índice de preços T-16; projeção A-2 (em %); fator pró-rata T-14; juros semestrais A-6 na NTN-B (base 100: 2,956301) e A-5 na NTN-F (base 1000: 48,80885); fluxo descontado A-10 na NTN-B e A-9 na NTN-F; valor financeiro T-2. Pró-rata do VNA da NTN-B em **dias corridos** entre os dias 15. Cupom pago: `VNA × fator`, com o fator `(1 + taxa)^0,5 − 1` A-8 e o resultado T-6 (NTN-F: 48,808850). | Metodologia de Cálculo dos Títulos Públicos Federais Ofertados nos Leilões Primários (STN, Thot 26310, arquivo "Metodologia de Calculo - 290424.pdf"), Tabela 3 (p. 3) e exemplos (pp. 3-13) | Regra de empate do "arredondar" não escrita no documento. NTN-C fora do escopo. Ver a sessão de 15/10/2026. |
| 6 | Fator diário do CDI | **Confirmado** (15/10/2026) | `TDI = (1 + DI/100)^(1/252) − 1`, A-8; DI com 2 casas (em %). p (% do CDI) com 2 casas, aplicado sobre a TDI diária: `1 + TDI × p/100`, com 16 casas sem arredondamento. Produtório truncado em 16 casas a cada fator diário acumulado; Fator DI final A-8; `Fator DI × Fator de Spread` A-9; juros unitários (J) com 8 casas sem arredondamento; valor financeiro com 2 casas sem arredondamento. | Caderno de Fórmulas CDBs-DIs-DPGE-LAM-LC-LF-LFS-LFSC-LFSN-IECI-RDB (B3, atualização de 28/06/2021), item 6.1, pp. 47-48 | Regra de empate do "arredondamento" não escrita no caderno. O caderno não traz exemplo numérico. |
| 7 | Calendário ANBIMA | **Confirmado** (2025–2099) | Feriados nacionais mais Carnaval, Sexta-feira Santa e Corpus Christi. Data civil real, sem deslocar para segunda. 20/11 é feriado legal desde 2024 (Lei 14.759/2023, DOU 22/12/2023). Carregar como dataset versionado. | ANBIMA (calendário); Lei 14.759/2023 | 2025 a 2029 conferidos em 30/09/2026; 2030 em 01/10/2026 na página da ANBIMA (Carnaval em 4 e 5/03, Sexta-feira Santa em 19/04, Corpus Christi em 20/06; 3/03/2030 é domingo). **2031 a 2099 conferidos em 29/10/2026** contra a planilha oficial "Feriados nacionais" da ANBIMA (`https://www.anbima.com.br/feriados/arqs/feriados_nacionais.xls`, 2001 a 2099, SHA-256 `e3070152bfbdd733a27977adc82b799e973d3ea003d2aa25b0e7e5bdae63aa17`): o algoritmo (Páscoa mais as datas fixas, com o 20/11 desde 2024) bate com as 975 datas de 2025 a 2099 e com as de 2001 a 2024 (20/11 só desde 2024). As datas estão em `tests/FormulasFinanceiras.Testes/Calendario/feriados-anbima-2025-2099.csv`, e o teste `CalendarioAnbimaPorAnoTests` confere ano a ano. A planilha traz só as datas; a quinta-feira da Semana Santa é dia útil (nota 1 da planilha). Antes de 2025 o calendário segue fechado por causa do 20/11. |
| 8 | SACRE | **Não confirmado** | O BCB e o CMN reconhecem o sistema, mas nenhuma fonte define a fórmula da 1ª prestação nem o recálculo de 12 meses. A página pública da CAIXA lista só SAC e Price. **Não implementar padrão**: convenção passada por parâmetro. | Instruções SCR do BCB (código 2303) | Fontes não conferidas em 30/09/2026. |
| 9 | Arredondamento por parcela | **Convenção** | Não há norma geral do BCB/CMN/CVM para Price/SAC/SACRE. O arredondamento do CET e o da B3/STN valem só nos seus cálculos. Não usar `MidpointRounding.ToEven` como se fosse regra legal. Política de arredondamento e ajuste da última parcela por parâmetro. | — | — |
| 10 | IOF regressivo (títulos, menos de 30 dias) | **Confirmado** (15/10/2026) | 1% ao dia sobre o valor do resgate, limitado a um percentual do rendimento pela tabela do anexo: 96, 93, 90, 86, 83, 80, 76, 73, 70, 66, 63, 60, 56, 53, 50, 46, 43, 40, 36, 33, 30, 26, 23, 20, 16, 13, 10, 6 e 3% do 1º ao 29º dia; 0% no 30º. Vale para renda fixa e resgate de cotas de fundos (§1º); alíquota zero para as hipóteses do §2º (instituições financeiras, renda variável, LCA, CRA, CDCA, debêntures, CRI, Letra Financeira e outras). | Decreto 6.306/2007, art. 32 e anexo; art. 28 (base) | Contagem dos dias pela mesma regra do item 3 (CTN, art. 210). O anexo começa no dia 1: resgate no mesmo dia não está na tabela. O art. 32 não foi alterado em 2025. |
| 11 | EBITDA (LAJIDA) | **Confirmado** (15/10/2026; regime de 2027 em 29/10/2026) | Resultado líquido do período, acrescido dos tributos sobre o lucro, das despesas financeiras líquidas das receitas financeiras e das depreciações, amortizações e exaustões, sem excluir itens não recorrentes, não operacionais ou de operações descontinuadas. Igual a LAJIR + depreciação + amortização + exaustão. Ajustes só no valor "ajustado", divulgado junto com o padrão, com natureza, cálculo e justificativa. Vale para a divulgação voluntária das companhias abertas, fora das demonstrações contábeis. A ICVM 527/2012 foi revogada em 01/08/2022. | Res. CVM 156/2022, arts. 1º a 11; Res. CVM 237/2025, arts. 2º e 3º; CPC 51, itens 69, 70, 117, 118(b), 119 e 122; Res. CVM 80/2022, Anexo C, item 2.5 | A Res. CVM 237/2025 revoga a 156 em 01/01/2027. Pelo CPC 51 (IFRS 18), item 118(b), o "lucro ou prejuízo operacional antes de depreciação, amortização e reduções ao valor recuperável" não é medida de desempenho definida pela administração; esse subtotal inclui o *impairment* e não é o LAJIDA da RCVM 156. A partir de 2027 nenhuma norma da CVM fixa a fórmula: um EBITDA próprio usado em comunicados públicos é medida de desempenho definida pela administração, numa única nota explicativa (itens 117, 119 e 122), e o formulário de referência (Res. CVM 80, item 2.5) segue pedindo valor, conciliação e motivo. |
| 12 | Receita líquida e tributos sobre vendas (IBS/CBS) | **Confirmado** (normas); apresentação na DRE **não confirmada** (15/10/2026) | Receita líquida = receita bruta − deduções, abatimentos e impostos (art. 187, I, sem alteração). Transição: 2026 CBS 0,9% e IBS 0,1%, compensáveis com PIS/Cofins; 2027 e 2028 CBS (menos 0,1 ponto) e IBS 0,05% estadual + 0,05% municipal, PIS/Cofins extintos, IS cobrado e IPI com alíquota zero (exceto ZFM); ICMS e ISS a 9/10, 8/10, 7/10 e 6/10 de 2029 a 2032, extintos em 2033. IBS e CBS fora da própria base; ICMS, ISS e PIS/Cofins fora da base deles de 2026 a 2032. IS fora da própria base e dentro da base do IBS e da CBS. Os tributos ficam como parâmetro. | Lei 6.404/1976, art. 187, I; LC 214/2025, arts. 12 e 417; CF, art. 153, § 6º, III e IV, e art. 156-A, § 1º, IX (EC 132/2023); ADCT, arts. 125 a 129; CPC 47, item 47 | Nenhuma norma lida diz se o IBS e a CBS entram como dedução da receita bruta ou ficam fora dela. O CPC 47, item 47, exclui do preço da transação "quantias cobradas em nome de terceiros (por exemplo, alguns impostos sobre vendas)", e o art. 187 continua igual. Idem para o IS como dedução. |
| 13 | Depreciação fiscal (prazos, turnos, bens usados) | **Confirmado** (29/10/2026) | Quota = taxa anual × custo, proporcional no período; em quotas mensais, o mês de entrada ou baixa entra inteiro; acumulado limitado ao custo. Prazo de vida útil pelo Anexo III da IN RFB 1.700/2017 (220 linhas; instalações 10 anos, edificações 25), com taxa = 1 / prazo. Turnos só para bens móveis: 1, 1,5 e 2 para 1, 2 e 3 turnos de oito horas. Bem usado: o maior entre metade da vida útil do bem novo e o restante da vida útil desde a primeira instalação. | RIR/2018, arts. 317 a 324; IN RFB 1.700/2017, arts. 121 a 124 e Anexo III (retificado no DOU de 13/04/2017); Lei 3.470/1958, art. 69; IN SRF 162/1998, Anexo I | Taxas impressas que não batem com o prazo: 8517 ("0%", corrigido para 20% pela retificação, que o site não aplicou) e 8905 ("%" sem número desde 1998; adotado 5%, de 20 anos). 3926.90 tem dois prazos conforme o bem. Notas do anexo (vidro e indústria química) e depreciação acelerada incentivada ficam com quem chama. |
| 14 | Juros sobre capital próprio | **Confirmado** (29/10/2026) | Juros calculados sobre as contas do PL do § 8º e limitados à variação, pro rata dia, da TJLP (caput). Pagamento ou crédito condicionado a lucros do período antes dos juros, ou a lucros acumulados e reservas de lucros, de pelo menos o dobro dos juros (§ 1º). Contas do § 8º desde 01/01/2024 (Lei 14.789/2023): capital social integralizado; reservas de capital do art. 13, § 2º, e do art. 14, parágrafo único, da Lei 6.404; reservas de lucros, exceto a de incentivo fiscal (art. 195-A); ações em tesouraria; lucros ou prejuízos acumulados; ajustes de partes dependentes nos §§ 8º-A e 8º-B. IR na fonte na data do pagamento ou crédito: 15% até 31/12/2025 e 17,5% a partir de 01/01/2026. Vale também para a CSLL (§ 11). | IN RFB 1.700/2017, art. 75, § 1º, VI (IN RFB 2.296/2025, lida em 29/10/2026); Lei 9.249/1995, art. 9º (caput, §§ 1º, 2º, 8º a 8º-C e 11) e art. 35; Lei 9.430/1996 (redação do § 1º); Lei 14.789/2023; LC 224/2025, arts. 8º e 14, III | **IN RFB 2.296/2025** (DOU de 04/12/2025, em vigor na publicação; texto lido na API de normas da Receita, idAto 148102): acrescenta o inciso VI ao § 1º do art. 75 da IN RFB 1.700/2017, que diz que a conta de lucros acumulados é "aquela apurada no decorrer do exercício social anterior, cujos valores foram incorporados ao patrimônio líquido após o encerramento desse período, momento a partir do qual poderão ser utilizados como base de cálculo dos juros sobre o capital próprio". Não muda a conta da função, porque os lucros acumulados são parâmetro; a documentação de `LimiteJurosSobreCapitalProprio` passou a citar a regra. Convenção do "pro rata dia" da TJLP não escrita na lei. Se o lucro do § 1º é antes ou depois do IR e da CSLL: não está na lei (deve estar em ato da RFB, não conferido). A redação de 18% da MP 694/2015 consta como "vigência encerrada". |

## Como a biblioteca trata cada item hoje (30/10/2026)

| # | Item | No código |
|---|---|---|
| 1 | IOF crédito | `Bancario.IOFCredito` e `IOFCreditoParcelado`: alíquotas diária e adicional são parâmetros obrigatórios; só o teto de 365 dias está no código. Sem tabela por vigência. |
| 2 | CET | `Bancario.CET`: TIR anual (XTIR, 365 dias), 4 casas da fração; modo de arredondamento obrigatório. |
| 3 | IR regressivo | `RendaFixa.AliquotaIRRegressivo` com as alíquotas da Lei 11.033/2004. `DiasParaIR` subtrai as datas (CTN, art. 210). `IRRegressivo` e `RendimentoLiquidoRegressivo` não descontam IOF; `TributarResgate` desconta o IOF regressivo antes do IR. |
| 4 | Isenção LCI/LCA | `RendaFixa.CompararCDBComLCI` trata a LCI/LCA como isenta para pessoa física. |
| 5 | Tesouro Direto | Desde 15/10/2026, pela Tabela 3 da STN: `RendaFixa.PrecoLTN`, `TaxaLTN`, `CotacaoLFT`, `VNAProjetadoLFT`, `PrecoLFT`, `CotacaoNTNB`, `PrecoNTNB`, `VNAProjetadoNTNB`, `PrecoNTNF` e `CupomPagoTesouro`, testados com os exemplos do documento. `ValorPresenteDiasUteis`, `CupomSemestral` e `PrecoTituloComCupons` seguem em decimal cheio, para títulos genéricos. O VNA acumulado (Selic, IPCA) e as datas dos cupons são entradas. |
| 6 | Fator do CDI | Desde 15/10/2026, pelo caderno da B3: `RendaFixa.FatorDiarioDI` (TDI A-8) e `FatorAcumuladoCDI` (fator diário e produtório truncados em 16 casas, Fator DI A-8). Spread do DI não implementado. |
| 7 | Calendário ANBIMA | `CalendarioAnbima`, 2025 a 2099 (desde 29/10/2026; antes ia a 2030); fora disso lança exceção. |
| 8 | SACRE | Não implementado. |
| 9 | Arredondamento | `PoliticaArredondamento`, sem padrão. |
| 10 | IOF regressivo | Desde 15/10/2026: `RendaFixa.AliquotaIOFRegressivo` (tabela do anexo, 1 dia ou mais), `IOFRegressivo` e `TributarResgate`. Quem chama decide se a operação está sujeita ao art. 32 ou numa hipótese de alíquota zero. |
| 11 | EBITDA | `Contabil.EBITDA(ebit, depreciacao, amortizacao)` = EBIT + depreciação + amortização, igual ao LAJIDA da RCVM 156 quando o EBIT é o LAJIR do art. 3º, II, e a exaustão vai junto da depreciação. Só a documentação mudou em 15/10/2026 e em 29/10/2026 (regime a partir de 2027). O subtotal do CPC 51, item 118(b), não tem função própria. |
| 12 | Receita líquida | `Contabil.ReceitaLiquida`: os tributos sobre vendas são um valor só, informado por quem chama. A documentação lista os tributos de cada fase da transição. |
| 13 | Depreciação fiscal | Desde 29/10/2026: `Contabil.PrazoVidaUtilFiscal` e `TaxaDepreciacaoFiscal` consultam o Anexo III pelo NCM (código mais específico que for prefixo; código ambíguo lança exceção); `PrazoVidaUtilFiscalInstalacoes` e `PrazoVidaUtilFiscalEdificacoes`; `VidaUtilBemUsado` (RIR, art. 322). `DepreciacaoFiscal` não mudou: o coeficiente de turnos segue parâmetro obrigatório, porque depende da operação. A tabela é testada contra o HTML oficial em `tests/FormulasFinanceiras.Testes/Referencia/Fontes`. |
| 14 | Juros sobre capital próprio | Desde 29/10/2026: `Contabil.AliquotaIRJurosSobreCapitalProprio` (por data, a partir de 01/01/1996), `IRJurosSobreCapitalProprio` e `LimiteJurosSobreCapitalProprio` (menor entre base × variação da TJLP e metade do maior entre o lucro antes dos juros e lucros acumulados + reservas de lucros). A base do § 8º e a variação da TJLP no período são parâmetros. |

## Impacto na Fase 4

- **Podem sair com parâmetros versionados:** IR regressivo (alíquotas), isenções, CET (fórmula,
  2 casas, NBR 5891) e calendário ANBIMA 2025–2099.
- **Saem depois do julgamento do Plenário:** IOF (tabela por vigência; a situação do STF foi lida em 29/10/2026). Tesouro e CDI foram fechados em
  15/10/2026.
- **Saem com o valor como parâmetro obrigatório:** SACRE e o arredondamento por parcela.
- **IOF** exige tabela por intervalo de vigência. Há decisões do STF sobre o Decreto 12.499/2025 e
  um período de suspensão em julho de 2025. As datas exatas ainda precisam de conferência.
- **Risco sacado/forfait** (art. 7º, §23): não codificar como vigente.
- **Contagem de dias do IR**: função separada, com testes de fronteira em 180/181, 360/361 e
  720/721.

## Pontos a conferir na fonte antes de codificar

1. ~~Situação do Decreto 12.499/2025 no STF (ADC 96 e conexas), com datas e efeitos.~~ Lida em 29/10/2026 (item 1 da tabela); falta só o julgamento do Plenário.
2. Regra de empate do "arredondar" da STN e do "arredondamento" da B3: nenhum dos dois documentos
   a escreve. Com as casas exigidas (8 a 16), um empate exato é improvável, mas não impossível.
3. Regra de empate da NBR 5891 (ABNT) e art. 6º da Res. CMN 4.881/2020. Evidência secundária
   (01/10/2026): cópias de terceiros da edição de 2014 (2ª ed., válida desde 10/01/2015, cancela a
   de 1977) indicam arredondar ao par, isto é, `MidpointRounding.ToEven`. O texto oficial da ABNT
   não foi lido e a vigência da edição não foi confirmada; por isso o `CET` mantém o modo como
   parâmetro. A IN BCB 83/2021 não traz outra regra de arredondamento.
4. Calendário ANBIMA de 2031 em diante (horizonte a adotar).
5. Lei 14.754/2023 e Lei 15.270/2025.
6. Solução de Consulta Cosit 20/2023, citada numa pesquisa como referência ao art. 46 da IN 1.585
   (não lida; não muda nenhum valor).

## Registro da análise

### Sessão de 30/09/2026

**Método.** Leitura das páginas oficiais com WebFetch, que resume o conteúdo com um modelo pequeno.
Onde o resumo saiu incoerente ou incompleto, o item não foi promovido. A WebSearch não está
habilitada na organização, então a situação no STF não pôde ser pesquisada.

**Fontes lidas e resultado.**

| Fonte | Resultado |
|---|---|
| Decreto 6.306/2007, art. 7º (Planalto, consolidado) | PF 0,0082%, §1º, §12, §14 e §15 confirmados. Cadeia PJ/Simples: 0,0041% e 0,00137% → Dec. 12.466 → sustado pelo DL 176/2025 → Dec. 12.499, com a nota "Vide DL 176/2025 e ADC 96". |
| Decreto 12.499/2025 (Planalto) | PJ 0,0082%, Simples/MEI 0,00274%, adicional 0,38%, revoga os Decretos 12.466 e 12.467, vigência na publicação (11/06/2025). |
| Res. CMN 4.881/2020 (BCB) | Arts. 3º, 4º (I e II) e 11, I confirmados. Em 01/10/2026 o PDF foi lido por inteiro: base de 365 dias e art. 5º confirmados (ver sessão de 01/10/2026). |
| Lei 11.033/2004 compilada (Planalto) | Art. 1º (alíquotas), art. 3º, II e IV (isenções) e anotação "vigência encerrada" da MP 1.303/2025. |
| MP 1.303/2025 (Planalto) | Cabeçalho "Vigência encerrada"; o texto dos 5% para emissões após 31/12/2025 existe, sem eficácia. |
| Lei 12.431/2011 compilada (Planalto) | Art. 2º, I: 0% para PF; emissões até 31/12/2030. |
| Lei 14.759/2023 (Planalto) | 20/11 feriado nacional; DOU 22/12/2023. |
| Calendário ANBIMA 2025–2030 | 2025 a 2029 batem com o relatório. 2030 conferido em 01/10/2026 (Carnaval em 4 e 5/03). |
| Metodologia STN (PDF) | du/252, cupons NTN-F (48,808848) e NTN-B (2,956301) confirmados. LFT e LTN divergem do relatório ou saíram confusos no resumo. |
| Caderno de Fórmulas B3 (PDF) | Seção de % do DI não localizada no resumo. |
| IN RFB 1.585/2015 (Receita) | O link devolveu só "Redirecionando...", sem o texto. |
| Decreto 9.580/2018, RIR (Planalto) | O resumo recebeu só um trecho e não achou o artigo da tabela regressiva. |

**Contagem de dias do IR.** A Lei 11.033, art. 1º, traz "aplicações com prazo de até 180 dias" e
assim por diante, sem dizer se o dia da aplicação ou o do resgate entra na conta. O §1º, II, que cita
a "data da aplicação", é só a regra de transição de 2005. Nenhuma norma com a regra foi lida, mas a IN
e o RIR não foram lidos por inteiro, então não se pode afirmar que a regra não existe.

**Não conferidos nesta sessão.** IN RFB 1.585/2015 (texto), Lei 14.754/2023, Lei 15.270/2025,
Instruções SCR do BCB e Res. CMN 5.197 (SACRE), página da CAIXA, e o IOF regressivo de menos de 30
dias (Decreto 6.306, anexo).

**Decisões.** Nenhum valor foi promovido a Confirmado sem trecho lido. SACRE e arredondamento por
parcela seguem como parâmetro obrigatório, sem padrão. A contagem de dias do IR fica em função
separada, sem `+1`, com testes de fronteira em 180/181, 360/361 e 720/721.

### Sessão de 01/10/2026

**Origem.** Duas pesquisas de outro agente (relatório regulatório e revisão do código), recebidas como
texto. Nenhuma delas é fonte: valem como roteiro, e só entra aqui como confirmado o que foi lido na
fonte primária.

**Conferido por leitura direta.**

| Fonte | Resultado |
|---|---|
| Calendário ANBIMA 2030 (página oficial) | 1/1, 4/3 e 5/3 (Carnaval), 19/4, 21/4, 1/5, 20/6, 7/9, 12/10, 2/11, 15/11, 20/11 e 25/12. Calendário implementado até 2030. |
| Res. CMN 4.881/2020, arts. 4º e 5º (PDF do BCB) | Expoente `(dj − d0)/365` em dias corridos; 2 casas decimais pela NBR 5891; FC0 deduzido das despesas pagas antecipadamente; indexadores variáveis fora do cálculo. |

**Vindo das pesquisas, ainda não conferido.** Tabela do IOF regressivo de 1 a 30 dias (96% no 1º dia a 0% no 30º); coeficientes de turnos 1,0 / 1,5 /
2,0 (Lei 3.470/1958, art. 69); TDI do CDI arredondada em 8 casas e produtório truncado em 16 (a anotação
anterior dizia "trunca em 8"); exemplos de PU do Tesouro. O da LTN (440 du, 18,66%) não bate com
`1000/(1+taxa)^(du/252)`, então há passos intermediários ainda não reproduzidos. Nenhum entra como teste
por enquanto.

**Sem fonte, nas duas pesquisas.** Contagem de dias do IR, fórmula do SACRE, Anexo III completo da
depreciação, norma da Febraban para fator de vencimento e dígitos verificadores do boleto, e norma
geral de arredondamento de parcela.

**Horizonte do calendário.** Uma pesquisa cita calendários da ANBIMA até 2035 e outra até 2099. Só 2030
foi conferido, então o limite ficou em 2030.
### Sessão de 15/10/2026

**Origem.** Três pesquisas de outro agente sobre as precisões da STN e da B3, recebidas como texto.
Desta vez os dois documentos foram baixados e lidos por inteiro: texto extraído com `pdftotext` e
páginas renderizadas em imagem para conferir as tabelas e as fórmulas.

**Fontes lidas.**

| Fonte | Endereço |
|---|---|
| STN, Metodologia de Cálculo dos Títulos Públicos Federais Ofertados nos Leilões Primários (13 pp., sem data no corpo; arquivo "Metodologia de Calculo - 290424.pdf") | `https://thot-arquivos.tesouro.gov.br/publicacao/26310` |
| B3, Caderno de Fórmulas CDBs-DIs-DPGE-LAM-LC-LF-LFS-LFSC-LFSN-IECI-RDB (69 pp., atualização de 28/06/2021) | `https://www.b3.com.br/data/files/7D/A3/B2/BB/2054A710D25F12A7AC094EA8/CDBs-DIs-DPGE-LAM-LC-LF-LFS-LFSC-LFSN-IECI-RDB.pdf` |

**Exemplos da STN reproduzidos dígito a dígito** com as regras da Tabela 3, em aritmética decimal de
60 dígitos:

| Título | Dados (liquidação 21/05/2008) | Resultado oficial |
|---|---|---|
| LTN | 14,3600% a.a., 532 du | PU 753,315323; taxa de volta 14,3600% |
| LFT | −0,0200% a.a., 1459 du; VNA 3.449,694215; Meta Selic 11,75% | cotação 100,1158%; VNA projetado 3.451,215345; PU 3.455,211852 |
| NTN-B | 8,2900% a.a.; du 61, 190, 314, 439, 564; VNA em 15/05 1.726,926459; IPCA projetado 0,46%; pró-rata 6/31 | fluxos 2,8998535976 … 86,1471473965; cotação 97,0813%; VNA projetado 1.728,461136; PU 1.678,012540; cupom pago 51,053144 |
| NTN-F | 13,6600% a.a.; du 28, 159, …, 1415 | soma dos fluxos A-9 903,075616…; PU 903,075616; cupom pago 48,808850 |

**Caderno da B3, item 6.1 (DI Over), observações literais.** "1ª) O fator resultante da expressão
[1 + TDIk × p/100] é considerado com 16 (dezesseis) casas decimais sem arredondamento, assim como seu
produtório. 2ª) Efetua-se o produtório dos fatores diários [...], sendo que a cada fator diário
acumulado, trunca-se o resultado com 16 (dezesseis) casas decimais [...]. 3ª) Considera-se o fator
resultante do produtório 'Fator DI' com arredondamento de 8 (oito) casas decimais. 4ª) O fator
resultante da expressão (Fator DI × Fator de Spread) é considerado com 9 (nove) casas decimais com
arredondamento." O item 6.2 (Taxa Selic, para CDB) tem as mesmas regras.

**Refutado nas pesquisas recebidas.** Nenhum destes pontos entra no código:

- PU de 749,265323 no exemplo da LTN: o documento traz 753,315323.
- Taxa "T (4 casas)" na Tabela 3: a tabela traz 6 casas na forma percentual.
- Fluxos descontados com 8 casas: são 10 na NTN-B e 9 na NTN-F.
- Expoente du/252 sem truncamento: é truncado em 14 casas.
- Pró-rata do VNA da NTN-B em dias úteis (DU/DT): o exemplo usa dias corridos (6/31).
- Fator diário do CDI arredondado em 8 casas: são 16 casas sem arredondamento.
- Fator diário da Selic arredondado em 8 casas, para a LFT: a Tabela 3 traz o fator acumulado A-16.
- Valor financeiro "com arredondamento": a B3 e a STN usam 2 casas sem arredondamento.

**Correção de registro anterior.** A sessão de 30/09/2026 deu o cupom da NTN-F de 48,808848 como
confirmado no PDF da STN. O documento não traz esse número: o fluxo usa 48,80885 (A-5) e o cupom pago
é 48,808850, que é R$ 1.000 × 0,04880885 (fator A-8), truncado em 6 casas. 48,808848 é só o valor
contínuo arredondado em 6 casas.

**Não resolvido.** Nenhum dos documentos escreve a regra de empate do "arredondar". A NTN-C não foi
implementada. O caderno da B3 não traz exemplo numérico do Fator DI.

### Sessão de 15/10/2026 (IR e IOF regressivo)

**Origem.** Duas respostas de outro agente ao roteiro de pesquisa sobre a contagem de dias do IR e o
IOF regressivo, recebidas como texto e coladas uma na outra (contraditórias em alguns itens). Todas
as citações foram conferidas no texto oficial, baixado por inteiro.

**Fontes lidas.**

| Fonte | Endereço | Resultado |
|---|---|---|
| IN RFB 1.585/2015, texto multivigente | `https://normasinternet2.receita.fazenda.gov.br/#/consulta/externa/67494` (API: `/api/consulta-externa/ato/67494/visao/multivigente`) | Art. 46, I a IV (alíquotas); §1º "a base de cálculo do imposto é constituída pela diferença positiva entre o valor da alienação, líquido do IOF, quando couber, e o valor da aplicação financeira"; §4º cupons "conforme a data de início da aplicação ou de aquisição"; §5º pro rata entre pagamentos. Art. 4º, I (prazo médio dos fundos): "número de dias contínuos [...] excluindo-se na sua contagem o dia de início e incluindo-se o de vencimento". |
| RIR, Decreto 9.580/2018 (Planalto) | `https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/decreto/D9580.htm` | Art. 790, I a IV (alíquotas, mesma redação da Lei 11.033); §3º rendimentos periódicos. Art. 793: base é "o valor da alienação, líquido do [...] IOF, e o valor da aplicação financeira". |
| CTN, Lei 5.172/1966 (Planalto) | `https://www.planalto.gov.br/ccivil_03/leis/l5172compilado.htm` | Art. 210: "Os prazos fixados nesta Lei ou legislação tributária serão contínuos, excluindo-se na sua contagem o dia de início e incluindo-se o de vencimento." |
| Decreto 6.306/2007, compilado (Planalto) | `https://www.planalto.gov.br/ccivil_03/_ato2007-2010/2007/decreto/d6306compilado.htm` | Art. 32, caput: "O IOF será cobrado à alíquota de um por cento ao dia sobre o valor do resgate, cessão ou repactuação, limitado ao rendimento da operação, em função do prazo, conforme tabela constante do Anexo." §1º (renda fixa, cotas de fundos, compromissadas com debêntures do mesmo grupo); §2º (alíquota zero). Anexo "Nº de dias / % limite do rendimento": 01 96 … 29 03, 30 00. Sem nota de alteração de 2025 no art. 32. |

**Contagem de dias.** Nenhuma norma do IR ou do IOF diz se o dia da aplicação ou o do resgate entra na
conta. O CTN, art. 210, vale para os prazos da legislação tributária e manda excluir o dia de início e
incluir o de vencimento, o que dá `resgate − aplicação`; a IN 1.585 usa a mesma convenção no art. 4º,
I. É a base de `DiasParaIR`, mas continua sendo interpretação, não regra escrita para o prazo da
aplicação. Exemplo: de 01/01/2025 a 30/06/2025 são 180 dias (22,5%); no IOF, 30 dias corridos já dão
0%.

**Refutado nas respostas recebidas.**

- Link `idAto=67490` da IN 1.585: no sistema atual da Receita, abre a Portaria CGSN 15/2015. A IN é o
  ato 67494.
- PEPS no art. 47, §3º, da IN 1.585: o parágrafo trata de mútuo entre pessoas jurídicas, e a IN não
  menciona PEPS.
- Poupança e LCI no art. 32, §2º, do Decreto 6.306: o parágrafo não cita nenhuma das duas (cita LCA,
  CRA, CDCA, debêntures, CRI e Letra Financeira, entre outras).
- Dedução do IOF no "art. 47, §1º" ou "art. 46, §4º" da IN, ou no "art. 791, §1º" do RIR: está na IN,
  art. 46, §1º, e no RIR, art. 793.
- Cupons no "art. 790, §1º, II" do RIR: estão no §3º.

**Decisões.** O código de `DiasParaIR` não muda; a nota `A CONFIRMAR` vira a citação do CTN, art. 210.
A tabela do IOF entra como `AliquotaIOFRegressivo`, sem regra para o dia zero (o anexo começa no dia
1). `TributarResgate` aplica o IOF sobre o rendimento e o IR sobre o rendimento líquido do IOF, sem
arredondar (nenhuma das normas lidas fixa casas decimais para esses valores).

### Sessão de 15/10/2026 (EBITDA e IBS/CBS)

**Origem.** Uma resposta de outro agente ao roteiro de pesquisa sobre a Res. CVM 156/2022 e o IBS e a
CBS na receita líquida. Todas as citações foram conferidas no texto oficial, baixado por inteiro.

**Fontes lidas.**

| Fonte | Endereço | Resultado |
|---|---|---|
| Res. CVM 156/2022 (PDF oficial) | `https://conteudo.cvm.gov.br/export/sites/cvm/legislacao/resolucoes/anexos/100/resol156.pdf` | Art. 1º (divulgação voluntária das companhias abertas). Art. 2º (base nas demonstrações do CPC 26 (R1); §2º conciliação). Art. 3º, I: "LAJIDA - resultado líquido do período, acrescido dos tributos sobre o lucro, das despesas financeiras líquidas das receitas financeiras e das depreciações, amortizações e exaustões"; caput: "não pode excluir quaisquer itens não recorrentes, não operacionais ou de operações descontinuadas". Arts. 4º e 5º (valor "ajustado"). Art. 8º (fora das demonstrações). Art. 9º (auditor, NBC TA 720). Art. 10 (revoga a ICVM 527/2012 e a nota explicativa). Art. 11 (vigência em 01/08/2022). |
| Res. CVM 237/2025 (PDF oficial, DOU de 26/12/2025) | `https://conteudo.cvm.gov.br/export/sites/cvm/legislacao/resolucoes/anexos/200/resol237.pdf` | Art. 1º (CPC 51 obrigatório). Art. 2º: "Ficam revogadas a Resolução CVM Nº 106, de 20 de maio de 2022, e a Resolução CVM Nº 156, de 23 de junho de 2022, na data em que esta Resolução entrar em vigor." Art. 3º: vigência em 01/01/2027. CPC 51, item 118(b): o "lucro ou prejuízo operacional antes de depreciação, amortização e reduções ao valor recuperável" não é medida de desempenho definida pela administração. |
| Lei 6.404/1976, compilada (Planalto) | `https://www.planalto.gov.br/ccivil_03/leis/l6404compilada.htm` | Art. 187, I: "a receita bruta das vendas e serviços, as deduções das vendas, os abatimentos e os impostos". Sem alteração. |
| LC 214/2025 (Planalto) | `https://www.planalto.gov.br/ccivil_03/leis/lcp/lcp214.htm` | Art. 12, caput (base é o valor da operação); §1º, V (inclui outros tributos, salvo os do §2º); §2º, I (exclui o IBS e a CBS), II (IPI), III (descontos incondicionais), V (ICMS, ISS, PIS e Cofins, de 01/01/2026 a 31/12/2032). Art. 417, I: não integram a base do IS "o montante da CBS, do IBS e do próprio Imposto Seletivo". |
| EC 132/2023 (Planalto) | `https://www.planalto.gov.br/ccivil_03/constituicao/emendas/emc/emc132.htm` | CF, art. 153, § 6º, III (IS "não integrará sua própria base de cálculo") e IV (integra a base do ICMS, do ISS, do IBS e da CBS; a partir de 2033, só do IBS e da CBS). CF, art. 156-A, § 1º, IX (IBS fora da própria base e da do IS e da CBS). ADCT: art. 125 (2026: IBS 0,1%, CBS 0,9%, compensáveis); art. 126 (a partir de 2027: CBS e IS cobrados, PIS/Cofins extintos, IPI com alíquota zero, exceto ZFM); art. 127 (2027 e 2028: IBS 0,05% estadual + 0,05% municipal, CBS menos 0,1 ponto); art. 128 (ICMS e ISS a 9/10, 8/10, 7/10 e 6/10 de 2029 a 2032); art. 129 (extintos a partir de 2033). |
| CPC 47 (PDF do CPC) | `https://s3.sa-east-1.amazonaws.com/static.cpc.aatb.com.br/Documentos/527_CPC_47.pdf` | Item 47: o preço da transação é a contraprestação "excluindo quantias cobradas em nome de terceiros (por exemplo, alguns impostos sobre vendas)". |

**Refutado na resposta recebida.**

- "A exaustão não é citada expressamente": o art. 3º, I, da RCVM 156 diz "depreciações, amortizações e
  exaustões".
- Texto do art. 4º da RCVM 156: o caput real trata da exclusão das operações descontinuadas (CPC 31) e
  de "outros itens que contribuam para a informação sobre o potencial de geração bruta de caixa"; o §2º
  real exige que esses itens constem "dos registros contábeis". A citação recebida não bate.
- IS "calculado por dentro": não integra a própria base (CF, art. 153, § 6º, III; LC 214, art. 417, I);
  só integra a base de outros tributos.
- 2027 com "IBS residual de 0,1%": são 0,05% estadual + 0,05% municipal, com a CBS reduzida em 0,1
  ponto (ADCT, art. 127).
- IPI "extinto em 2033": a alíquota é reduzida a zero a partir de 2027, exceto para produtos com
  industrialização incentivada na Zona Franca de Manaus (ADCT, art. 126, III).

**Sem fonte primária.** A divergência sobre apresentar o IBS e a CBS como dedução ou fora da receita
bruta, as "cartilhas do CFC e do CGIBS" e o IS como dedução da receita foram afirmados sem norma
citada. Ficam como não confirmados.

**Decisões.** As fórmulas de `Contabil.EBITDA` e `Contabil.ReceitaLiquida` não mudam. A documentação
do `EBITDA` cita a RCVM 156 (com a exaustão junto da depreciação) e a revogação pela RCVM 237 em
01/01/2027. A do `ReceitaLiquida` cita o art. 187, I, e o CPC 47, item 47, lista os tributos de cada
fase da transição e avisa para não deduzir de novo o IBS e a CBS quando a receita bruta já vier sem
eles.

### Sessão de 29/10/2026 (depreciação fiscal)

**Origem.** Uma resposta do Gemini ao roteiro de pesquisa sobre o Anexo III da IN RFB 1.700/2017 e o
RIR/2018. Todas as citações foram conferidas no texto oficial, baixado por inteiro.

**Fontes lidas.**

| Fonte | Endereço | Resultado |
|---|---|---|
| RIR/2018, Decreto 9.580/2018 (Planalto) | `https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/decreto/d9580.htm` | Art. 317 (dedutibilidade; § 2º início da quota; § 3º limite no custo). Art. 318 (bens depreciáveis; terrenos e bens que se valorizam fora). Art. 319 (quota = taxa × custo; § 1º proporcional; § 2º quotas mensais "dispensado o ajuste da taxa para os bens postos em funcionamento ou baixados no curso do mês"). Art. 320 (taxa pela vida útil; § 1º prazos da RFB; § 2º perícia do INT; § 3º conjunto sem especificação usa o bem de maior vida útil). Art. 321 (exclusão no Lalur). Art. 322 (bens usados). Art. 323 (turnos, bens móveis: "um turno de oito horas - um inteiro; dois turnos de oito horas - um inteiro e cinco décimos; e três turnos de oito horas - dois inteiros"). Art. 324, § 5º (incentivada não cumula com outras, "excetuada a depreciação acelerada em função dos turnos de trabalho"). |
| Lei 3.470/1958 (Planalto) | `https://www.planalto.gov.br/ccivil_03/leis/l3470.htm` | Art. 69: coeficientes de aceleração 1,0, 1,5 e 2,0 para um, dois e três turnos de oito horas. |
| IN RFB 1.700/2017 (API de normas da Receita, idAto 81268) | `https://normasinternet2.receita.fazenda.gov.br/api/consulta-externa/ato/81268/visao/multivigente` | Arts. 121 a 124 sem alteração desde 2017. Art. 124, § 1º: "O prazo de vida útil admissível é aquele estabelecido no Anexo III". Anexo III (HTML em base64 no campo `arquivoBinario`): 220 linhas com prazo, das quais instalações e edificações sem NCM. O histórico do ato lista as INs 1.881, 1.925, 1.942, 2.161, 2.201, 2.235, 2.281, 2.296, 2.315 e 2.343; nenhuma alterou o anexo. |
| Retificação da IN RFB 1.700/2017, DOU de 13/04/2017, seção 1, p. 53 (idAto 82103) | mesma API | "Onde se lê: 8517 … 5 \| 0%" → "Leia-se: 8517 … 5 \| 20%". O anexo compilado no site não aplicou a correção. |
| IN SRF 162/1998, Anexo I (PDF, idAto 15004) | `https://normasinternet2.receita.fazenda.gov.br/api/consulta-externa/ato/15004/anexo/36085` | Origem do Anexo III. Já trazia 8517 com "0 %" e 8905 com a taxa em branco. |
| Lei 14.871/2024 (Planalto) | `https://www.planalto.gov.br/ccivil_03/_ato2023-2026/2024/lei/l14871.htm` | Art. 2º: até 50% no ano da instalação e 50% no seguinte, para bens adquiridos até 31/12/2025; § 2º exclui edifícios e terrenos; § 10 manda calcular antes dos coeficientes de turnos. Art. 2º-A (Lei 15.348/2026): navios-tanque e embarcações de apoio com contrato até 31/12/2026. |
| Decreto 12.175/2024 (Planalto) | `https://www.planalto.gov.br/ccivil_03/_ato2023-2026/2024/decreto/d12175.htm` | Regulamenta o art. 1º, I, da Lei 14.871, com as atividades no anexo. |

**Erros da pesquisa.** Turnos no "art. 322" do RIR (é o 323; o 322 trata dos bens usados). Bens usados
no "art. 127" da IN (que trata de inovação tecnológica; a IN não tem regra de usados nem de turnos).
Citações inexistentes da IN, art. 122, § 1º, e art. 124, § 1º, e da Lei 3.470, art. 69. Lei 14.871,
"art. 2º, § 2º", vedando somar com os turnos: o § 2º lista bens excluídos, e o § 10 diz o contrário.
Edificações e instalações "fora do Anexo III": estão nele. Amostra do anexo com 8429 em 10 anos (é 4) e
8480 em 5 (é 3), e com códigos de 8 dígitos que o anexo não tem. Anexo com "mais de 3.000" linhas
alterado por cinco INs: são 220 linhas, sem alteração depois da retificação.

**Sem fonte primária.** A exigência de cartões de ponto ou boletins para comprovar os turnos e uma regra
de arredondamento da quota. Ficam como não confirmados.

**Decisões.** A tabela entra como `AnexoIIIDepreciacao` (código e prazo), e a taxa sai de 1 / prazo,
porque o art. 124, § 1º, fixa o prazo. As duas linhas com taxa impressa divergente ficam registradas no
teste `DepreciacaoRfbTests`, com a fonte. `DepreciacaoFiscal` não muda: o coeficiente de turnos segue
parâmetro obrigatório. Ficam fora: as notas (1) e (2) do anexo, que dependem do uso do bem, e a
depreciação acelerada incentivada.

### Sessão de 29/10/2026 (EBITDA a partir de 2027)

**Origem.** Uma resposta do Gemini sobre o LAJIDA depois da revogação da Res. CVM 156. Todas as
afirmações foram conferidas no texto oficial.

**Fontes lidas.**

| Fonte | Endereço | Resultado |
|---|---|---|
| Res. CVM 237/2025, com o CPC 51 no Anexo A (PDF oficial) | `https://conteudo.cvm.gov.br/export/sites/cvm/legislacao/resolucoes/anexos/200/resol237.pdf` | Datada de 23/12/2025. Arts. 2º e 3º: revoga as Res. 106 e 156 em 01/01/2027, para exercícios iniciados a partir dessa data. CPC 51: cinco categorias na DRE (item 47: operacional, investimento, financiamento, tributos sobre o lucro, operações descontinuadas); três totais e subtotais obrigatórios (item 69: lucro operacional, lucro antes de financiamento e tributos, lucro líquido). Item 117: medida de desempenho definida pela administração. Item 118(b): "lucro ou prejuízo operacional antes de depreciação, amortização e reduções ao valor recuperável no alcance do CPC 01" não é essa medida. Item 119: subtotal usado em comunicados públicos presume-se medida da administração. Item 122: divulgação numa única nota explicativa. O texto não cita LAJIDA nem EBITDA. |
| Res. CVM 80/2022, consolidada (PDF oficial) | `https://conteudo.cvm.gov.br/export/sites/cvm/legislacao/resolucoes/anexos/001/resol080consolid.pdf` | Anexo C (formulário de referência), item 2.5; o texto consolidado traz duas versões do Anexo C, e na outra o mesmo conteúdo é o item 3.2. Quem divulgar "medições não contábeis, como Lajida", deve informar o valor, conciliar com as demonstrações auditadas e explicar por que a medida é mais apropriada. Sem fórmula. |

**Erros da pesquisa.** "Res. CVM 237/2024" (é de 2025). "Três categorias" e "um subtotal obrigatório"
(são cinco categorias e três totais e subtotais). O "resultado operacional antes de depreciação e
amortização" do IFRS 18 apresentado como medida da administração: o item 118(b) diz o contrário, e o
subtotal inclui as reduções ao valor recuperável. A revogação "para evitar conflito normativo" não tem
fonte. "Nenhuma norma da CVM" omite o formulário de referência da Res. CVM 80.

**Decisões.** A fórmula de `Contabil.EBITDA` não muda. A documentação passa a descrever o regime a
partir de 2027 (CPC 51, itens 70, 117, 118(b), 119 e 122; Res. CVM 80, item 2.5). Não entra função
para o subtotal do item 118(b): é uma soma simples, e o difícil é o lucro operacional pelas categorias
do CPC 51, que a biblioteca não calcula.

### Sessão de 29/10/2026 (juros sobre capital próprio)

**Origem.** Uma resposta do Gemini sobre JCP, fator de vencimento do boleto e Lei 14.754/2023. Só o JCP
foi implementado; a conferência dos três temas está em
`docs/fontes/conferencia-jcp-boleto-fundos-2026-10-29.md`.

**Fontes lidas.**

| Fonte | Endereço | Resultado |
|---|---|---|
| Lei 9.249/1995, compilada (Planalto) | `https://www.planalto.gov.br/ccivil_03/leis/l9249.htm` | Art. 9º: caput (TJLP pro rata dia sobre as contas do PL), § 1º com a redação da Lei 9.430/1996 (lucros antes dos juros, ou lucros acumulados e reservas de lucros, de pelo menos duas vezes os juros), § 2º com a redação da LC 224/2025 (17,5%), §§ 8º a 8º-C com a redação da Lei 14.789/2023, § 11 (CSLL). Art. 35: efeitos a partir de 01/01/1996. |
| LC 224/2025 (Planalto) | `https://www.planalto.gov.br/ccivil_03/leis/lcp/lcp224.htm` | Art. 8º dá a nova redação do § 2º. Art. 14, III: efeitos a partir de 01/01/2026 para os dispositivos fora dos incisos I e II, o que inclui o art. 8º. |

**Erros da pesquisa.** IR na fonte de 15% (é 17,5% desde 01/01/2026). Citação do § 1º como "não poderá exceder
o maior entre 50%": o texto é a condição do dobro dos juros, que dá o mesmo limite. "Lucro após a CSLL e
antes do IRPJ" não está na lei.

**Decisões.** A base do § 8º e a variação da TJLP no período ficam como parâmetro: a primeira é
trabalho contábil, e a lei não fixa a convenção do "pro rata dia". O lucro do § 1º também é parâmetro,
sem regra sobre IR e CSLL. A alíquota é escolhida pela data do pagamento ou do crédito.
