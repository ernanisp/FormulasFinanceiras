# Estado do projeto — FormulasFinanceiras

> Ponto de retomada. Última atualização: 30/10/2026. As 7 fases estão aprovadas e integradas na `main` do repositório `ernanisp/FormulasFinanceiras`. Depois delas, os remarks, o calendário até 2099 e a tabela de depreciação da RFB entraram com as pesquisas regulatórias, e 16 funções sem regra legal (taxa de série, WACC, duration, risco e valuation), os juros sobre capital próprio e 10 funções do Excel em 29/10/2026. A auditoria técnica de 29/10/2026 foi executada em 7 etapas (`docs/interno/auditoria/plano-evolucao.md`). Falta publicar o pacote (ver "Próximo passo").
> Leia primeiro este arquivo e depois `docs/interno/analise.md` (decisões e plano completo).

## Objetivo

Transformar a biblioteca MIT de fórmulas financeiras de Scott Brettle
(`srbrettle/Financial-Formulas-Library-.NET-Standard`, pacote `FinancialFormulas 1.3.1`) numa
biblioteca pt-BR para uso no Brasil, com estes objetivos:

- API e documentação em português;
- .NET 10 e C# 14, com ganhos de desempenho medidos;
- precisão `decimal` e validação de argumentos;
- nenhum duplicado;
- funções brasileiras: Price/SAC, CET, IOF, CDI, Tesouro, IR regressivo e depreciação RFB.

O trabalho segue um prompt de 7 fases. As Fases 1 e 2 exigiam parar e esperar aprovação ao fim.

### Regras do trabalho (valem para todas as fases)

- Manter o aviso MIT do código original e o crédito ao autor. A biblioteca é LGPL-3.0-or-later.
- **Nunca inventar regra legal ou fiscal.** Cada valor regulatório cita a norma de onde vem ou fica
  marcado `// A CONFIRMAR` e listado no relatório. Sem números mágicos.
- Toda mudança de resultado numérico entra com um teste que falhava antes, uma explicação e a
  fonte do valor correto.
- Nunca regravar o golden master para "fazer passar". Divergência entra só como regra em
  `tests/FormulasFinanceiras.Testes/Caracterizacao/Divergencias.cs`.
- Commits pequenos, em Conventional Commits e em pt-BR, sem trailer `Co-authored-by` de IA.
- Push, PR, release ou publicação só com confirmação explícita do usuário.
- A entrega de cada fase traz: o que foi feito, os arquivos, a saída do `dotnet build` e do
  `dotnet test`, as fórmulas cujo resultado mudou, os itens `A CONFIRMAR` e o próximo passo.

## Fases

| Fase | Situação | Branch | Entregas |
|---|---|---|---|
| 1. Análise | ✅ Aprovada | `fase-2/rede-de-seguranca` (commit `fc1b088`) | `docs/interno/analise.md`: inventário dos 157 métodos, verificação das fórmulas, duplicados, convenções, lacunas para o Brasil, nomenclatura pt-BR e plano |
| 2. Rede de segurança | ✅ Aprovada | `fase-2/rede-de-seguranca` | Testes em net10.0 com xUnit v3; golden master com 1.997 casos gerados do pacote 1.3.1; CI no GitHub Actions; CI legado removido |
| 3. Modernização | ✅ Aprovada | `fase-3/modernizacao` (a partir da fase 2) | Lib em net10.0; núcleos internos por domínio; potência exata; taxa zero pelo limite; validação pt-BR; `CalcInventoryConversionRatio` removido; benchmarks; `docs/mudancas-de-resultado.md`, `docs/benchmarks.md`, `CHANGELOG.md` |
| 4. Funções brasileiras | ✅ Aprovada em 01/10/2026 (SACRE e pendências regulatórias seguem abertos) | `fase-4/funcoes-brasileiras` | TIR/TIRM/XVPL/XTIR, taxas, descontos, Price/SAC, CET, IOF, boleto, recebíveis, dias úteis, CDI/Selic, Tesouro (LTN, NTN-F, LFT, NTN-B), IR/IOF regressivo, índices, CDB × LCI, depreciação RFB, ponto de equilíbrio, NCG, GAO/GAF |
| 5. Tradução pt-BR | ✅ Aprovada em 01/10/2026 | `fase-5/traducao-api-publica` | As 8 classes são públicas com XML doc em pt-BR; os 156 nomes antigos estão em `FormulasFinanceiras.Compatibilidade` como `[Obsolete]` |
| 6. Testes | ✅ Aprovada em 01/10/2026, com pendência: os 8 cenários do Brasil com fonte externa não foram feitos (a lista do prompt original não está no repositório) | `fase-6/testes` | `[Theory]` por método (típico, bordas, inválidos); cenários Brasil com fonte; testes de propriedade (CsCheck); cobertura ≥ 90% no CI |
| 7. Documentação | ✅ Aprovada em 01/10/2026 | `fase-7/documentacao` | README pt-BR, GUIA-DE-USO por perfil, CONVENCOES, PARAMETROS-REGULATORIOS, CHANGELOG final |

As branches de fase deixaram de existir: o histórico foi reiniciado num repositório novo, sem vínculo de
fork, e tudo está na `main` do GitHub (a coluna "Branch" acima é o registro histórico).

## Pendências que dependem do usuário

1. ~~Aprovar a Fase 3.~~ Aprovada em 30/09/2026.
2. **Itens `A CONFIRMAR`** (lista completa em `docs/interno/analise.md`, §5; status em
   `docs/parametros-regulatorios.md`). Em 30/09/2026 foram conferidos nas fontes primárias. O que
   falta para liberar a parte regulatória da Fase 4:
   - **Confirmados:** IR regressivo (alíquotas), isenção de LCI/LCA/CRI/CRA, CET (norma, artigos e 2
     casas, base de 365 dias lida em 01/10/2026), calendário ANBIMA 2025–2099, e as precisões do
     Tesouro (Tabela 3 da STN) e do fator do CDI (caderno da B3), lidas em 15/10/2026;
   - **Pesquisados, com pendência:**
     - IOF crédito: valores do Decreto 12.499/2025 lidos no Planalto e situação no STF lida em
       29/10/2026 (cautelar monocrática de 16/07/2025, sem referendo nem mérito); falta o julgamento
       do Plenário para a tabela por vigência;
   - **Sem fonte, por parâmetro obrigatório:** fórmula do SACRE (não confirmada) e arredondamento
     por parcela (convenção, sem norma geral);
   - **Contagem de dias do IR:** fechada em 15/10/2026. Nenhuma norma do IR a escreve; segue o CTN,
     art. 210, a mesma convenção da IN RFB 1.585, art. 4º, I (`DiasParaIR`). O passo a passo da análise
     está em "Registro da análise", no `parametros-regulatorios.md`.

   Sem confirmação, a função sai com o valor como parâmetro obrigatório, sem padrão.
3. ~~Repositório definitivo.~~ Feito: `https://github.com/ernanisp/FormulasFinanceiras`, repositório novo,
   sem vínculo de fork, com o crédito a Scott Brettle no README, no LICENSE e no NOTICE. O remote do
   repositório original se chama `upstream`. Push só com autorização.

## Decisões já tomadas (resumo; detalhes em `docs/interno/analise.md`, §8)

1. **Pacote e namespace:** PackageId e namespace raiz `FormulasFinanceiras`. A camada de
   compatibilidade fica em `FormulasFinanceiras.Compatibilidade`.
2. **Oito classes:** `MatematicaFinanceira`, `Bancario`, `Contabil`, `IndicadoresFinanceiros`,
   `AnaliseInvestimentos`, `Acoes`, `RendaFixa` e `MercadoFinanceiro`.
3. **Duplicados:** um núcleo por fórmula. Alias de domínio só existe quando o público muda.
4. **Mudanças de resultado aprovadas:**
   - (a) potência exata;
   - (b) taxa zero pelo limite;
   - (c) validação;
   - (d) média ponderada normalizada, só na API nova.
5. **`CalcInventoryConversionRatio`:** removido, não `[Obsolete]`. Já feito.
6. **Repositório:** em aberto (ver pendências).
7. **Commits:** sem trailer de IA.

Decisões da Fase 3:

- (Até a Fase 4) os núcleos ficavam `internal`; na Fase 5 viraram públicos. Testes e benchmarks os enxergam por
  `InternalsVisibleTo`.
- A validação rejeita só o que a fórmula não calcula ou o que daria resultado sem sentido. **Não
  valida o sinal de valores contábeis.**
- Os nomes antigos mantêm as convenções do 1.3.1 onde a API nova muda:
  - PEG com crescimento em pontos percentuais;
  - média ponderada sem normalizar;
  - `CalcNumberOfPeriodsForPresentValueToReachFutureValue` recebendo (VF, VP, i);
  - prazos em 365 dias.

## Estrutura

```
FormulasFinanceiras.slnx
Directory.Build.props, global.json   (SDK 10, runner Microsoft.Testing.Platform)
src/FormulasFinanceiras/             biblioteca (net10.0), uma pasta por assunto
  Compatibilidade/                   6 classes originais, [Obsolete] FF0001, só delegam
  Internos/                          MatematicaDecimal, Validar, TaxaDeSerie, Anexo III
tests/FormulasFinanceiras.Testes/    xUnit v3
  Compatibilidade/                   156 testes originais
  Caracterizacao/                    golden master (JSON do 1.3.1 + replay + Divergencias.cs)
  Precisao/, Mudancas/, Nucleos/     testes das mudanças da Fase 3 e das correções da auditoria
  Propriedades/, Calendario/, Documentacao/   propriedades, feriados da ANBIMA, exemplos da XML doc
  Referencia/                        aritmética racional exata (oráculo) e fontes oficiais
tools/GeradorCaracterizacao/         regrava o golden master a partir do pacote 1.3.1
tools/GeradorDocumentacao/           gera docs/formulas/ a partir da XML doc
tools/Benchmarks/                    BenchmarkDotNet, 1.3.1 × atual
docs/                                guia, convenções, parâmetros, mudanças, benchmarks
docs/formulas/                       uma página por fórmula (gerada; não editar)
docs/interno/                        análise, auditoria e este arquivo
docs/fontes/                         fontes oficiais e conferências
.github/workflows/ci.yml             build, testes, cobertura e páginas em dia
.github/workflows/publicar.yml       tag v* → pacote, aprovação manual, NuGet e release
```

## Como rodar

Requer o **.NET SDK 10** (o `global.json` aceita 10.0.100 ou superior dentro da versão 10).

```bash
dotnet build FormulasFinanceiras.slnx -c Release
dotnet test --project tests/FormulasFinanceiras.Testes/FormulasFinanceiras.Testes.csproj -c Release
dotnet test --project tests/FormulasFinanceiras.Testes/FormulasFinanceiras.Testes.csproj -c Release --coverlet --coverlet-output-format cobertura
# casos do golden master por regra de divergência:
dotnet test --project tests/FormulasFinanceiras.Testes/FormulasFinanceiras.Testes.csproj -c Release --output detailed
# benchmarks (Release, cerca de 15 min):
cd tools/Benchmarks && dotnet run -c Release -- --filter "*"
# regravar o golden master (só a partir do 1.3.1; nunca para "fazer passar"):
cd tools/GeradorCaracterizacao && dotnet run
```

Estado verificado em 30/10/2026:

| Verificação | Resultado |
|---|---|
| `dotnet build` | 0 avisos, 0 erros |
| `dotnet test` | 2988 aprovados, 0 falhas |
| Cobertura | 98,94% das linhas, 97,85% dos ramos (coverlet.MTP, 30/10/2026) |
| Golden master | 246 de 1.997 casos divergem, todos por regra aprovada |

## Armadilhas conhecidas

- **Execução dos testes no SDK 10:** `dotnet test` exige o runner Microsoft.Testing.Platform (já no
  `global.json`) e a sintaxe `--project`. A cobertura usa `coverlet.MTP`; o `coverlet.collector` não
  funciona com esse runner.
- **Dois assemblies com o mesmo namespace:** o pacote 1.3.1 e a lib atual têm as mesmas classes em
  `srbrettle.FinancialFormulas`. Nos benchmarks o pacote entra com
  `Aliases="Original"` e `extern alias Original`.
- **Diferença entre sistemas operacionais:** a via `double` (`Math.Pow`, `Exp`, `Log`) pode variar 1
  ulp entre Windows e Linux. Por isso o golden master usa tolerância relativa de 1e-12 nesses
  métodos.
- **Mutações de teste:** para desfazer uma mutação num arquivo com trabalho não commitado,
  restaure de uma cópia, **nunca** com `git checkout <arquivo>`.
- **Tipo `internal` em teste público:** um teste `public` não pode receber um tipo `internal`, como
  `BaseDias`, como parâmetro de `[Theory]` (erro CS0051). Passe `int` e converta.

## Próximo passo

As 7 fases e as 7 etapas da auditoria estão integradas na `main`. A ordem, em 30/10/2026:

1. **Publicar:** tag, release e pacote NuGet `FormulasFinanceiras`, só com confirmação explícita.
   O `publicar.yml` faz tudo a partir da tag `v<Version>`: usa Trusted Publishing (política no
   nuget.org e segredo `NUGET_USER`) e espera a aprovação no ambiente `nuget` antes de enviar.
   O `dotnet pack` (30/10/2026) gera o `.nupkg` com DLL, XML doc, README (links absolutos), LICENSE e
   NOTICE, sem dependências, e o `.snupkg` com Source Link para `github.com/ernanisp/FormulasFinanceiras`.
2. **Revisar o `EBITDA` depois de 01/01/2027**, quando a Res. CVM 156/2022 deixa de valer.
3. **Pendências técnicas e regulatórias** (lista abaixo). Não bloqueiam a publicação, porque as
   funções afetadas recebem o valor como parâmetro obrigatório.
4. **Cenários do Brasil da Fase 6:** os 8 cenários com fonte externa dependem da lista do prompt
   original, que não está no repositório.

O que sobra nas funções brasileiras, e por quê:

- **SACRE:** não implementado. Nenhuma fonte define a fórmula (item 8 do `parametros-regulatorios.md`)
  e não há parâmetro que a substitua de forma honesta.
- **IOF crédito:** as alíquotas são parâmetros obrigatórios. A situação no STF foi lida em
  29/10/2026 (Decreto 12.499/2025 com eficácia restabelecida, só os §§ 15, 23 e 24 suspensos, por
  decisão cautelar do relator). Falta o julgamento do Plenário para criar a tabela por vigência.
- **Tesouro e CDI:** desde 15/10/2026 seguem a Tabela 3 da STN e o caderno da B3, com os exemplos
  oficiais nos testes. O VNA acumulado (Selic, IPCA) e o fluxo de datas dos cupons ainda são entradas.
  Nenhum dos dois documentos escreve a regra de empate do arredondamento.
- **CET:** o modo de arredondamento é parâmetro. A base de 365 dias foi confirmada em 01/10/2026.
- **IR e IOF regressivo:** fechados em 15/10/2026. A tabela do IOF e a base do IR líquida do IOF
  vêm do texto oficial. A contagem de dias (`DiasParaIR`, `resgate − aplicação`) não está escrita
  em nenhuma norma do IR: segue o CTN, art. 210. As isenções do IOF (art. 32, §2º) ficam com quem
  chama. Lei 14.754/2023 (fundos) não conferida.
- **EBITDA e receita líquida:** conferidos em 15/10/2026, só documentação. O `EBITDA` cita a Res. CVM
  156/2022 (revogada pela Res. CVM 237/2025 em 01/01/2027) e, desde 29/10/2026, o regime de 2027
  (CPC 51, item 118(b), e medidas da administração; Res. CVM 80, item 2.5); a `ReceitaLiquida` cita o art. 187, I, e
  os tributos de cada fase da reforma (IBS, CBS, IS). Nenhuma norma diz se o IBS e a CBS entram na DRE
  como dedução ou ficam fora da receita bruta.
- **Depreciação:** fechada em 29/10/2026. O Anexo III da IN RFB 1.700/2017 está embutido
  (`PrazoVidaUtilFiscal`, `TaxaDepreciacaoFiscal`), com `VidaUtilBemUsado` (RIR, art. 322). O
  coeficiente de turnos (RIR, art. 323) segue parâmetro, porque depende da operação. Ficam fora as
  notas do anexo (vidro e indústria química) e a depreciação acelerada incentivada (Lei 14.871/2024).
- **Juros sobre capital próprio:** desde 29/10/2026, limite (TJLP e metade dos lucros) e IR na fonte
  por data (15% até 2025, 17,5% desde 2026, pela LC 224/2025). A base do § 8º e a variação da TJLP
  pro rata dia são parâmetros. Boleto (fator de vencimento) e fundos (Lei 14.754) seguem fora:
  ver `docs/fontes/conferencia-jcp-boleto-fundos-2026-10-29.md`.
- **Fora da Fase 4:** índice de eficiência, RAROC e outros já existiam. Boleto: fator de vencimento
  e dígito verificador do código de barras não foram implementados (regra FEBRABAN não conferida).
- **Calendário 2025–2099:** desde 29/10/2026 (D-3 b) a regra de feriados reproduz, dia a dia, a planilha "Feriados nacionais" da ANBIMA, que vai até 2099 (975 datas, em `tests/FormulasFinanceiras.Testes/Calendario/`). O calendário lança exceção fora de 2025–2099. Antes de 2025 segue fechado, porque o 20/11 só é feriado nacional desde 2024.
