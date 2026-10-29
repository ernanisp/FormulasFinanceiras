# Conferência: depreciação fiscal (pesquisa do Gemini × fontes primárias)

> 29/10/2026. Cada item foi lido no texto oficial baixado. As cópias estão em `docs/fontes/depreciacao/`.
> Os textos vieram do Planalto (compilados) e da API de normas da Receita (IN RFB 1.700/2017,
> idAto 81268, visão multivigente).

## Veredito

A pesquisa do Gemini **não serve como fonte**. A conclusão geral (taxa × coeficiente, quota mensal,
limite no custo) está certa. Mas boa parte das citações "entre aspas" não existe no texto, os
artigos estão trocados, a amostra do Anexo III tem valores errados e a regra de cumulação com os
turnos está **invertida**.

## Erros encontrados

| # | O Gemini disse | O texto oficial diz |
|---|---|---|
| 1 | Turnos no RIR, art. 322, com "parágrafo único … Lalur" | Os turnos estão no **art. 323**, sem parágrafo único. O art. 322 trata dos bens usados. |
| 2 | Bens usados: IN 1.700, art. 127, e RIR, art. 321 | **RIR, art. 322**. O art. 127 da IN trata de inovação tecnológica. A IN 1.700 não tem regra de bens usados nem de turnos. O art. 321 do RIR trata da exclusão no Lalur. |
| 3 | Texto do art. 69 da Lei 3.470 ("a taxa … poderá ser multiplicada: a) 1,5 … b) 2,0") | O art. 69 acrescenta parágrafos ao art. 37 do antigo RIR, com uma tabela: um turno 1,0, dois turnos 1,5, três turnos 2,0. A citação do Gemini foi inventada; os valores batem. |
| 4 | Turnos: "mais de 8 h até 16 h" e "mais de 16 h" | RIR, art. 323: "um turno de oito horas - um inteiro; dois turnos … - um inteiro e cinco décimos; três turnos … - dois inteiros". O texto fala em turnos, não em faixas de horas. |
| 5 | Lei 14.871/2024, art. 2º, § 2º: "não poderá ser cumulada … inclusive a decorrente de turnos" | **Falso.** O § 2º lista os bens excluídos (edifícios, terrenos etc.). O **§ 10** diz que a acelerada "deverá ser calculada antes da aplicação dos coeficientes de depreciação acelerada previstos no art. 69 da Lei nº 3.470". Ou seja, os dois se combinam. O RIR, art. 324, § 5º, também excetua os turnos da vedação de cumular. |
| 6 | IN 1.700, art. 124, § 1º: bem sem prazo no Anexo III usa "norma anterior da RFB" | Texto inventado. O § 1º real: "O prazo de vida útil admissível é aquele estabelecido no Anexo III …, ficando assegurado ao contribuinte o direito de computar a quota efetivamente adequada … desde que faça prova dessa adequação". |
| 7 | Edificações (4%) e instalações (10%) ficam fora do Anexo III, pela IN SRF 162/1998 | Estão **dentro** do Anexo III, nas duas primeiras linhas, sem NCM: INSTALAÇÕES 10 anos/10% e EDIFICAÇÕES 25 anos/4%. |
| 8 | IN 1.700, art. 124, § 2º, exige laudo do INT para adotar outro prazo | O § 2º (e o RIR, art. 320, § 2º) prevê a perícia "no caso de dúvida". A regra geral é o § 1º: provar a adequação. |
| 9 | IN 1.700, art. 122, caput e § 1º: quota "proporcional ao número de meses" | Texto inventado (o art. 122 lista os bens depreciáveis). O certo é o **art. 123, §§ 1º e 2º** (= RIR, art. 319): ajuste proporcional quando o bem entra no curso do período, e quota mensal "dispensado o ajuste da taxa para os bens postos em funcionamento ou baixados no curso do mês". O início é o art. 121, § 2º (= RIR, art. 317, § 2º). |
| 10 | Divergência contábil × fiscal no art. 123, § 3º, e no art. 124, § 4º ("adição ou exclusão") | O art. 123, § 3º, trata de minas e florestas. O art. 124, § 4º, só prevê **exclusão** quando a quota contábil é menor, com registro na Parte B do e-Lalur e do e-Lacs. O § 5º manda adicionar depois de atingir o custo. |
| 11 | Anexo III com "mais de 3.000" códigos e alterado pelas INs 1.749, 1.844, 1.884, 2.039 e 2.152 | São **220 linhas com prazo** (por posição NCM de 4 dígitos, algumas subposições) em 23 capítulos. O histórico oficial do ato mostra só a **retificação de 13/04/2017** no anexo. As INs alteradoras do ato são 1.881, 1.925, 1.942, 2.161, 2.201, 2.235, 2.281, 2.296, 2.315 e 2.343, e nenhuma toca o anexo nem os arts. 121 a 124. |
| 12 | Amostra: 8429 com 10 anos, 8480 com 5 anos, 8471.30.12 e 8517.12 | 8429 tem **4 anos/25%**; 8480 tem **3 anos/33,3%**; 8471.30.12 e 8517.12 **não existem** no anexo. |
| 13 | Lei 14.871: vale até 31/12/2025, e só para máquinas | O art. 2º vale até 31/12/2025 (confirmado). O **art. 2º-A**, com a redação da Lei 15.348/2026, cobre navios-tanque e embarcações de apoio com contrato até 31/12/2026 e operação a partir de 01/01/2027. |
| 14 | Os turnos exigem cartão de ponto, boletins etc. | Não está no RIR nem na IN 1.700. É prática, sem fonte. |
| 15 | Anexo III só em HTML | O anexo vem como HTML embutido (base64) no JSON da API da Receita. Foi extraído para `docs/fontes/depreciacao/anexo3.csv`. |

## O que está confirmado (texto lido)

- **Quota:** taxa anual × custo de aquisição (RIR, art. 319; IN, art. 123).
- **Início:** quando o bem é instalado, posto em serviço ou em condições de produzir (RIR, art. 317,
  § 2º; IN, art. 121, § 2º). Para edifícios: na conclusão e no início da utilização (RIR, art. 318,
  I, a).
- **Proporcionalidade:** ajuste proporcional para bem acrescido ou baixado no período. Na quota
  mensal, o mês de entrada não é ajustado (RIR, art. 319, §§ 1º e 2º). Isso combina com o
  parâmetro `meses` da `DepreciacaoFiscal`. Nenhuma norma trata de arredondamento.
- **Limite:** o acumulado não passa do custo de aquisição (RIR, art. 317, § 3º; IN, art. 121,
  § 3º). Já está implementado.
- **Não depreciáveis:** terrenos, imóveis não usados na produção, bens que se valorizam e bens com
  exaustão (RIR, art. 318, parágrafo único).
- **Bens usados:** o maior prazo entre metade da vida útil do bem novo e o restante da vida útil
  desde a primeira instalação (RIR, art. 322).
- **Turnos:** só para bens móveis. Os coeficientes são 1,0, 1,5 e 2,0 para 1, 2 e 3 turnos de 8 h
  (RIR, art. 323; Lei 3.470/1958, art. 69).
- **Conjunto sem especificação:** usa a taxa do bem de maior vida útil (RIR, art. 320, § 3º; IN,
  art. 124, § 3º).
- **Notas do Anexo III:**
  - (1) fornos para vidro (8417): 3 anos, 33,3%;
  - (2) máquinas, equipamentos e instalações da indústria química: 5 anos, 20%;
  - (3) partes e acessórios só depreciam depois de incorporados.
- **Lei 14.871/2024:** até 50% no ano da instalação e até 50% no ano seguinte (art. 2º, § 3º).
  Calculada antes dos coeficientes de turnos (§ 10). Não vale para edifícios e terrenos (§ 2º).
  Regulamentada pelo Decreto 12.175, de 11/09/2024, com a lista de atividades em anexo.
- **Outros regimes no RIR (vigência atual não conferida):**
  - atividade rural, integral no ano (art. 325);
  - P&D da Lei 11.196, integral no ano (art. 326);
  - veículos de carga da Lei 12.788/2013, taxa × 3 (art. 328);
  - Sudene e Sudam, para bens adquiridos até 31/12/2018 (art. 329).

## Problemas do próprio Anexo III oficial (afetam embutir a tabela)

- 8517 (telefonia): prazo 5 anos e taxa "**0%**", erro evidente; pela vida útil, seria 20%.
- 8905 (barcos-faróis, dragas): prazo 20 anos e taxa "**%**", sem número; pela vida útil, seria 5%.
- 3926.90 aparece duas vezes.
- Alguns valores vêm como "20 %", com espaço.
- A tabela usa posições NCM de 2017. Bens de NCM criados ou renumerados depois não aparecem nela.

### Conferência do 8517 e do 8905 (29/10/2026)

| NCM | IN SRF 162/1998, Anexo I (PDF da Receita) | IN 1.700/2017, DOU de 16/03/2017 | Retificação, DOU de 13/04/2017, seção 1, p. 53 | HTML compilado da Receita (hoje) | Valor a adotar |
|---|---|---|---|---|---|
| 8517 | 5 anos, "0 %" | 5 anos, "0%" | "Onde se lê: … 5 \| 0%" → "**Leia-se: … 5 \| 20%**" | 5 anos, "0%" (a retificação não foi aplicada) | **20%, confirmado** pela retificação oficial |
| 8905 | 20 anos, "%" (sem número) | 20 anos, "%" | Não trata | 20 anos, "%" | **5%, calculado** como `1 / 20`; sem correção oficial |

- **8517:** o erro vem de 1998 e foi copiado para 2017. A RFB o corrigiu na retificação de
  13/04/2017 (idAto 82103), mas o anexo compilado no site continua com "0%". O valor oficial é 20%.
- **8905:** a taxa falta desde 1998 e nunca foi corrigida. O prazo de 20 anos aparece nas duas
  normas. As demais embarcações de 20 anos (8901 a 8904 e 8906) têm 5%. A taxa sai do prazo, que é o
  dado legal (IN 1.700, art. 124, § 1º). Fica registrada como divergência.
- Fontes guardadas em `docs/fontes/depreciacao/`: `retificacao-onde-se-le.html`,
  `retificacao-leia-se.html`, `in1700-retificacao-2017-04-13.json`, `in-srf-162-1998-anexo-I.pdf`,
  `in-srf-162-1998-anexo-II.pdf`. O PDF de 1998 foi baixado pela rota
  `api/consulta-externa/ato/15004/anexo/36085`.

## Implicações para a biblioteca

1. **`DepreciacaoFiscal`:** o cálculo atual está de acordo com as normas. Falta corrigir a doc. Hoje
   ela cita a "IN RFB 1.700/2017, arts. 123 e 124" e diz que os coeficientes estão "ainda não
   conferidos". Deve passar a citar o RIR, art. 323, e a Lei 3.470, art. 69, conferidos, e o RIR,
   art. 319, § 2º, para a quota mensal.
2. **Tabela embutida:** dá para embutir as 220 linhas a partir do CSV, com teste que compara com o
   HTML oficial. Antes é preciso decidir o que fazer com 8517 e 8905 (taxa errada no original). A
   sugestão é derivar a taxa de `1 / prazo` e registrar a divergência com a fonte.
3. **Possíveis funções novas:**
   - vida útil de bem usado (RIR, art. 322);
   - Lei 14.871 (50% + 50%, antes dos turnos).
