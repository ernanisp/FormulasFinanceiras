<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Contábil

## `Contabil`

Demonstração do resultado, equação patrimonial e depreciação.

Valores em moeda (a mesma em todos os argumentos). As fórmulas da equação patrimonial e da demonstração do resultado não validam o sinal: patrimônio, lucro e resultado negativos são legítimos (prejuízo, passivo a descoberto).

## Constantes

| Nome | Valor | Descrição |
|---|---|---|
| `PrazoVidaUtilFiscalInstalacoes` | `10` | Prazo de vida útil fiscal das instalações: 10 anos (taxa de 10% ao ano). Fonte: IN RFB 1.700/2017, Anexo III, linha "INSTALAÇÕES", sem referência NCM. |
| `PrazoVidaUtilFiscalEdificacoes` | `25` | Prazo de vida útil fiscal das edificações: 25 anos (taxa de 4% ao ano). Fonte: IN RFB 1.700/2017, Anexo III, linha "EDIFICAÇÕES", sem referência NCM. A quota começa na conclusão e no início da utilização, e o valor do terreno não se deprecia (RIR/2018, art. 318). |

## Fórmulas

| Fórmula | O que calcula |
|---|---|
| [AliquotaIRJurosSobreCapitalProprio](aliquota-ir-juros-sobre-capital-proprio.md) | Obtém a alíquota do IR na fonte sobre juros sobre capital próprio na data do pagamento ou do crédito. |
| [AtivoTotal](ativo-total.md) | Calcula o ativo total pela equação patrimonial. |
| [DepreciacaoFiscal](depreciacao-fiscal.md) | Quota de depreciação fiscal do período: `custo × taxa × coeficiente × meses / 12`, limitada ao que falta depreciar do custo. |
| [DepreciacaoLinear](depreciacao-linear.md) | Calcula a depreciação linear por período. |
| [DepreciacaoSaldoDecrescente](depreciacao-saldo-decrescente.md) | Calcula a depreciação do período pelo método do saldo decrescente. |
| [DepreciacaoSaldoDecrescenteComTrocaParaLinear](depreciacao-saldo-decrescente-com-troca-para-linear.md) | Calcula a depreciação do período pelo saldo decrescente, trocando para o método linear quando ele der cota maior. |
| [DepreciacaoSaldoDecrescenteDuplo](depreciacao-saldo-decrescente-duplo.md) | Calcula a depreciação do período pelo saldo decrescente com fator sobre a taxa linear (saldo duplo, por padrão). |
| [DepreciacaoSomaDosDigitos](depreciacao-soma-dos-digitos.md) | Calcula a depreciação do período pelo método da soma dos dígitos dos anos. |
| [DepreciacaoUnidadesProduzidas](depreciacao-unidades-produzidas.md) | Calcula a depreciação do período pelo método das unidades produzidas. |
| [EBIT](ebit.md) | Calcula o EBIT (lucro antes dos juros e do imposto de renda). |
| [EBITDA](ebitda.md) | Calcula o EBITDA (lucro antes de juros, impostos, depreciação e amortização). |
| [IRJurosSobreCapitalProprio](ir-juros-sobre-capital-proprio.md) | Calcula o IR na fonte sobre juros sobre capital próprio. |
| [LimiteJurosSobreCapitalProprio](limite-juros-sobre-capital-proprio.md) | Calcula o limite dos juros sobre capital próprio de um período. |
| [LucroBruto](lucro-bruto.md) | Calcula o lucro bruto. |
| [LucroLiquido](lucro-liquido.md) | Calcula o lucro líquido a partir do lucro bruto e das deduções. |
| [LucroOperacional](lucro-operacional.md) | Calcula o lucro operacional. |
| [MargemContribuicaoUnitaria](margem-contribuicao-unitaria.md) | Calcula a margem de contribuição unitária. |
| [PassivoTotal](passivo-total.md) | Calcula o passivo total pela equação patrimonial. |
| [PatrimonioLiquido](patrimonio-liquido.md) | Calcula o patrimônio líquido pela equação patrimonial. |
| [PrazoVidaUtilFiscal](prazo-vida-util-fiscal.md) | Obtém o prazo de vida útil admissível de um bem pela sua classificação NCM, em anos. |
| [ReceitaLiquida](receita-liquida.md) | Calcula a receita líquida de vendas. |
| [TaxaDepreciacaoAnual](taxa-depreciacao-anual.md) | Taxa anual de depreciação linear de uma vida útil em anos: `1 / vida útil`. |
| [TaxaDepreciacaoFiscal](taxa-depreciacao-fiscal.md) | Obtém a taxa anual de depreciação fiscal de um bem pela sua classificação NCM. |
| [ValorContabil](valor-contabil.md) | Calcula o valor contábil líquido de um bem. |
| [VidaUtilBemUsado](vida-util-bem-usado.md) | Calcula a vida útil fiscal de um bem adquirido usado, em anos. |
| [VidaUtilPelaTaxa](vida-util-pela-taxa.md) | Vida útil em anos de uma taxa anual de depreciação linear: `1 / taxa`. |
