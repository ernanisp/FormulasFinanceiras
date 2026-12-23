# Revisão técnica — FormulasFinanceiras

> Auditoria de 29/10/2026, só de leitura, na branch `fase-7/documentacao` (commit `28d99cc`).
> Achados detalhados em [ACHADOS.md](achados.md); o que fazer, em ordem, em
> [PLANO-EVOLUCAO.md](plano-evolucao.md).

## Como a auditoria foi feita

- Leitura do código da biblioteca (núcleo numérico, TIR/VPL, Price/SAC, CET/IOF, Tesouro/CDI,
  tributação, JCP, depreciação, calendário) e dos documentos.
- Dois agentes de apoio: um auditou os testes, outro a coerência documentação × código e a API
  pública. As conclusões deles foram conferidas por amostragem.
- Uma sonda fora do repositório (console que referencia a DLL de Release) para reproduzir as
  suspeitas. O código está em [PLANO-EVOLUCAO.md](plano-evolucao.md#apêndice--sonda-de-reprodução).
- Pesquisa web sobre a situação normativa de IR, JCP e IOF (fontes secundárias; ver o fim deste
  arquivo).

Comandos e resultados:

| Comando | Resultado |
|---|---|
| `dotnet build FormulasFinanceiras.slnx -c Release --no-incremental` | 0 avisos, 0 erros |
| `dotnet test --project tests/FormulasFinanceiras.Testes/FormulasFinanceiras.Testes.csproj -c Release --coverlet --coverlet-output-format cobertura` | 2802 aprovados, 0 falhas; 99,14% das linhas, 96,48% dos ramos |
| `dotnet list FormulasFinanceiras.slnx package --vulnerable --include-transitive` | nenhum pacote vulnerável |
| `dotnet list FormulasFinanceiras.slnx package --outdated` | só pacotes de teste com versão nova (xunit.v3 4.0.2, CsCheck 5.0.0, coverlet.MTP 10.1.0, Microsoft.NET.Test.Sdk 18.11.0, xunit.runner.visualstudio 4.0.1) |

Os benchmarks não foram executados: este documento não traz números de desempenho.

## Resumo executivo

**Estado geral.** Projeto maduro e disciplinado. 233 métodos públicos em 9 classes, todos com XML
doc (o build exige). Potência inteira exata em `decimal`. Golden master gerado do pacote 1.3.1, com
cada divergência justificada por regra. Valores regulatórios citam a norma ou são parâmetro
obrigatório. Exemplos oficiais da STN, da B3 e da RFB viraram testes. A biblioteca não tem
dependências.

**Não foi encontrado erro de fórmula de prioridade P0 ou P1.** Os defeitos reproduzidos estão nas
bordas: resultado errado silencioso num domínio estreito, exceções fora do contrato e arredondamento
grosseiro.

**Principais riscos**

1. Operacional (P1): 69 commits só no `.git` local. O único remote é o `upstream` (autor original);
   não há cópia do trabalho em lugar nenhum.
2. Métodos iterativos (P2): `TaxaSeriePorValorPresente` devolve taxa errada sem avisar com prazo
   menor que 1; `TIR`/`XTIR`/`CET` podem lançar `ArithmeticException` não documentada.
3. Testes (P2): o teste de robustez não alcança métodos com `ReadOnlySpan` (por isso C-03 e C-11
   escaparam); uma regra do golden master aceita 1e-9 em todos os métodos via double; o CET só tem
   casos triviais.
4. Documentação (P2/P3): o `convencoes.md` ainda diz que Tesouro e CDI saem em decimal cheio, o
   que deixou de ser verdade em 15/10/2026; outras contradições e números velhos no
   `estado-do-projeto.md`.

**Maturidade dos testes.** Alta em quantidade e cobertura, com oráculo racional exato, testes de
propriedade determinísticos e execução dos exemplos do XML doc. Os pontos fracos são os listados
acima, mais ~115 métodos públicos sem teste direto (cobertos só pelo golden master ou pelos
exemplos do XML) e alguns testes circulares (comparam a API nova com o wrapper que a chama).

**Documentação.** Completa no XML doc e no registro regulatório (`parametros-regulatorios.md`).
O README e o `estado-do-projeto.md` não acompanharam os commits de 29/10; 133 de 233 funções não
aparecem em nenhum documento (o XML doc as cobre).

**Arquitetura.** Adequada ao propósito: classes estáticas sem estado, núcleos internos pequenos
(`MatematicaDecimal`, `Validar`, `TaxaDeSerie`), sem abstração prematura. Não há motivo para
interfaces, serviços ou camadas novas.

**Oportunidades.** Calendário com horizonte maior, matriz de rastreabilidade função → teste →
fonte, padronização da API enquanto a versão é alpha, publicação com Source Link.

## Inventário técnico

| Componente | Responsabilidade | Local | Situação |
|---|---|---|---|
| Biblioteca (net10.0, C# 14, AOT) | 9 classes públicas: MatematicaFinanceira (53), IndicadoresFinanceiros (44), RendaFixa (34), Acoes (26), Contabil (26), Bancario (20), AnaliseInvestimentos (13), MercadoFinanceiro (12), CalendarioAnbima (5); tipos `BaseDias`, `LinhaAmortizacao`, `PoliticaArredondamento`, `ComparacaoCdbLci`, `TributacaoResgate` | `FormulasFinanceiras/` | Build limpo; retorno sempre `decimal`; coleções `ReadOnlySpan<T>` |
| Núcleo interno | Potência exata, Exp/Ln/raiz, validação pt-BR, bisseção da TAXA, Anexo III da RFB | `FormulasFinanceiras/Internos/` | C-02 está em `TaxaDeSerie` |
| Compatibilidade | 156 métodos do 1.3.1, `[Obsolete]`, delegam à API nova | `FormulasFinanceiras/*Formulas.cs` (namespace `FormulasFinanceiras.Compatibilidade`) | Assinaturas idênticas ao 1.3.1, menos `CalcInventoryConversionRatio` (removido). Sem compatibilidade binária |
| Testes | Originais, golden master + 5 regras, núcleos, precisão (oráculo racional), propriedades (CsCheck, semente fixa), robustez por reflexão, exemplos do XML doc via Roslyn | `Testes/` | 2802 aprovados |
| Ferramentas | Gerador do golden master (pacote 1.3.1); benchmarks 1.3.1 × atual | `tools/` | Fora do pacote |
| CI | Build, testes, cobertura ≥ 90% (Ubuntu) | `.github/workflows/ci.yml` | Dispara em `main`/`master`; não existe `main` e as branches de fase não disparam |
| Pacote | `FormulasFinanceiras` 2.0.0-alpha.1, MIT, README/LICENSE/NOTICE, snupkg | `FormulasFinanceiras.csproj` | Sem `RepositoryUrl`; sem Source Link (não há remote `origin`) |
| Documentação | ANALISE, ESTADO, CONVENCOES, GUIA-DE-USO, MUDANCAS-DE-RESULTADO, PARAMETROS-REGULATORIOS, BENCHMARKS, README, CHANGELOG | `docs/`, raiz | `docs/PESQUISA-REGULATORIA.md` **não existe**; o papel é do `parametros-regulatorios.md` |
| Fontes primárias | PDFs da STN e da B3, conferências de depreciação, EBITDA, JCP | Pasta local de saídas das conferências (11 MB) | **Não versionado nem ignorado**; citado por ESTADO, PARAMETROS e `DepreciacaoRfbTests.cs:17` |

## Matriz de cobertura funcional

| Área | Testes | Referência | Validação | Lacuna principal |
|---|---|---|---|---|
| Juros, VP/VF, séries, descontos, taxas | Golden master, propriedades, oráculo racional, exemplos do XML | Excel, Assaf Neto | Forte | Prazo fracionário em `TaxaSeriePorValorPresente` (C-02); i = g nas séries crescentes (C-15) |
| TIR, XTIR, TIRM, VPL, XVPL, payback | Exemplos do Excel, VPL(TIR) = 0 | Excel | Boa | Fluxos longos ou não convencionais (C-03, C-11); TIRM sem propriedade |
| Price, SAC, saldo, juros/amortização de parcela | Exemplos do Excel, invariantes sem arredondamento | Excel | Boa | Propriedades com `PoliticaArredondamento` (C-12) |
| CET, IOF crédito | Casos de um fluxo em um ano | Res. CMN 4.881/2020; Decreto 6.306/2007 | **Fraca** | Exemplo com parcelas (C-06); ADC 96 |
| Tesouro (LTN, LFT, NTN-F, NTN-B) e CDI | Exemplos oficiais | Tabela 3 da STN; Caderno CDBs-DIs da B3 | Forte | VNA acumulado e regra de empate (já "A CONFIRMAR") |
| IR e IOF regressivo, CDB × LCI | Fronteiras das faixas | Lei 11.033/2004; Decreto 6.306/2007 | Forte | Resgate no dia 0 (C-13) |
| Depreciação (contábil e RFB) | Excel; HTML oficial da IN 1.700 | IN RFB 1.700/2017; RIR/2018 | Forte | — |
| JCP | Lei 9.249, LC 224/2025 | Lei 9.249/1995, art. 9º | Boa | IN RFB 2.296/2025 (C-08) |
| Indicadores, ações, mercado | Golden master, exemplos do XML | Literatura | Média | Sem teste direto (ACHADOS, apêndice) |
| Calendário ANBIMA | Datas da ANBIMA | Página da ANBIMA | Forte | Horizonte 2025–2030 (C-07) |

## Situação regulatória em 29/10/2026

| Item | O que foi encontrado | Efeito no código |
|---|---|---|
| Tabela regressiva de IR (Lei 11.033/2004) | Segue vigente; a alíquota única de 17,5% da MP 1.303/2025 não entrou em vigor (a MP perdeu a validade). Fontes secundárias | Nenhum |
| IRRF sobre JCP | 17,5% desde 01/01/2026 pela LC 224/2025 (publicada em 26/12/2025). Fontes secundárias; o projeto registra a leitura do texto oficial | Nenhum |
| Base do JCP | A IN RFB 2.296/2025 (04/12/2025) teria restringido os lucros acumulados aceitos. Fonte secundária; **não lida** | Ver C-08 |
| IOF crédito (Decreto 12.499/2025, ADC 96) | Só a liminar de 07/2025; nenhum julgamento de mérito encontrado. **Não confirmado** | Nenhum: alíquotas já são parâmetro obrigatório |
| CET, STN, B3, IN 1.700 | Não reconferidos nesta auditoria; o projeto registra leitura das fontes primárias e usa os exemplos oficiais nos testes | — |
| EBITDA | A Res. CVM 156/2022 deixa de valer em 01/01/2027 (Res. CVM 237/2025); o XML doc já descreve o regime do CPC 51 | Revisar a doc após 01/01/2027 |

## Limitações

- As normas de IR, JCP e IOF foram conferidas só em fontes secundárias nesta auditoria.
- Os benchmarks não foram executados.
- O mapa "método público → teste" foi feito por busca textual do nome; sobrecargas não foram
  distinguidas.
- A matriz de riscos usa probabilidade estimada (ver [ACHADOS.md](achados.md#matriz-de-riscos)),
  não medida.

## Fontes da pesquisa web

- [PwC — publicação da LC 224/25](https://www.pwc.com.br/pt/thinking-about-taxes/tax-intelligence/2025/tax-intelligence-express-ed42-publicacao-da-lc-n224-25.pdf)
- [Tagd Law — JCP com base restringida e IRRF majorado](https://tagdlaw.com.br/?p=6391)
- [InfoMoney — alíquota única e tabela regressiva](https://www.infomoney.com.br/minhas-financas/fim-da-tabela-regressiva-do-imposto-de-renda-entenda-aliquota-unica-e-novas-regras/)
- [B3 Bora Investir — tributação de investimentos](https://borainvestir.b3.com.br/noticias/imposto-de-renda/taxacao-de-fii-lci-lca-cdb-e-outros-veja-como-ficam-os-impostos-sobre-investimentos/)
- [Martinelli — STF restabelece o decreto do IOF](https://www.martinelli.adv.br/stf-restabelece-decreto-sobre-iof-operacoes-de-risco-sacado-seguem-isentas/)
- [Barbieri — IOF após a decisão do STF](https://www.barbieriadvogados.com/iof-2025-guia-completo-das-aliquotas-apos-decisao-do-stf-analise-juridica/)
