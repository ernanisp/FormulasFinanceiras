<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Análise de investimentos

## `AnaliseInvestimentos`

Avaliação de projetos e investimentos: VPL, TIR, payback, VAUE e fluxos de caixa livres.

Os fluxos são valores em moeda, com a convenção de sinal do fluxo de caixa: saídas (investimentos) negativas e entradas positivas. Os períodos são igualmente espaçados e o primeiro fluxo de uma sequência está no período 0, salvo onde dito o contrário. As taxas são frações (0,04 = 4%) na mesma unidade de tempo dos períodos.

## Fórmulas

| Fórmula | O que calcula |
|---|---|
| [FluxoCaixaLivreAcionista](fluxo-caixa-livre-acionista.md) | Calcula o fluxo de caixa livre para o acionista (FCFE). |
| [FluxoCaixaLivreEmpresa](fluxo-caixa-livre-empresa.md) | Calcula o fluxo de caixa livre para a empresa (FCFF). |
| [Payback](payback.md) | Calcula o payback simples de fluxos irregulares, em períodos, com interpolação linear. |
| [PaybackDescontado](payback-descontado.md) | Calcula o payback descontado de fluxos irregulares, em períodos, com interpolação linear. |
| [PaybackDescontadoFluxoConstante](payback-descontado-fluxo-constante.md) | Calcula o payback descontado de um investimento com fluxo constante por período, por fórmula fechada. |
| [PaybackSimplesFluxoConstante](payback-simples-fluxo-constante.md) | Calcula o payback simples de um investimento com fluxo constante por período. |
| [TIR](tir.md) | Calcula a taxa interna de retorno de fluxos em períodos igualmente espaçados (Excel `TIR`). |
| [TIRM](tirm.md) | Calcula a taxa interna de retorno modificada (Excel `MTIR`). |
| [VPL](vpl.md) | Calcula o valor presente líquido de um projeto com investimento inicial e fluxos futuros. |
| [ValorAnualUniformeEquivalente](valor-anual-uniforme-equivalente.md) | Calcula o valor anual uniforme equivalente (VAUE) de um projeto a partir do seu VPL. |
| [WACC](wacc.md) | Calcula o custo médio ponderado de capital (WACC). |
| [XTIR](xtir.md) | Calcula a taxa interna de retorno anual de fluxos em datas quaisquer, base de 365 dias corridos (Excel `XTIR`). |
| [XVPL](xvpl.md) | Calcula o valor presente líquido de fluxos em datas quaisquer, base de 365 dias corridos (Excel `XVPL`). |
