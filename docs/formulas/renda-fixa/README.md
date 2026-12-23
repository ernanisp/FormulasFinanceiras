<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Renda fixa

## `RendaFixa`

Títulos de renda fixa: preço e taxa de zero-cupom, rendimento corrente, taxa ao vencimento, duration e convexidade, taxas equivalentes, CDI, títulos públicos federais (Tesouro Direto) e tributação de pessoa física.

Taxas são sempre frações (0,10 = 10% a.a.) e valores monetários são `Decimal`. Nos métodos de títulos públicos a base é de 252 dias úteis: `du` é a contagem de dias úteis da liquidação (inclusive) ao vencimento (exclusive), a mesma de `CalendarioAnbima.DiasUteis`. Comparações entre CDB e LCI/LCA usam dias corridos e base de 365 dias.

A classe é `partial`: este arquivo traz o núcleo (zero-cupom, taxa ao vencimento, duration e taxas equivalentes), o arquivo do Tesouro traz CDI e títulos públicos, e o de tributação traz o IR regressivo. Os pontos marcados como `A CONFIRMAR` estão em `docs/parametros-regulatorios.md`.

## `ComparacaoCDBLCI`

Resultado da comparação entre um CDB tributado e uma LCI/LCA isenta para pessoa física.

## `TributacaoResgate`

Resultado da tributação de um resgate de renda fixa: IOF regressivo e IR da tabela regressiva.

## Fórmulas

| Fórmula | O que calcula |
|---|---|
| [AliquotaIOFRegressivo](aliquota-iof-regressivo.md) | Obtém o limite do IOF regressivo, em fração do rendimento, para um prazo em dias corridos. |
| [AliquotaIRRegressivo](aliquota-ir-regressivo.md) | Obtém a alíquota da tabela regressiva de IR para um prazo em dias corridos. |
| [CompararCDBComLCI](comparar-cdb-com-lci.md) | Compara um CDB tributado com uma LCI/LCA isenta (Lei 11.033/2004, art. 3º, II e IV) por taxa anual efetiva, para um prazo em dias corridos (base de 365 dias). |
| [Convexidade](convexidade.md) | Calcula a convexidade de fluxos em períodos igualmente espaçados. |
| [CotacaoLFT](cotacao-lft.md) | Calcula a cotação da LFT, em %, pelo ágio ou deságio sobre a Selic, pela regra da STN. |
| [CotacaoNTNB](cotacao-ntnb.md) | Calcula a cotação da NTN-B (cupom de 6% a.a.), em %, pela taxa real, pela regra da STN. |
| [CupomPagoTesouro](cupom-pago-tesouro.md) | Calcula o cupom semestral pago pela STN na data de pagamento ou no vencimento. |
| [CupomSemestral](cupom-semestral.md) | Calcula o cupom semestral equivalente a uma taxa anual, em decimal cheio. |
| [DiasParaIR](dias-para-ir.md) | Calcula o prazo da aplicação em dias corridos, para a tabela regressiva. |
| [DurationMacaulay](duration-macaulay.md) | Calcula a duration de Macaulay de fluxos em períodos igualmente espaçados. |
| [DurationModificada](duration-modificada.md) | Calcula a duration modificada a partir da duration de Macaulay. |
| [FatorAcumuladoCDI](fator-acumulado-cdi.md) | Calcula o Fator DI de uma sequência de taxas DI anuais, uma por dia útil, para uma aplicação que rende `percentualDoCDI` do CDI (1 = 100%), pela regra da B3. |
| [FatorDiarioDI](fator-diario-di.md) | Calcula o fator de um dia útil de uma taxa DI anual, pela regra da B3. |
| [IOFRegressivo](iof-regressivo.md) | Calcula o IOF regressivo de um resgate de renda fixa com menos de 30 dias. |
| [IRRegressivo](ir-regressivo.md) | Calcula o IR sobre o rendimento pela tabela regressiva. Rendimento negativo não gera imposto. |
| [PrecoLFT](preco-lft.md) | Calcula o PU da LFT: o VNA projetado vezes a cotação, pela regra da STN. |
| [PrecoLTN](preco-ltn.md) | Calcula o PU da LTN: o valor nominal descontado pela taxa anual, pela regra da STN. |
| [PrecoNTNB](preco-ntnb.md) | Calcula o PU da NTN-B: VNA projetado × cotação, pela taxa real, pela regra da STN. |
| [PrecoNTNF](preco-ntnf.md) | Calcula o PU da NTN-F (cupom de 10% a.a.), pelos du de cada fluxo, pela regra da STN. |
| [PrecoTituloComCupons](preco-titulo-com-cupons.md) | Calcula o PU de um título com cupons semestrais, em decimal cheio: cada cupom, e o valor base no último fluxo, descontados pela taxa anual. |
| [PrecoZeroCupom](preco-zero-cupom.md) | Calcula o preço (valor presente) de um título zero-cupom. |
| [RendimentoCorrente](rendimento-corrente.md) | Calcula o rendimento corrente (current yield) de um título. |
| [RendimentoLiquidoRegressivo](rendimento-liquido-regressivo.md) | Calcula o rendimento líquido, depois do IR da tabela regressiva. |
| [RentabilidadeAnualizadaSimples](rentabilidade-anualizada-simples.md) | Calcula a rentabilidade anualizada simples (juros lineares) de uma compra a preço de desconto. |
| [TaxaAoVencimento](taxa-ao-vencimento.md) | Calcula a taxa ao vencimento (YTM) exata de um título com cupons periódicos. |
| [TaxaAoVencimentoAproximada](taxa-ao-vencimento-aproximada.md) | Calcula a taxa aproximada ao vencimento (YTM aproximada) de um título com cupom. |
| [TaxaEquivalenteTributada](taxa-equivalente-tributada.md) | Calcula a taxa tributada equivalente a uma taxa isenta de imposto de renda. |
| [TaxaLTN](taxa-ltn.md) | Calcula a taxa anual implícita no PU de uma LTN, pela regra da STN. |
| [TaxaZeroCupom](taxa-zero-cupom.md) | Calcula a taxa de um título zero-cupom a partir do preço pago. |
| [TributarResgate](tributar-resgate.md) | Calcula o IOF regressivo e o IR da tabela regressiva de um resgate de renda fixa. |
| [VNAProjetadoLFT](vna-projetado-lft.md) | Projeta o VNA da LFT por um dia útil pela Meta Selic, pela regra da STN. |
| [VNAProjetadoNTNB](vna-projetado-ntnb.md) | Projeta o VNA da NTN-B do dia 15 até a liquidação pela projeção do IPCA, pela regra da STN. |
| [ValorPresenteDiasUteis](valor-presente-dias-uteis.md) | Calcula o valor presente de um fluxo, descontado em base 252 dias úteis, em decimal cheio. |
| [VariacaoPrecoEstimada](variacao-preco-estimada.md) | Estima a variação percentual do preço de um título para uma variação da taxa. |
