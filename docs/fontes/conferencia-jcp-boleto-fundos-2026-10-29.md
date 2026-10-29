# Conferência da pesquisa do Gemini: JCP, fator de vencimento do boleto e Lei 14.754/2023

Data: 29/10/2026. Fontes baixadas em `docs/fontes/jcp-boleto-fundos/`. O texto da
Lei 9.249/1995 é a compilação do Planalto. A LC 224/2025 e a Lei 14.754/2023 foram lidas no Planalto
pela web, sem cópia local.

## 1. Juros sobre capital próprio (Lei 9.249/1995, art. 9º)

| Afirmação do Gemini | Fonte primária | Situação |
|---|---|---|
| IRRF de 15% (art. 9º, § 2º) | § 2º com redação da **LC 224/2025, art. 8º**: **17,5%**, com efeitos a partir de 01/01/2026 (LC 224, art. 14, III) | **Errado e desatualizado** |
| Limite TJLP *pro rata* sobre as contas do PL (caput) | Caput confere ("pro rata dia") | Confere |
| Citação do § 1º: "não poderá exceder o maior entre 50% do lucro... ou 50% dos lucros acumulados e reservas" | O § 1º (redação da Lei 9.430/1996) diz outra coisa: o pagamento depende de lucros antes dos juros, ou de lucros acumulados e reservas de lucros, de pelo menos o dobro dos juros | **Citação inventada.** A conta equivale ao limite de 50%, mas o texto não é o da lei |
| "Lucro após a CSLL e antes do IRPJ" | Não está na lei; deve vir de ato da RFB (não conferido) | Não confirmado |
| Contas do § 8º, incisos I a V (Lei 14.789/2023) | Conferem com a compilação | Confere |
| §§ 8º-A, 8º-B e 8º-C (partes dependentes; desde 01/01/2024) | Conferem | Confere |
| "Lei 14.789, art. 18" | O Planalto só anota "Redação dada pela Lei 14.789/2023"; não conferi o número do artigo | Não conferido |

O § 11 aplica o artigo também à CSLL.

## 2. Fator de vencimento do boleto

| Afirmação do Gemini | Conferência | Situação |
|---|---|---|
| Fator nas posições 34 a 37 do código de barras | O fator fica nas posições 6 a 9 (banco 1–3, moeda 4, DV 5, fator 6–9, valor 10–19, campo livre 20–44), segundo várias fontes secundárias | **Errado** |
| Base 07/10/1997: 1000 = 03/07/2000, 9999 = 21/02/2025 | Conta feita: confere | Confere |
| Reinício em 1000 no dia 22/02/2025 | Fornecedores de ERP e imprensa concordam; algumas fontes dizem 21/02 | Só fontes secundárias |
| Comentário "22/02/2025 − 1000 dias = 28/05/2022" | São **29/05/2022**. O código do Gemini calcula certo; o comentário está errado. O 9999 do 2º ciclo cai em **13/10/2049** (o Gemini diz "2050") | Erro no texto |
| "Comunicado FEBRABAN FB-009/2023" | Não achei o comunicado; a FEBRABAN não publica o documento abertamente | **Não confirmado** |
| "Janela deslizante adotada pela FEBRABAN" | Nenhuma fonte encontrada. A escolha entre os dois ciclos por proximidade de uma data de referência é decisão de implementação, não regra | Não confirmado |

## 3. Lei 14.754/2023 (fundos)

| Afirmação do Gemini | Fonte primária | Situação |
|---|---|---|
| Come-cotas no último dia útil de maio e novembro, ou antes, na distribuição, amortização ou resgate (art. 17, caput) | Confere | Confere |
| Citação do art. 17, § 1º com "fundos de longo prazo" e "fundos de curto prazo" | A lei não usa esses termos: inciso I (15%, regra geral) e inciso II (20%, fundos do art. 6º da Lei 11.053/2004), cada um com o complemento da tabela regressiva no resgate | **Citação inventada** (os números conferem) |
| Tabela de complemento no resgate | Mistura os regimes: o fundo de curto prazo tem só duas faixas (22,5% até 180 dias e 20% depois), pela Lei 11.053/2004, art. 6º (não conferido no texto) | Imprecisa |
| FIA com 67% em ações, "arts. 18 e 24" | O FIA está no **art. 21** | **Artigo errado** |
| "IN RFB 2.170/2023" | A Receita anunciou a regulamentação pela **IN RFB 2.166/2023**; a 2.170 não foi localizada | Não confirmado |
| — | O art. 17 aparece no Planalto vinculado à MP 1.303/2025, com "vigência encerrada" | Omitido pelo Gemini |
