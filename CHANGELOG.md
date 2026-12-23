# Changelog

Todas as mudanças relevantes deste projeto. O formato segue o
[Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e o versionamento segue o
[SemVer](https://semver.org/lang/pt-BR/).

Este projeto deriva da [Financial-Formulas-Library](https://github.com/srbrettle/Financial-Formulas-Library-.NET-Standard)
de Scott Brettle (licença MIT), cuja última versão publicada é o pacote `FinancialFormulas 1.3.1`.

## [Não publicado]

### Corrigido

- Os números nas mensagens de erro usam sempre o separador do português, e não o da cultura da máquina.

### Alterado

- Repositório reorganizado: biblioteca em `src/` (uma pasta por assunto), testes em `tests/`, ferramentas em
  `tools/`, documentos de trabalho em `docs/interno/` e nomes de `docs/` em minúsculas. A API não mudou.

### Adicionado

- Uma página por fórmula em `docs/formulas/`, gerada da XML doc por `tools/GeradorDocumentacao`.
- `CONTRIBUTING.md`, `SECURITY.md`, modelos de issue e de pull request e `.editorconfig`.

## [Não publicado] — 2.0.0-alpha.1

### Licença

- A biblioteca passa a ser distribuída sob a LGPL-3.0-or-later. O código original de Scott Brettle
  é MIT, e o aviso fica em `licencas/MIT-Scott-Brettle.txt`, que substitui o `LICENSE`.

### Adicionado

- Núcleos internos por domínio (`MatematicaFinanceira`, `Bancario`, `Contabil`,
  `IndicadoresFinanceiros`, `AnaliseInvestimentos`, `Acoes`, `RendaFixa`, `MercadoFinanceiro`), com
  uma implementação por fórmula. Viram API pública na Fase 5.
- `BaseDias` (360, 365 e 252 dias), média ponderada normalizada, PEG com crescimento em fração, VPL
  sobre `ReadOnlySpan<decimal>`, dividendos preferenciais no LPA e tributos sobre vendas na receita
  líquida. Todos internos até a Fase 5.
- Fase 4 (todos internos até a Fase 5): TIR, TIRM, XVPL e XTIR; taxa over e descontos; tabelas Price
  e SAC com política de arredondamento; ponto de equilíbrio, NCG, análise vertical e horizontal,
  GAO e GAF; payback e payback descontado de fluxos irregulares; calendário ANBIMA 2025–2029 e
  dias úteis; fator do CDI; Tesouro (LTN, LFT, NTN-F, NTN-B); IR regressivo e CDB × LCI; CET; IOF de
  crédito (alíquotas por parâmetro); boleto em atraso; antecipação de recebíveis; depreciação fiscal
  e correção por índice. Regras legais não confirmadas ficam como parâmetro obrigatório ou marcadas
  `A CONFIRMAR`, conforme `docs/parametros-regulatorios.md`.
- Tesouro e CDI pelas fontes primárias (15/10/2026): truncamentos e arredondamentos da Tabela 3 da
  metodologia da STN em `PrecoLTN`, `TaxaLTN`, `PrecoLFT`, `PrecoNTNF` e `PrecoNTNB`; novos
  `CotacaoLFT`, `VnaProjetadoLFT`, `CotacaoNTNB`, `VnaProjetadoNTNB` e `CupomPagoTesouro`; fator do
  CDI pelo caderno de fórmulas da B3 (TDI com 8 casas, produtório truncado em 16, Fator DI com 8).
- IOF regressivo (15/10/2026): `AliquotaIOFRegressivo` (tabela do anexo do Decreto 6.306/2007),
  `IOFRegressivo` (art. 32: 1% ao dia sobre o resgate, limitado ao percentual do rendimento) e
  `TributarResgate`, que calcula o IR sobre o rendimento líquido do IOF (IN RFB 1.585/2015, art. 46,
  §1º). `DiasParaIR` mantém a conta e passa a citar o CTN, art. 210.
- Documentação do `EBITDA` e da `ReceitaLiquida` (15/10/2026): Res. CVM 156/2022 (LAJIDA com a
  exaustão; revogada pela Res. CVM 237/2025 em 01/01/2027) e os tributos de cada fase da reforma
  tributária (EC 132/2023, LC 214/2025). As fórmulas não mudaram.
- Documentação do `EBITDA` com o regime a partir de 2027 (29/10/2026): sem fórmula da CVM depois da
  revogação da Res. CVM 156; subtotal do CPC 51, item 118(b), que inclui as reduções ao valor
  recuperável; EBITDA próprio como medida de desempenho definida pela administração; formulário de
  referência da Res. CVM 80, item 2.5. A fórmula não mudou.
- Depreciação fiscal pelas fontes primárias (29/10/2026): `PrazoVidaUtilFiscal` e
  `TaxaDepreciacaoFiscal` consultam pelo NCM o Anexo III da IN RFB 1.700/2017 embutido (taxa = 1 /
  prazo; o 8517 sai com 20% pela retificação de 13/04/2017, e o 8905 com 5%, porque a taxa impressa
  está em branco); `PrazoVidaUtilFiscalInstalacoes` (10 anos) e `PrazoVidaUtilFiscalEdificacoes`
  (25 anos); `VidaUtilBemUsado` (RIR/2018, art. 322). Os remarks de `DepreciacaoFiscal` passam a citar
  o RIR, arts. 317, 319 e 323, e a Lei 3.470/1958, art. 69, conferidos. A fórmula não mudou.
- Funções sem regra legal (29/10/2026): `MatematicaFinanceira.TaxaSeriePorValorPresente` (a `TAXA`
  do Excel: taxa implícita de um financiamento); `AnaliseInvestimentos.WACC`;
  `RendaFixa.TaxaAoVencimento` (exata, por cálculo iterativo), `DurationMacaulay`,
  `DurationModificada`, `Convexidade` e `VariacaoPrecoEstimada`; `MercadoFinanceiro.Volatilidade`
  (desvio padrão amostral), `AnualizarVolatilidade` e `IndiceSharpe`; `Acoes.Beta`, `ValorDaFirma` e
  `ValorDaFirmaSobreEBITDA`; `IndicadoresFinanceiros.DividaLiquida`, `DividaLiquidaSobreEBITDA` e
  `ValorEconomicoAgregado`.
- Juros sobre capital próprio (29/10/2026): `Contabil.LimiteJurosSobreCapitalProprio` (TJLP sobre a
  base do § 8º e metade dos lucros, Lei 9.249/1995, art. 9º, caput e § 1º),
  `AliquotaIRJurosSobreCapitalProprio` (15% até 31/12/2025; 17,5% a partir de 01/01/2026, pela LC
  224/2025) e `IRJurosSobreCapitalProprio`.
- Funções do Excel (29/10/2026), conferidas com os exemplos da ajuda da Microsoft:
  `Bancario.JurosDaParcela` e `AmortizacaoDaParcela` (IPGTO e PPGTO), `JurosAcumulados` e
  `AmortizacaoAcumulada` (PGTOJURACUM e PGTOCAPACUM); `MatematicaFinanceira.TaxaNominalDeEfetiva`
  (NOMINAL); `TaxaSeriePorValorPresente` ganha `valorFuturo` e `antecipado` (a TAXA completa);
  `Contabil.DepreciacaoSomaDosDigitos` (SDA), `DepreciacaoSaldoDecrescenteDuplo` (BDD) e
  `DepreciacaoSaldoDecrescenteComTrocaParaLinear` (BDV por período); `MercadoFinanceiro.Covariancia`
  (COVARIAÇÃO.A) e `Correlacao` (CORREL). O guia ganha a tabela de correspondência com o Excel.
- Golden master com 1.997 casos gravados a partir do pacote 1.3.1, benchmarks contra o 1.3.1 e CI
  no GitHub Actions.

- API pública em pt-BR: `MatematicaFinanceira`, `Bancario`, `Contabil`, `IndicadoresFinanceiros`,
  `AnaliseInvestimentos`, `Acoes`, `RendaFixa` e `MercadoFinanceiro`, com XML doc completo (fórmula,
  unidades, exceções e exemplos conferidos).
- `FormulasFinanceiras.Compatibilidade`: os 156 nomes antigos como `[Obsolete]`, cada um apontando o
  substituto, com o comportamento original preservado.

- Testes de propriedade com CsCheck (semente fixa): ida e volta de VP/VF e de taxas equivalentes,
  amortização Price e SAC, VPL na TIR, XVPL na XTIR, monotonicidade do IR, do IOF e do boleto,
  consistência do calendário.
- Teste de robustez por reflexão: nenhuma função pública vaza `DivideByZero`, `NullReference` ou
  similar com argumentos extremos.
- Teste que executa os exemplos da XML doc e confere os valores dos comentários.
- O CI reprova cobertura abaixo de 90% (hoje: 98,9% das linhas, 96,5% dos ramos).

- Pacote: `RepositoryUrl` e `PackageProjectUrl` apontam para o GitHub, com Source Link (as ferramentas do
  depurador baixam o código-fonte da versão exata) e o `.snupkg` de símbolos.

### Alterado

**Quebra de compatibilidade**


- Pacote e assembly renomeados para `FormulasFinanceiras` (antes `FinancialFormulas`). Os nomes
  antigos em inglês estão em `FormulasFinanceiras.Compatibilidade` (antes `srbrettle.FinancialFormulas`);
  quem usa a biblioteca antiga precisa trocar o `using`.
- Alvo `net10.0` (antes `netstandard2.0`).
- `CalcInventoryConversionRatio` removido, sem substituto: a fórmula (vendas / 2) / CMV não
  corresponde a nenhum indicador conhecido.
- Entradas inválidas lançam `ArgumentException` ou `ArgumentOutOfRangeException` com mensagem em
  pt-BR, no lugar de `DivideByZeroException`, `OverflowException`, `NullReferenceException` e
  `InvalidCastException`, ou de um resultado sem sentido.

- Decisão D-1 da auditoria: um cálculo sem resultado real (NaN, como a potência fracionária de base
  negativa ou o logaritmo de número negativo) lança `ArgumentOutOfRangeException` com a mensagem em
  pt-BR, e não mais `OverflowException`. Estouro do intervalo do `decimal` continua sendo
  `OverflowException`. Quem captura `OverflowException` para esse caso precisa capturar também
  `ArgumentOutOfRangeException`.

- Padronização da API pública (achado C-16, decisão D-1 a), nomes antigos removidos (a API nova ainda
  não tinha consumidores; a camada `Compatibilidade` não muda):

  | Antes | Depois |
  |---|---|
  | `RendaFixa.VnaProjetadoLFT`, `VnaProjetadoNTNB` | `VNAProjetadoLFT`, `VNAProjetadoNTNB` |
  | `RendaFixa.CompararCdbELci`, `ComparacaoCdbLci` | `CompararCDBComLCI`, `ComparacaoCDBLCI` |
  | `ComparacaoCdbLci.RendimentoLiquidoCdb`, `RendimentoLiquidoLci`, `TaxaAnualCdbEquivalente` | `RendimentoLiquidoCDB`, `RendimentoLiquidoLCI`, `TaxaAnualCDBEquivalente` |
  | `RendaFixa.ImpostoDeRendaRegressivo` | `RendaFixa.IRRegressivo` |
  | `MatematicaFinanceira.TaxaEfetivaDeNominal`, `TaxaNominalDeEfetiva` | `TaxaNominalParaEfetiva`, `TaxaEfetivaParaNominal` |
  | `AnaliseInvestimentos.XVPL(taxaAnual, fluxos, datas)` | `XVPL(fluxos, datas, taxaAnual)` |
  | `Contabil.DepreciacaoSomaDosDigitos(..., decimal periodo)` | `..., int periodo` |
  | `MatematicaFinanceira.TaxaOverParaEfetiva`, `TaxaEfetivaParaOver` (`decimal diasUteis`) | `int diasUteis` |
  | Parâmetro `valorDeFace` de `Bancario.TaxaEfetivaDeAntecipacao` | `valorFace` |
  | Parâmetros `taxa`, `prazo` das funções de capitalização contínua, de `PrecoZeroCupom`, `TaxaZeroCupom` e `TempoDuplicacaoCapitalizacaoContinua` | `taxaPorPeriodo`, `numeroPeriodos` |

  `ParcelaPrice` segue aceitando valor financiado de qualquer sinal (é o `PGTO` do Excel), e
  `TabelaPrice` e `TabelaSAC` seguem rejeitando valor menor ou igual a zero; agora está documentado.

**Mudanças de resultado**


Detalhes, fontes e testes em [`docs/mudancas-de-resultado.md`](docs/mudancas-de-resultado.md).

- Potência com expoente inteiro calculada em `decimal`, com ~28 dígitos em vez de ~15.
- Taxa zero nas séries uniformes devolve o limite (como o Excel) em vez de dividir por zero.
- Prazo médio de recebimento com um só arredondamento (muda a última casa).
- Validação de argumentos: taxa composta ≤ −100%, prazo negativo, perpetuidade que não converge e
  outros casos listados no documento acima.

**Documentação**


- `README.md` reescrito em português, com o crédito a Scott Brettle e a licença MIT preservados.
- Novos: `docs/guia-de-uso.md` (por perfil) e `docs/convencoes.md`.
- `docs/parametros-regulatorios.md` ganha a tabela de como cada item está no código.
- `MatematicaFinanceira.ValidarConvergencia` deixa de ser público: era auxiliar interno.

- Calendário ANBIMA estendido para 2030, conferido na página da ANBIMA (Carnaval em 4 e 5/03). Antes: 2025–2029.
- Remarks de `CET`, `IOFCredito`, `DepreciacaoFiscal` e `TabelaPrice` atualizados com as conferências de 01/10/2026
  (base de 365 dias da Res. CMN 4.881/2020; situação do IOF no STF e coeficientes de turnos como "ainda não conferidos").
- `docs/parametros-regulatorios.md` ganha o registro da sessão de 01/10/2026.
- Novo `NOTICE` com o crédito à biblioteca original e a origem dos dados oficiais embutidos. O
  pacote passa a levar o `LICENSE` e o `NOTICE` (29/10/2026).

- Links do README do pacote passam a ser absolutos, para funcionar no nuget.org.
- O CI roda também nos pushes de `auditoria/**`, além da `main`.

### Obsoleto

- Todos os 156 nomes de `FormulasFinanceiras.Compatibilidade` passam a ter o diagnóstico `FF0001`
  (antes saíam como `CS0618`) e um link para a seção de migração do `docs/guia-de-uso.md`. **Quem
  suprimia `CS0618` por causa dessa camada precisa suprimir `FF0001`**; com `TreatWarningsAsErrors`
  agora dá para tratar só a migração (`<WarningsNotAsErrors>FF0001</WarningsNotAsErrors>`) sem afetar
  outros usos de `[Obsolete]`.

### Removido

- CI do AppVeyor, Travis e Jenkins.

### Corrigido

- `CalendarioAnbima.EhDiaUtil` e `ProximoDiaUtil` passam a validar o ano também em sábados e domingos.
- `GrauAlavancagemOperacional` (4 argumentos) aponta `custosFixos` como parâmetro inválido quando o
  EBIT é zero, em vez de `ebit`, que não é parâmetro do método.

- `TaxaSeriePorValorPresente` com 0 < n < 1 devolvia taxa errada sem aviso (VP 1, VF 100 e n 0,5
  davam 100; o certo é 9999). A busca agora amplia o limite superior e confere o resíduo, e lança
  `ArgumentException` se não achar a taxa (achado C-02).
- `TIR`, `XTIR` e o CET lançavam `ArithmeticException` (em inglês) em fluxos longos quando o valor
  da grade de busca estourava para NaN. Agora a varredura ignora esses pontos e a função devolve a
  taxa ou `ArgumentException` (achado C-03).
- `VPL` lançava `DivideByZeroException` (taxa perto de −100% com muitos fluxos) ou `OverflowException`
  em inglês (taxa alta). Agora lança `OverflowException` com a mensagem em pt-BR dos demais cálculos
  (achado C-11).
- `TabelaSAC` e `TabelaPrice` com arredondamento grosseiro (por exemplo, 0 casa) deixavam o saldo
  devedor negativo e a última parcela negativa. A amortização agora para no saldo que resta; as
  parcelas seguintes ficam em zero (achado C-12).
- `TributarResgate` e `IOFRegressivo` aceitam resgate no mesmo dia (0 dia) quando não há rendimento
  e devolvem IOF e IR zero, como `ImpostoDeRendaRegressivo` já aceitava 0 dia. Com rendimento, 0 dia
  segue lançando `ArgumentOutOfRangeException`, porque o anexo do Decreto 6.306 começa no dia 1
  (achado C-13).
- As quatro funções de série crescente (`ValorPresenteSerieCrescente`, `ValorFuturoSerieCrescente`
  e os dois `PrimeiroPagamentoSerieCrescente...`) devolvem o limite quando a taxa de crescimento é
  igual à taxa de desconto, em vez de lançar `ArgumentException` (achado C-15).
- `TIRM`, `XVPL` e `AntecipacaoDeRecebiveis` lançavam `DivideByZeroException` quando o fator de
  desconto arredondava para zero (taxa perto de −100% com muitos fluxos ou prazos longos). Agora
  lançam `OverflowException` com a mensagem em pt-BR. Achados novos da etapa 2, da mesma família do
  C-11.
- Outras 11 funções lançavam `DivideByZeroException` pelo mesmo motivo, com taxa negativa e prazo
  longo (`ValorPresente`, `DescontoRacionalComposto`, `FatorValorPresente`,
  `ValorPresenteCapitalizacaoContinua`, `ParcelaComBalao`, `PrimeiroPagamentoSerieCrescentePorValorFuturo`
  com i = g, `PrecoZeroCupom`, `ValorPresenteDiasUteis`, `PrecoLTN`, `PrecoLFT`, `CotacaoLFT`). Todas
  passam a lançar `OverflowException` em pt-BR.

- Estouro do decimal com valores extremos: 25 funções (`TabelaPrice`, `TabelaSAC`, `XVPL`,
  `ValorFuturo`, `JurosCompostos`, `DurationMacaulay`, `Volatilidade`, `Covariancia` e outras)
  lançavam `OverflowException` com a mensagem padrão em inglês; agora usam a mensagem em pt-BR da
  biblioteca, como o resto (achado A-01).
- `TabelaPrice` e `TabelaSAC` rejeitam mais de 1.500.000.000 parcelas (`Bancario.MaximoDeParcelas`)
  com `ArgumentOutOfRangeException`, em vez de `OutOfMemoryException` (achado A-02).

- As 14 validações de dias e de casas decimais que usavam `ArgumentOutOfRangeException.ThrowIf*`
  (mensagem em inglês do framework) passam a usar o `Validar`, com mensagem em pt-BR; o tipo da
  exceção e o `ParamName` não mudam, exceto nas coleções (`IOFCreditoParcelado`,
  `AntecipacaoDeRecebiveis`), cujo `ParamName` era `diasAteCadaParcela[i]` e agora é o nome do
  parâmetro. `PoliticaArredondamento.Arredondar` rejeita um `MidpointRounding` inválido na hora, em
  vez de falhar depois no `Math.Round` (achado C-14).

- `CalendarioAnbima` passa de 2025–2030 para 2025–2099, o horizonte da planilha oficial da ANBIMA:
  `EhFeriado`, `EhDiaUtil`, `DiasUteis`, `ProximoDiaUtil` e `AdicionarDiasUteis` deixam de lançar
  `ArgumentOutOfRangeException` de 2031 a 2099 (achado C-07). A regra reproduz as 975 datas da
  planilha, conferidas dia a dia no teste. Antes de 2025 segue fechado (20/11 só é feriado
  nacional desde 2024).
