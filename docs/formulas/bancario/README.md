<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Bancário

## `Bancario`

Crédito e indicadores bancários: parcelas, tabelas Price e SAC, saldo devedor, LTV e comprometimento de renda.

Valores em moeda, taxas em fração (0,01 = 1%) na mesma unidade de tempo dos períodos (por exemplo, taxa mensal para parcelas mensais). As parcelas são de fim de período (postecipadas), salvo onde dito o contrário. Os encargos regulatórios (CET, IOF, boleto em atraso e antecipação de recebíveis) estão no mesmo tipo, em `Bancario.Regulatorio.cs`.

## `LinhaAmortizacao`

Uma linha de um cronograma de financiamento, gerada por `Bancario.TabelaPrice` ou `Bancario.TabelaSAC`.

Todos os valores são em moeda. Em cada linha, Parcela = Juros + Amortização e Saldo devedor = saldo anterior − Amortização.

## `PoliticaArredondamento`

Política de arredondamento dos valores do cronograma.

Não há norma geral do BCB, do CMN ou da CVM que defina o arredondamento de parcela, juros e amortização (ver `docs/parametros-regulatorios.md`, item 9): é convenção do contrato ou da instituição. Por isso o modo de arredondamento não tem padrão: quem chama escolhe.

## Constantes

| Nome | Valor | Descrição |
|---|---|---|
| `MaximoDeParcelas` | `1500000000` | Número máximo de parcelas das tabelas Price e SAC: 1.500.000.000. Acima disso o cronograma não cabe na memória; o limite evita um `OutOfMemoryException` opaco. |

## Fórmulas

| Fórmula | O que calcula |
|---|---|
| [AmortizacaoAcumulada](amortizacao-acumulada.md) | Soma as amortizações das parcelas de um intervalo da tabela Price. |
| [AmortizacaoDaParcela](amortizacao-da-parcela.md) | Calcula a amortização contida numa parcela da tabela Price. |
| [AntecipacaoDeRecebiveis](antecipacao-de-recebiveis.md) | Valor líquido recebido ao antecipar recebíveis: cada título descontado a juros compostos pela taxa mensal, com o prazo em dias sobre um mês de 30 dias, menos a tarifa. |
| [CET](cet.md) | Custo Efetivo Total anual: a TIR anual do fluxo de caixa do crédito, com todos os valores recebidos e pagos pelo cliente, arredondada para 2 casas em percentual (4 casas na fração). |
| [ComprometimentoDeRenda](comprometimento-de-renda.md) | Calcula o comprometimento de renda: a fatia da renda bruta mensal tomada pelas parcelas. |
| [EmprestimosSobreDepositos](emprestimos-sobre-depositos.md) | Calcula o índice de empréstimos sobre depósitos (loan-to-deposit) de uma instituição. |
| [IOFCredito](iof-credito.md) | IOF de uma operação de crédito com pagamento único: `principal × (alíquota diária × min(dias, 365) + alíquota adicional)`. |
| [IOFCreditoParcelado](iof-credito-parcelado.md) | IOF de um crédito pago em parcelas: a alíquota diária incide sobre cada principal amortizado, pelo prazo até a sua parcela, e a adicional sobre o principal total. |
| [IndiceEficiencia](indice-eficiencia.md) | Calcula o índice de eficiência: despesas não financeiras em relação às receitas. |
| [JurosAcumulados](juros-acumulados.md) | Soma os juros das parcelas de um intervalo da tabela Price. |
| [JurosDaParcela](juros-da-parcela.md) | Calcula os juros contidos numa parcela da tabela Price. |
| [LTV](ltv.md) | Calcula o LTV (loan-to-value): a razão entre o valor financiado e o valor da garantia. |
| [ParcelaComBalao](parcela-com-balao.md) | Calcula a parcela de um financiamento com pagamento de balão no fim do prazo. |
| [ParcelaPrice](parcela-price.md) | Calcula a parcela fixa de um financiamento pela tabela Price. |
| [RAROC](raroc.md) | Calcula o RAROC (retorno ajustado ao risco sobre o capital). |
| [SaldoDevedor](saldo-devedor.md) | Calcula o saldo devedor de um financiamento depois de pagas algumas parcelas. |
| [TabelaPrice](tabela-price.md) | Gera o cronograma de um financiamento pela tabela Price (parcelas iguais, juros sobre o saldo). |
| [TabelaSAC](tabela-sac.md) | Gera o cronograma de um financiamento pelo SAC (amortização constante, parcelas decrescentes). |
| [TaxaEfetivaDeAntecipacao](taxa-efetiva-de-antecipacao.md) | Taxa mensal efetiva de uma antecipação: o que saiu de valor de face contra o que entrou. |
| [ValorBoletoEmAtraso](valor-boleto-em-atraso.md) | Valor de um boleto pago em atraso: multa única mais juros simples pro rata dia sobre o valor. |
