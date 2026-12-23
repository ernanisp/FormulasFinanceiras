# Achados da auditoria de 29/10/2026

> Commit auditado: `28d99cc` (`fase-7/documentacao`). Números de linha valem para esse commit;
> se o arquivo mudou, procure pelo nome do método.
>
> Classificação: **Fato** (visto no código, configuração, teste ou documento), **Reproduzido**
> (comportamento errado demonstrado por execução), **Risco**, **Hipótese**, **Melhoria**.
> Prioridade: P0 crítico, P1 alto, P2 médio, P3 baixo, P4 oportunidade. Esforço: P (horas),
> M (1–2 dias), G (mais).

## Índice

| ID | Prio. | Classe | Título |
|---|---|---|---|
| [C-01](#c-01) | P1 | Risco | Trabalho só no disco local, sem remote de cópia |
| [C-02](#c-02) | P2 | Reproduzido | `TaxaSeriePorValorPresente` errada sem aviso com 0 < n < 1 |
| [C-03](#c-03) | P2 | Reproduzido | `TIR`/`XTIR`/`CET` lançam `ArithmeticException` |
| [C-04](#c-04) | P2 | Fato | Testes de robustez não alcançam métodos com `ReadOnlySpan` |
| [C-05](#c-05) | P2 | Risco | Regra `a-potencia-exata` do golden master larga demais |
| [C-06](#c-06) | P2 | Risco | CET sem exemplo com várias parcelas |
| [C-07](#c-07) | P2 | Fato | Calendário ANBIMA limitado a 2025–2030 |
| [C-08](#c-08) | P2 | Hipótese | IN RFB 2.296/2025 (base do JCP) não considerada |
| [C-09](#c-09) | P2 | Fato | `convencoes.md` descreve comportamento que mudou |
| [C-10](#c-10) | P2 | Fato | Fontes primárias fora do Git, mas citadas |
| [C-11](#c-11) | P3 | Reproduzido | `VPL` vaza `DivideByZeroException`/`OverflowException` crus |
| [C-12](#c-12) | P3 | Reproduzido | `TabelaSAC` com arredondamento grosseiro dá saldo negativo |
| [C-13](#c-13) | P3 | Reproduzido | `TributarResgate` rejeita 0 dia; `ImpostoDeRendaRegressivo` aceita |
| [C-14](#c-14) | P3 | Fato | Mensagens em inglês e tipos de exceção inconsistentes |
| [C-15](#c-15) | P3 | Fato | Séries crescentes rejeitam i = g, embora o limite exista |
| [C-16](#c-16) | P3 | Fato | Inconsistências de nome, tipo e ordem na API pública |
| [C-17](#c-17) | P3 | Fato | Documentação de estado desatualizada ou contraditória |
| [C-18](#c-18) | P3 | Fato | Pendências de distribuição (CI, Source Link, links, `DiagnosticId`) |
| [C-19](#c-19) | P3 | Risco | Lacunas e testes circulares na suíte |

---

### C-01
**Trabalho só no disco local, sem remote de cópia** · Operacional · P1 · Risco

- **Evidência:** `git remote -v` lista só `upstream` (srbrettle). `git rev-list --count master..fase-7/documentacao` = 69. Nenhum remote do fork `ernanicl/...`.
- **Impacto:** perda total de cerca de um mês de trabalho se o disco falhar.
- **Recomendação:** decidir o repositório definitivo e fazer o push; até lá, `git bundle create` de todas as branches num local fora da máquina.
- **Esforço:** P. **Dependências:** decisão D-2. **Validação:** `git ls-remote` no destino lista as branches.

### C-02
**`TaxaSeriePorValorPresente` devolve taxa errada sem aviso com 0 < n < 1** · Matemática · P2 · Reproduzido

- **Evidência:** `TaxaSeriePorValorPresente(1m, 0m, 0.5m, valorFuturo: 100m)` devolve **100**; o certo é 100^(1/0,5) − 1 = **9999** (com a taxa devolvida, `ValorPresente(100, taxa, 0,5)` dá 9,95, não 1). Com n = 0,9 e VF = 10 devolve 10, o certo é 11,915.
- **Causa:** [Internos/TaxaDeSerie.cs:39](../../../src/FormulasFinanceiras/Internos/TaxaDeSerie.cs#L39) usa `alto = (pmt + vf) / (vp − limite)`. A justificativa do remarks (linhas 14–15) supõe VF·(1+i)^−n < VF/i, que só vale para n ≥ 1. Com n < 1 a raiz fica acima de `alto`, a bisseção converge para a borda e nada confere o resíduo.
- **Afetados:** `MatematicaFinanceira.TaxaSeriePorValorPresente` (aceita n > 0). `RendaFixa.TaxaAoVencimento` usa `int numeroPeriodos ≥ 1` e não é afetada.
- **Recomendação:** (a) exigir n ≥ 1, ou (b) dobrar `alto` até `Valor(alto) ≤ vp`; em qualquer caso, conferir o resíduo no fim e lançar `ArgumentException` se não zerar. Depende da decisão D-4.
- **Esforço:** P. **Validação:** teste vermelho → verde com os dois casos acima; propriedade de ida e volta com n fracionário.

### C-03
**`TIR`/`XTIR`/`CET` lançam `ArithmeticException` fora do contrato** · Matemática / robustez · P2 · Reproduzido

- **Evidência:** fluxos `[-100, 3 × 78, -50]` (80 valores): `TIR(fluxos, -0,99m)` e `TIR(fluxos, 50m)` lançam `ArithmeticException: Function does not accept floating point Not-a-Number values`. Fluxos `[-1000, 10 × 70, -5]`: `TIR(fluxos, 5m)` e `TIR(fluxos, -0,999m)` idem, embora `TIR(fluxos)` (chute 0,1) ache a raiz.
- **Causa:** em `ResolverTaxa`, [AnaliseInvestimentos.cs:248](../../../src/FormulasFinanceiras/AnaliseInvestimentos/AnaliseInvestimentos.cs#L248), `Math.Sign(valorAnterior) != Math.Sign(valorAtual) && !double.IsNaN(valorAtual)` avalia `Math.Sign(NaN)` antes do teste de NaN. Em fluxos longos, `Valor(-0,999999)` dá ∞ − ∞ = NaN; a bisseção interna (linhas 252–263) também chama `Math.Sign` sem proteção.
- **Impacto:** a TIR é função central; com chute diferente do padrão ou quando Newton falha, o chamador recebe exceção não documentada e em inglês, em vez da taxa ou de `ArgumentException`.
- **Recomendação:** pular pontos NaN/∞ na grade (avançar `anterior` só para pontos finitos) e tratar NaN na bisseção. Não mudar a raiz escolhida nos casos que hoje funcionam.
- **Esforço:** P. **Validação:** teste com os fluxos acima e chutes −0,999, −0,99, 5 e 50; os testes de `TirTests` e as propriedades VPL(TIR) = 0 continuam verdes.

### C-04
**Testes de robustez não alcançam métodos com `ReadOnlySpan`** · Testes · P2 · Fato

- **Evidência:** [RobustezDeArgumentosTests.cs:14](../../../tests/FormulasFinanceiras.Testes/Propriedades/RobustezDeArgumentosTests.cs#L14) e linhas 24–28, 46–49 excluem os métodos com Span (reflexão não os chama). Os 60 "casos" geram só 12 combinações distintas (linhas 35–42, 80: `(s*7+p*3)%12`, `s%3`, `s%2`). O comentário da linha 13 diz que só aceita `OverflowException` com estouro real, mas a linha 87 aceita qualquer uma. As propriedades usam n de 1 a 60 e taxa ≥ −5% (`PropriedadesTests.cs:18-21`).
- **Impacto:** é o motivo de C-03 e C-11 terem passado despercebidos.
- **Recomendação:** testes de borda explícitos (sem reflexão) para `VPL`, `TIR`, `TIRM`, `XVPL`, `XTIR`, `CET`, `Payback*`, `FatorAcumuladoCDI`, `IOFCreditoParcelado`, `AntecipacaoDeRecebiveis`, `DurationMacaulay`, `Convexidade`, `Volatilidade`, `Beta`, `Covariancia`, `Correlacao`, `TabelaPrice`, `TabelaSAC`; corrigir o gerador de combinações; alinhar comentário e código do `OverflowException`.
- **Esforço:** M. **Validação:** os novos testes falham antes de C-03/C-11 e passam depois.

### C-05
**Regra `a-potencia-exata` do golden master larga demais** · Testes · P2 · Risco

- **Evidência:** [Divergencias.cs:38](../../../tests/FormulasFinanceiras.Testes/Caracterizacao/Divergencias.cs#L38) (`1e-9m`) e linhas 135–138: aceita qualquer método marcado `ViaDouble` com diferença relativa ≤ 1e-9, não só os que passaram a usar potência inteira. A tolerância geral é 1e-12 (`GoldenMasterTests.cs:23`). A contagem de casos por regra só é impressa (`GoldenMasterTests.cs:108,114`). A regra `c-excecao-generica-vira-argument-exception` não confere o parâmetro (`Divergencias.cs:95-96`).
- **Impacto:** uma regressão numérica menor que 1e-9, ou uma exceção nova num caso já coberto por regra, passa em silêncio.
- **Recomendação:** restringir a regra aos métodos que de fato trocaram `Math.Pow` por potência exata (lista explícita); gravar a contagem esperada por regra e falhar se mudar.
- **Esforço:** P. **Validação:** mutação manual (alterar o 12º dígito de uma fórmula) faz o golden master falhar.

### C-06
**CET sem exemplo com várias parcelas** · Testes / regulatório · P2 · Risco

- **Evidência:** `CreditoRegulatorioTests.cs:15-46` só tem fluxo único em um ano. A sonda calculou `CET` = 0,4151 para 1000 recebidos e 12 parcelas mensais de 100 a partir de 15/01/2025, sem referência independente.
- **Recomendação:** acrescentar exemplo publicado pelo BCB (calculadora do cidadão ou material da Res. CMN 4.881) ou caso conferido no Excel com `XTIR` e o mesmo arredondamento.
- **Esforço:** P. **Validação:** valor externo citado no teste.

### C-07
**Calendário ANBIMA limitado a 2025–2030** · Funcionalidade · P2 · Fato

- **Evidência:** `CalendarioAnbima.PrimeiroAno = 2025`, `UltimoAno = 2030`; `DiasUteis(30/12/2024, 03/01/2025)` e `DiasUteis(30/12/2030, 03/01/2031)` lançam `ArgumentOutOfRangeException`.
- **Impacto:** não conta du até o vencimento de NTN-B 2035/2045/2060 nem datas históricas. As funções do Tesouro recebem `du`, então há contorno.
- **Recomendação:** depende da decisão D-3. A regra de feriados já é calculada (Páscoa); o limite superior é decisão de conferência, o inferior protege o feriado de 20/11 (nacional só desde a Lei 14.759/2023).
- **Esforço:** M. **Validação:** conferir o ano estendido contra a planilha de feriados da ANBIMA.

### C-08
**IN RFB 2.296/2025 (base do JCP) não considerada** · Regulatório · P2 · Hipótese

- **Evidência:** fonte secundária (Tagd Law) diz que a IN RFB 2.296, de 04/12/2025, restringiu os lucros acumulados aptos para o JCP. `grep` por "2.296"/"2296" no repositório não acha nada. `Contabil.LimiteJurosSobreCapitalProprio` recebe `lucrosAcumulados` como parâmetro.
- **Recomendação:** baixar e ler a IN na API da Receita (método em `parametros-regulatorios.md`). Se confirmar: citar no XML doc de `LimiteJurosSobreCapitalProprio` e no item 14 do PARAMETROS. Não mudar a fórmula sem a leitura.
- **Esforço:** P. **Validação:** citação do artigo lido.

### C-09
**`convencoes.md` descreve comportamento que mudou** · Documentação · P2 · Fato

- **Evidência:**
  - `convencoes.md:54` diz "Tesouro e CDI saem em decimal cheio, sem os truncamentos da STN e da B3 (ainda a conferir)". Falso desde 15/10/2026 (código em `RendaFixa.Tesouro.cs`, CHANGELOG, README).
  - `convencoes.md:27-28` e `estado-do-projeto.md:63` dizem que a contagem de dias do IR não foi confirmada; `estado-do-projeto.md:197` diz que está fechada pelo CTN, art. 210.
  - `convencoes.md:44-46` diz que o arredondamento "não tem padrão"; o padrão de `TabelaPrice`/`TabelaSAC` é `PoliticaArredondamento.Nenhuma`. O que não tem padrão é o *modo* quando se pede arredondamento.
  - `convencoes.md:69` diz que `OverflowException` só aparece em estouro; `MatematicaDecimal.cs:93` também a lança para NaN.
- **Esforço:** P. **Validação:** leitura cruzada com o código.

### C-10
**Fontes primárias fora do Git, mas citadas** · Rastreabilidade · P2 · Fato

- **Evidência:** a pasta local de saídas das conferências (11 MB: PDFs da STN e da B3, conferências de depreciação, EBITDA e JCP, `verif_stn.py`) aparece como não rastreado e não está no `.gitignore`. É citado por `estado-do-projeto.md:213`, `parametros-regulatorios.md:340` e `Testes/Nucleos/DepreciacaoRfbTests.cs:17`.
- **Impacto:** quem clonar perde a prova das conferências; risco de `git add .` acidental.
- **Recomendação:** decisão D-6. Sugestão: mover as conferências (`.md`) para `docs/fontes/` e versionar; PDFs só se a licença permitir redistribuição (documentos públicos da STN/B3), senão registrar URL e hash SHA-256.
- **Esforço:** P.

### C-11
**`VPL` vaza `DivideByZeroException`/`OverflowException` crus** · Robustez · P3 · Reproduzido

- **Evidência:** `VPL(0m, 30 × [1m], -0,99m)` → `DivideByZeroException`; `VPL(0m, 40 × [1m], 10m)` → `OverflowException` com mensagem padrão em inglês. `ValorPresente(1m, 10m, 40m)` dá a mensagem pt-BR do `MatematicaDecimal`.
- **Causa:** [AnaliseInvestimentos.cs:43](../../../src/FormulasFinanceiras/AnaliseInvestimentos/AnaliseInvestimentos.cs#L43) acumula `fatorAcumulado *= 1 + taxa` sem o tratamento do `MatematicaDecimal` (subfluxo para 0 → divisão por zero).
- **Recomendação:** detectar fator zero ou estouro e lançar `OverflowException` com a mensagem pt-BR padrão; documentar no `<exception>`.
- **Esforço:** P. **Validação:** teste com os dois casos.

### C-12
**`TabelaSAC` com arredondamento grosseiro dá saldo negativo** · Matemática · P3 · Reproduzido

- **Evidência:** `TabelaSAC(100m, 0,01m, 40, Arredondar(0, AwayFromZero))`: amortização 3 × 39 = 117 > 100; saldo mínimo −17 e última parcela −17. Com 2 casas acontece quando valor/n cai em meio centavo arredondado para cima (ex.: 1,00 em 200 parcelas).
- **Recomendação:** limitar a amortização ao saldo restante (a linha em que o saldo zera encerra a amortização) ou rejeitar a combinação. Avaliar o mesmo em `TabelaPrice` (parcela arredondada para cima com n grande).
- **Esforço:** P. **Validação:** propriedade "saldo nunca negativo e soma das amortizações = principal" com política de 0 e 2 casas.

### C-13
**`TributarResgate` rejeita 0 dia; `ImpostoDeRendaRegressivo` aceita** · Consistência · P3 · Reproduzido

- **Evidência:** `TributarResgate(1000m, 1000m, 0)` lança `ArgumentOutOfRangeException` (vem de `AliquotaIOFRegressivo`, que exige ≥ 1, `RendaFixa.Tributacao.cs:168`); `ImpostoDeRendaRegressivo(10m, 0)` devolve 2,25.
- **Recomendação:** decidir o resgate no mesmo dia (sem rendimento → IOF 0; com rendimento, o anexo do Decreto 6.306 não tem a linha) e alinhar. Opção conservadora: `TributarResgate` aceita 0 dia e devolve IOF 0 quando não há rendimento, lançando só se houver rendimento.
- **Esforço:** P.

### C-14
**Mensagens em inglês e tipos de exceção inconsistentes** · API · P3 · Fato

- **Evidência:** 14 chamadas `ArgumentOutOfRangeException.ThrowIf*` com mensagem do framework: `Bancario.Regulatorio.cs:75,113,143,181`; `RendaFixa.Tesouro.cs:107-189` e `424-426`; `RendaFixa.Tributacao.cs:68,168`; `TabelaAmortizacao.cs:60-61`. NaN vira `OverflowException` (`MatematicaDecimal.cs:93`). `PoliticaArredondamento.Arredondar` aceita `MidpointRounding` inválido e só falha no `Math.Round`.
- **Recomendação:** trocar por métodos do `Validar` (criar sobrecarga `int` se faltar); validar o enum em `Arredondar`. Mudar NaN para `ArgumentOutOfRangeException` é quebra de contrato — decidir junto com D-1.
- **Esforço:** P.

### C-15
**Séries crescentes rejeitam i = g, embora o limite exista** · Matemática · P3 · Fato

- **Evidência:** `ValorPresenteSerieCrescente(110m, 0,1m, 0,1m, 5m)` lança `ArgumentException`; o limite é n·P1/(1+i) = 500, e `i = g + 1e-20` já devolve 500,0000005. A biblioteca devolve o limite na taxa zero das séries uniformes (decisão aprovada 4b).
- **Afetados:** `ValorPresenteSerieCrescente`, `ValorFuturoSerieCrescente` (limite n·P1·(1+i)^(n−1)), `PrimeiroPagamentoSerieCrescentePorValorPresente`, `PrimeiroPagamentoSerieCrescentePorValorFuturo`.
- **Recomendação:** decisão D-5.
- **Esforço:** P.

### C-16
**Inconsistências de nome, tipo e ordem na API pública** · API · P3 · Fato

- Siglas: `VnaProjetadoLFT`, `CompararCdbELci`/`ComparacaoCdbLci` × `FatorAcumuladoCDI`, `PrecoLTN`, `IOFCredito`; `ImpostoDeRendaRegressivo` × `IRJurosSobreCapitalProprio`.
- Direção do nome: `TaxaEfetivaDeNominal` (destino primeiro) × `TaxaOverParaEfetiva` (origem primeiro).
- Ordem: taxa por último em `VPL(investimentoInicial, fluxos, taxaDesconto)` e primeiro em `XVPL(taxaAnual, fluxos, datas)`; `VPL` separa o investimento, `TIR`/`XTIR`/`Payback` o recebem nos fluxos.
- Tipos: `ParcelaPrice(decimal numeroParcelas)` × `TabelaPrice(int)`; `DepreciacaoSomaDosDigitos(decimal vidaUtil, decimal periodo)` × `...Duplo(decimal, int)` × `...ComTrocaParaLinear(int, int)`; dias como `decimal` (`TaxaOverParaEfetiva`, `TaxaEfetivaDeAntecipacao`, `RentabilidadeAnualizadaSimples`) e `int` (`PrecoLTN`, `IOFCredito`, `AliquotaIRRegressivo`).
- Parâmetros: `valorFace` × `valorNominal` × `valorDeFace`; `taxaPorPeriodo` × `taxa`; `numeroPeriodos` × `prazo`.
- Validação de irmãs: `ParcelaPrice` aceita `valorFinanciado ≤ 0`; `TabelaPrice` rejeita.
- `ReadOnlySpan<T>` não aceita `List<T>`/LINQ sem `.ToArray()`; não está documentado.
- **Recomendação:** decisão D-1. Se for padronizar, fazer antes do 2.0.0 estável e numa etapa só. A nota sobre `ReadOnlySpan` no GUIA-DE-USO é independente e pode entrar já.
- **Esforço:** M (com decisão).

### C-17
**Documentação de estado desatualizada ou contraditória** · Documentação · P3 · Fato

- `estado-do-projeto.md:113` "núcleos pt-BR (internal)" — são públicos (a l.96 diz isso); `:112` e `:158-159` dão o namespace `srbrettle.FinancialFormulas`, o real é `FormulasFinanceiras.Compatibilidade`; `:166-167` trata `BaseDias` como internal (é público).
- `:132` manda `git checkout fase-3/modernizacao`; `:46` fala em "duas branches" (são seis).
- Cobertura: `:150` 99,5%/95% × `CHANGELOG.md:40` 98,9%/96,5% × medida em 29/10: 99,14%/96,48%. `:144` diz "verificado em 25/09".
- `:3` "17 funções sem regra legal" — o commit 3046da0 tem 16 públicas.
- `:41` lista "SACRE" na Fase 4 — não implementado.
- README, tabela "O que tem": faltam WACC, duration, convexidade, volatilidade, Sharpe, Beta, JCP, SDA/BDD/BDV, covariância, correlação.
- 133 de 233 funções públicas não aparecem em nenhum documento (o XML doc as cobre).
- `parametros-regulatorios.md:39`, título "(fim da Fase 7)" velho.
- CHANGELOG fora do Keep a Changelog: dois blocos "Adicionado", "Corrigido (Fase 6)" depois de "Pós-Fase 7".
- **Esforço:** M.

### C-18
**Pendências de distribuição** · Infraestrutura · P3 · Fato

- CI (`ci.yml:5`) dispara em `main`/`master`; não existe `main` e o `master` local é o do upstream. Push das branches de fase não roda o CI.
- `RepositoryUrl`/`PackageProjectUrl` ausentes no csproj; sem remote `origin`, o Source Link do SDK não tem URL.
- Links do README relativos (`docs/...`, `LICENSE`): quebram no nuget.org.
- `[Obsolete]` sem `DiagnosticId`/`UrlFormat`: tudo sai como CS0618; quem usa `TreatWarningsAsErrors` não consegue suprimir só a migração. XML doc da compatibilidade ainda em inglês.
- `FinancialFormulas.png` na raiz não é usado (sem `PackageIcon`).
- **Dependências:** decisão D-2. **Esforço:** P.

### C-19
**Lacunas e testes circulares na suíte** · Testes · P3 · Risco

- Circulares: `ApiNovaTests.cs:69,70,87,103,111` comparam a API nova com o wrapper que chama a própria API nova; o oráculo `BdvPeriodoAPeriodo` (`FuncoesDoExcelTests.cs:~270-293`) chama `Contabil.DepreciacaoSaldoDecrescenteDuplo`; `CreditoRegulatorioTests.cs:112` transcreve a fórmula da implementação.
- Oráculos da mesma família: `TaxaOverEDescontosTests.cs:14,28` e `MatematicaDecimalTests.cs:79,92-93` comparam com `Math.Pow`/`Math.Log`.
- Asserções fracas: só "> 0" em `CreditoRegulatorioTests.cs:46`, `FuncoesDoExcelTests.cs:254`, `PaybackDepreciacaoIndicesTests.cs:54`, `RendaFixaBrasilTests.cs:140-141`, `TaxaValuationERiscoTests.cs:54,106-107`; faixa de R$ 0,10 em `TabelasAmortizacaoTests.cs:41` quando o valor exato é calculável; `PropriedadesTests.cs:153` aceita R$ 10 em 100 mil.
- Propriedades sem shrinking (laço próprio sobre `gen.Generate`, `PropriedadesTests.cs:31-41`); faltam TIRM, descontos, composição do fator CDI, duration, VPL decrescente na taxa, efetiva ↔ nominal, over ↔ efetiva.
- Exemplos do README e do GUIA-DE-USO (19 blocos) não são executados; o regex de `ExemplosDaDocumentacaoTests.cs:58` não aceita separador de milhar; 3 exemplos do XML são pulados (`AnaliseInvestimentos.cs:129,156`, `Bancario.Regulatorio.cs:137`).
- `ValidacaoTests.cs:31` espera `ParamName = "passivoCirculante"` para `CalcCurrentRatio(currentAssets, currentLiabilities)`.
- **Esforço:** M.

---

## Matriz de riscos

Probabilidade e impacto são **estimativas** do auditor, não medições.

| Risco | Tipo | Prob. | Impacto | Evidência | Mitigação |
|---|---|---|---|---|---|
| Perda do trabalho local | Operacional | Baixa | Muito alto | C-01 | Push ou bundle |
| Taxa errada silenciosa em prazo < 1 | Matemático | Baixa | Alto | C-02 | Validar ou ampliar intervalo + resíduo |
| Exceção inesperada na TIR/CET | Matemático | Média | Médio | C-03 | Tratar NaN |
| Regressão numérica não detectada | Testes | Média | Médio | C-04, C-05, C-19 | Testes de borda, regra mais estreita |
| Norma muda sem atualização (IR, JCP, IOF, EBITDA 2027) | Regulatório | Média | Alto | REVISAO, situação regulatória | Revisão periódica do PARAMETROS; parâmetros obrigatórios já reduzem o impacto |
| Base do JCP divergente da IN 2.296 | Regulatório | Média | Médio | C-08 | Ler a IN |
| Calendário insuficiente para títulos longos | Funcional | Alta (para quem usar NTN-B longa) | Médio | C-07 | Estender horizonte |
| Usuário confia em doc errada (CONVENCOES) | Documentação | Média | Médio | C-09 | Corrigir |
| Prova regulatória perdida no clone | Rastreabilidade | Alta | Baixo/médio | C-10 | Versionar fontes |
| Quebra de API depois do 2.0 estável | Compatibilidade | Média | Alto | C-16 | Decidir antes de publicar |

## Apêndice — métodos públicos sem teste direto

Levantamento por busca de `Classe.Metodo` em `Testes/**/*.cs` (sobrecargas não distinguidas).

**Com golden master (via wrapper) e exemplo do XML conferido**

- MatematicaFinanceira: CapitalJurosSimples, FatorValorFuturo, FatorValorPresenteSerie, JurosCompostos, JurosSimples, NumeroPeriodosSeriePorValorFuturo, NumeroPeriodosSeriePorValorPresente, PagamentoAntecipadoPorValorFuturo, PagamentoPorValorFuturo, PrazoJurosSimples, RegraDos72, RetornoAcumulado, TaxaJurosSimples, TaxaParaDobrarRegraDos72, TempoDuplicacaoJurosSimples, ValorFuturoSerieAntecipada, ValorFuturoSerieCapitalizacaoContinua, ValorFuturoSerieUniforme, ValorPresentePerpetuidade, ValorPresentePerpetuidadeCrescente, ValorPresenteSerieAntecipada, ValorPresenteSerieCrescente.
- Bancario: ComprometimentoDeRenda, EmprestimosSobreDepositos, IndiceEficiencia, LTV, ParcelaPrice, RAROC, SaldoDevedor.
- Contabil: AtivoTotal, DepreciacaoLinear, DepreciacaoSaldoDecrescente, DepreciacaoUnidadesProduzidas, EBIT, EBITDA, LucroBruto, LucroLiquido, LucroOperacional, MargemContribuicaoUnitaria, PassivoTotal, PatrimonioLiquido, ValorContabil.
- IndicadoresFinanceiros: AtivoSobreReceita, CapitalCirculanteLiquido, CicloFinanceiro, CoberturaDeJuros, EndividamentoGeral, EndividamentoLongoPrazoSobrePL, FluxoCaixaOperacionalSobreDivida, GiroAtivo, GiroContasReceber, GiroEstoque, IndiceCoberturaServicoDivida, IndiceLiquidezCorrente, IndiceLiquidezImediata, IndiceLiquidezSeca, MargemBruta, MargemLiquida, MargemOperacional, MultiplicadorAlavancagem, ParticipacaoCapitalTerceiros, PrazoMedioPagamento, PrazoMedioRecebimentoPorGiro, ROA, ROE, ROI, RetornoSobreAtivoLiquido.
- AnaliseInvestimentos: FluxoCaixaLivreAcionista, FluxoCaixaLivreEmpresa, PaybackDescontadoFluxoConstante, ValorAnualUniformeEquivalente.
- Acoes: CAPM, CoberturaDividendos, DividendYield, DividendoPorAcao, GanhoCapital, IndiceRetencao, LPADiluido, LucroEstimado, LucroEstimadoPorMargem, ModeloGordon, Payout, PrecoSobreLucro, PrecoSobreReceita, PrecoSobreValorPatrimonial, RetornoPeriodo, RetornoTotal, RetornoTotalEmValor, RetornoTotalPorComponentes, TaxaCrescimentoSustentavel, TaxaRetornoExigida, VPA.
- MercadoFinanceiro: PremioRisco, SpreadCompraVenda, TaxaInflacao, TaxaReal, ValorCota.

**Só golden master (sem teste direto e sem exemplo com valor)**

- MatematicaFinanceira: FatorValorPresente, MediaGeometricaRetornos, NumeroPeriodos, PrimeiroPagamentoSerieCrescentePorValorFuturo, PrimeiroPagamentoSerieCrescentePorValorPresente, TempoDuplicacao, TempoDuplicacaoCapitalizacaoContinua, ValorFuturoCapitalizacaoContinua, ValorFuturoSerieCrescente, ValorPresenteCapitalizacaoContinua.
- RendaFixa: RendimentoCorrente, TaxaAoVencimentoAproximada, TaxaEquivalenteTributada, TaxaZeroCupom.

**Sem wrapper nem teste direto**

- `RendaFixa.ValorPresenteDiasUteis` (só indireto, via `PrecoTituloComCupons`).
- `MatematicaFinanceira.VariacaoPercentual` (indireto via `Acoes.GanhoCapital` e `MercadoFinanceiro.TaxaInflacao`; exemplo do XML).

Observação: o golden master passa pelos wrappers e por isso só testa os valores padrão dos
parâmetros novos (ex.: `FinancialFormulas.cs:99` fixa `BaseDias.Corridos365`).
