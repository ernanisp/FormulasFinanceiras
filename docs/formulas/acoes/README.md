<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Ações

## `Acoes`

Indicadores e modelos de avaliação de ações: LPA, múltiplos (inclusive EV/EBITDA), dividendos, beta, CAPM e Gordon.

Taxas e razões são sempre frações (0,04 = 4%), valores monetários na mesma moeda e quantidades em unidades de ações. Os métodos que dividem lançam `ArgumentOutOfRangeException` quando o divisor é zero.

## Fórmulas

| Fórmula | O que calcula |
|---|---|
| [Beta](beta.md) | Calcula o beta de um ativo a partir das séries de retornos do ativo e do mercado. |
| [CAPM](capm.md) | Calcula a taxa de retorno exigida pelo CAPM (Capital Asset Pricing Model). |
| [CoberturaDividendos](cobertura-dividendos.md) | Calcula a cobertura de dividendos. |
| [DividendYield](dividend-yield.md) | Calcula o dividend yield. |
| [DividendoPorAcao](dividendo-por-acao.md) | Calcula o dividendo por ação. |
| [GanhoCapital](ganho-capital.md) | Calcula o ganho de capital percentual de uma ação. |
| [IndiceRetencao](indice-retencao.md) | Calcula o índice de retenção de lucros. |
| [LPA](lpa.md) | Calcula o lucro por ação (LPA) básico. |
| [LPADiluido](lpa-diluido.md) | Calcula o lucro por ação (LPA) diluído, somando as ações potenciais ao denominador. |
| [LucroEstimado](lucro-estimado.md) | Calcula o lucro estimado a partir da receita e das despesas projetadas. |
| [LucroEstimadoPorMargem](lucro-estimado-por-margem.md) | Calcula o lucro estimado a partir da receita projetada e da margem líquida projetada. |
| [ModeloGordon](modelo-gordon.md) | Calcula o preço justo de uma ação pelo modelo de crescimento constante de Gordon. |
| [PEG](peg.md) | Calcula o índice PEG (preço/lucro ajustado pelo crescimento do lucro). |
| [Payout](payout.md) | Calcula o payout (parcela do lucro distribuída como dividendos). |
| [PrecoSobreLucro](preco-sobre-lucro.md) | Calcula o múltiplo preço/lucro (P/L). |
| [PrecoSobreReceita](preco-sobre-receita.md) | Calcula o múltiplo preço/receita por ação (P/S). |
| [PrecoSobreValorPatrimonial](preco-sobre-valor-patrimonial.md) | Calcula o múltiplo preço/valor patrimonial (P/VP). |
| [RetornoPeriodo](retorno-periodo.md) | Calcula o retorno do período sobre o investimento inicial. |
| [RetornoTotal](retorno-total.md) | Calcula o retorno total percentual de uma ação, incluindo dividendos. |
| [RetornoTotalEmValor](retorno-total-em-valor.md) | Calcula o retorno total de uma ação em valor monetário, incluindo dividendos. |
| [RetornoTotalPorComponentes](retorno-total-por-componentes.md) | Calcula o retorno total somando seus componentes: dividend yield e ganho de capital. |
| [TaxaCrescimentoSustentavel](taxa-crescimento-sustentavel.md) | Calcula a taxa de crescimento sustentável dos lucros. |
| [TaxaRetornoExigida](taxa-retorno-exigida.md) | Calcula a taxa de retorno exigida a partir do dividend yield e do crescimento (inverso do modelo de Gordon). |
| [VPA](vpa.md) | Calcula o valor patrimonial por ação (VPA). |
| [ValorDaFirma](valor-da-firma.md) | Calcula o valor da firma (EV, enterprise value). |
| [ValorDaFirmaSobreEBITDA](valor-da-firma-sobre-ebitda.md) | Calcula o múltiplo valor da firma sobre EBITDA (EV/EBITDA). |
