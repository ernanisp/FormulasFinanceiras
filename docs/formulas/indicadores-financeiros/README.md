<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Indicadores financeiros

## `IndicadoresFinanceiros`

Indicadores de análise de balanços: liquidez, endividamento, rentabilidade e atividade, além de capital de giro, ponto de equilíbrio, análise vertical/horizontal e alavancagem.

Valores monetários são `Decimal` na mesma moeda; razões e margens são devolvidas em fração (0,25 = 25%) ou em "vezes". Só o divisor é validado: indicadores com ativo, passivo, patrimônio ou lucro negativos são legítimos e produzem resultados negativos. Indicadores que usam saldos de balanço (estoque, contas a receber) devem receber, por convenção, o saldo médio do período; ver a descrição de cada método.

## Fórmulas

| Fórmula | O que calcula |
|---|---|
| [AnaliseHorizontalIndice](analise-horizontal-indice.md) | Número-índice da análise horizontal: valor do período / valor do período-base (1 = sem variação). |
| [AnaliseHorizontalVariacao](analise-horizontal-variacao.md) | Variação da análise horizontal: valor do período / valor do período-base − 1. |
| [AnaliseVertical](analise-vertical.md) | Análise vertical: participação do item na base (ex.: ativo total ou receita líquida). |
| [AtivoSobreReceita](ativo-sobre-receita.md) | Calcula a relação entre o ativo total e a receita líquida (inverso do giro do ativo). |
| [CapitalCirculanteLiquido](capital-circulante-liquido.md) | Calcula o capital circulante líquido (capital de giro líquido contábil). |
| [CicloFinanceiro](ciclo-financeiro.md) | Calcula o ciclo financeiro (tempo entre pagar fornecedores e receber dos clientes). |
| [CoberturaDeJuros](cobertura-de-juros.md) | Calcula a cobertura de juros: quantas vezes o resultado operacional paga as despesas de juros. |
| [DividaLiquida](divida-liquida.md) | Calcula a dívida líquida. |
| [DividaLiquidaSobreEBITDA](divida-liquida-sobre-ebitda.md) | Calcula a alavancagem pela razão dívida líquida / EBITDA. |
| [EndividamentoGeral](endividamento-geral.md) | Calcula o endividamento geral: parcela do ativo total financiada por passivo. |
| [EndividamentoLongoPrazoSobrePL](endividamento-longo-prazo-sobre-pl.md) | Calcula o endividamento de longo prazo sobre o patrimônio líquido. |
| [FluxoCaixaOperacionalSobreDivida](fluxo-caixa-operacional-sobre-divida.md) | Calcula o fluxo de caixa operacional sobre a dívida total. |
| [GiroAtivo](giro-ativo.md) | Calcula o giro do ativo. |
| [GiroContasReceber](giro-contas-receber.md) | Calcula o giro das contas a receber. |
| [GiroEstoque](giro-estoque.md) | Calcula o giro do estoque. |
| [GrauAlavancagemFinanceira](grau-alavancagem-financeira.md) | Grau de alavancagem financeira: EBIT / (EBIT − despesas financeiras). |
| [GrauAlavancagemOperacional](grau-alavancagem-operacional.md) | Grau de alavancagem operacional: margem de contribuição total / EBIT (variação % do EBIT por 1% de variação nas vendas). |
| [GrauAlavancagemTotal](grau-alavancagem-total.md) | Grau de alavancagem total: GAO × GAF. |
| [IndiceCoberturaServicoDivida](indice-cobertura-servico-divida.md) | Calcula o índice de cobertura do serviço da dívida. |
| [IndiceLiquidezCorrente](indice-liquidez-corrente.md) | Calcula o índice de liquidez corrente. |
| [IndiceLiquidezImediata](indice-liquidez-imediata.md) | Calcula o índice de liquidez imediata, considerando só o dinheiro e as aplicações de curto prazo. |
| [IndiceLiquidezSeca](indice-liquidez-seca.md) | Calcula o índice de liquidez seca, que desconsidera os estoques. |
| [MargemBruta](margem-bruta.md) | Calcula a margem bruta. |
| [MargemDeSeguranca](margem-de-seguranca.md) | Margem de segurança: (vendas − ponto de equilíbrio) / vendas. |
| [MargemLiquida](margem-liquida.md) | Calcula a margem líquida. |
| [MargemOperacional](margem-operacional.md) | Calcula a margem operacional. |
| [MultiplicadorAlavancagem](multiplicador-alavancagem.md) | Calcula o multiplicador de alavancagem (quantas vezes o ativo é maior que o patrimônio líquido). |
| [NecessidadeCapitalDeGiro](necessidade-capital-de-giro.md) | Necessidade de capital de giro: ativo cíclico (operacional) menos passivo cíclico. |
| [ParticipacaoCapitalTerceiros](participacao-capital-terceiros.md) | Calcula a participação de capital de terceiros em relação ao patrimônio líquido. |
| [PontoEquilibrioContabil](ponto-equilibrio-contabil.md) | Ponto de equilíbrio contábil em unidades: custos fixos / margem de contribuição unitária. |
| [PontoEquilibrioEconomico](ponto-equilibrio-economico.md) | Ponto de equilíbrio econômico em unidades: (custos fixos + lucro desejado) / margem de contribuição unitária. |
| [PontoEquilibrioEmReceita](ponto-equilibrio-em-receita.md) | Ponto de equilíbrio contábil em receita: custos fixos / índice da margem de contribuição. |
| [PontoEquilibrioFinanceiro](ponto-equilibrio-financeiro.md) | Ponto de equilíbrio financeiro em unidades: (custos fixos − custos não desembolsáveis) / margem de contribuição unitária. |
| [PrazoMedioEstocagemPorGiro](prazo-medio-estocagem-por-giro.md) | Calcula o prazo médio de estocagem a partir do giro do estoque. |
| [PrazoMedioPagamento](prazo-medio-pagamento.md) | Calcula o prazo médio de pagamento aos fornecedores. |
| [PrazoMedioRecebimento](prazo-medio-recebimento.md) | Calcula o prazo médio de recebimento a partir das contas a receber e da receita. |
| [PrazoMedioRecebimentoPorGiro](prazo-medio-recebimento-por-giro.md) | Calcula o prazo médio de recebimento a partir do giro das contas a receber. |
| [ROA](roa.md) | Calcula o retorno sobre o ativo total (ROA). |
| [ROE](roe.md) | Calcula o retorno sobre o patrimônio líquido (ROE). |
| [ROI](roi.md) | Calcula o retorno sobre o investimento (ROI). |
| [ROIC](roic.md) | Calcula o retorno sobre o capital investido (ROIC). |
| [RetornoSobreAtivoLiquido](retorno-sobre-ativo-liquido.md) | Calcula o retorno sobre o ativo líquido (ativo fixo mais capital de giro). |
| [ValorEconomicoAgregado](valor-economico-agregado.md) | Calcula o valor econômico agregado no período (lucro econômico). |
