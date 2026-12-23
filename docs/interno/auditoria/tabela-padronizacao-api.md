# Padronização da API: proposta para aprovação

> Etapa 6 do [plano da auditoria](plano-evolucao.md), item C-16 do [ACHADOS.md](achados.md), com a
> decisão D-1 (a): padronizar agora, em alpha, numa etapa só. **Aprovada em 30/10/2026 e aplicada** (grupos A a E em
> commits separados; F, opção a, só documentação).

## Regras propostas

1. **Siglas em maiúsculas**, como já são `CDI`, `IOF`, `LTN`, `TIR`, `VPL`, `ROE`, `WACC`: `VNA`, `CDB`, `LCI`, `IR`.
2. **Conversões: origem `Para` destino**, como `TaxaOverParaEfetiva`.
3. **Ordem dos parâmetros: valores e coleções, depois taxa, depois prazo ou datas.** É a ordem de `ValorFuturo`, `DurationMacaulay`, `TIRM`, `PaybackDescontado` e `XTIR`; o `XVPL` é a exceção.
4. **Tipos: `int` para contagem exata** de dias ou períodos (`du`, dias corridos, índice de parcela, linhas de um cronograma); **`decimal` quando a fórmula aceita fração** (prazo médio, `PGTO` do Excel).
5. **Nomes de parâmetro**: um nome por conceito (`taxaPorPeriodo`, `numeroPeriodos`, `valorFace`). `valorNominal` fica nos descontos e no Tesouro, porque é o termo da norma e da STN.

## Grupo A: siglas (recomendo aplicar)

| Atual | Novo | Observação |
|---|---|---|
| `RendaFixa.VnaProjetadoLFT` | `RendaFixa.VNAProjetadoLFT` | |
| `RendaFixa.VnaProjetadoNTNB` | `RendaFixa.VNAProjetadoNTNB` | |
| `RendaFixa.CompararCdbELci` | `RendaFixa.CompararCDBComLCI` | `...CDBELCI` seria ilegível |
| `ComparacaoCdbLci` (tipo) | `ComparacaoCDBLCI` | |
| `ComparacaoCdbLci.RendimentoLiquidoCdb` | `RendimentoLiquidoCDB` | |
| `ComparacaoCdbLci.RendimentoLiquidoLci` | `RendimentoLiquidoLCI` | |
| `ComparacaoCdbLci.TaxaAnualCdbEquivalente` | `TaxaAnualCDBEquivalente` | |
| `RendaFixa.ImpostoDeRendaRegressivo` | `RendaFixa.IRRegressivo` | combina com `AliquotaIRRegressivo`, `DiasParaIR` e `Contabil.IRJurosSobreCapitalProprio` |

## Grupo B: direção do nome (recomendo aplicar)

| Atual | Novo |
|---|---|
| `MatematicaFinanceira.TaxaEfetivaDeNominal(taxaNominal, capitalizacoes)` | `TaxaNominalParaEfetiva` |
| `MatematicaFinanceira.TaxaNominalDeEfetiva(taxaEfetiva, capitalizacoes)` | `TaxaEfetivaParaNominal` |

`TaxaOverParaEfetiva` e `TaxaEfetivaParaOver` já seguem a regra. `TaxaEfetivaDeAntecipacao` não é conversão e fica.

## Grupo C: ordem dos parâmetros (recomendo aplicar)

| Atual | Novo |
|---|---|
| `AnaliseInvestimentos.XVPL(taxaAnual, fluxos, datas)` | `XVPL(fluxos, datas, taxaAnual)` |

Alternativa: manter a ordem do `XVPL` do Excel (taxa primeiro) e mover `VPL`, `TIRM`, `PaybackDescontado` etc.; mexe em muito mais métodos, então não recomendo.

**Sem mudança, só documentar** (entra no `guia-de-uso.md`): o `VPL` recebe o investimento fora dos fluxos (como o `VPL` do Excel, com o primeiro fluxo no período 1), enquanto `TIR`, `XTIR`, `XVPL` e `Payback` recebem o investimento como primeiro fluxo, no período 0 (como no Excel). Unificar mudaria o resultado numérico.

## Grupo D: tipos (recomendo aplicar só os dois primeiros)

| Atual | Novo | Risco |
|---|---|---|
| `Contabil.DepreciacaoSomaDosDigitos(..., decimal periodo)` | `int periodo` (igual a `...Duplo` e `...ComTrocaParaLinear`) | baixo: função nova, sem nome antigo |
| `MatematicaFinanceira.TaxaOverParaEfetiva(..., decimal diasUteis)` e `TaxaEfetivaParaOver` | `int diasUteis` (como `PrecoLTN`, `ValorPresenteDiasUteis`) | baixo: função nova; deixa de aceitar du fracionário |
| `Bancario.ParcelaPrice(..., decimal numeroParcelas)` | **mantém `decimal`** | o nome antigo `CalcLoanPayment` chama essa função e o golden master tem prazo fracionário |
| `RendaFixa.RentabilidadeAnualizadaSimples(..., decimal diasAteVencimento)` | **mantém `decimal`** | `CalcBondEquivalentYield` (1.3.1) aceita dias fracionários |
| `Bancario.TaxaEfetivaDeAntecipacao(..., decimal prazoMedioEmDias)` | **mantém `decimal`** | prazo médio é média, pode ser fracionário |

## Grupo E: nomes de parâmetro (recomendo aplicar)

Só afeta quem chama com argumento nomeado e o `ParamName` das exceções (os testes que conferem `ParamName` mudam junto).

| Método | Atual | Novo |
|---|---|---|
| `Bancario.TaxaEfetivaDeAntecipacao` | `valorDeFace` | `valorFace` |
| `MatematicaFinanceira.ValorFuturoCapitalizacaoContinua`, `ValorPresenteCapitalizacaoContinua`, `ValorFuturoSerieCapitalizacaoContinua` | `taxa`, `prazo` | `taxaPorPeriodo`, `numeroPeriodos` |
| `MatematicaFinanceira.TempoDuplicacaoCapitalizacaoContinua` | `taxa` | `taxaPorPeriodo` |
| `RendaFixa.PrecoZeroCupom`, `TaxaZeroCupom` | `taxa`, `prazo` | `taxaPorPeriodo`, `numeroPeriodos` |

`MatematicaFinanceira.TaxaEquivalente(taxa, periodosOrigem, periodosDestino)` fica: aqui `taxa` é a taxa de origem e o nome diz o que ela é.

## Grupo F: validação das funções irmãs (decisão sua)

`Bancario.ParcelaPrice` aceita `valorFinanciado ≤ 0`; `TabelaPrice` rejeita.

- **(a) Manter e documentar (recomendo).** `ParcelaPrice` é a fórmula do `PGTO` do Excel e aceita qualquer sinal; `CalcLoanPayment` (1.3.1) a chama e o golden master tem caso com principal negativo. A tabela rejeita porque um cronograma com principal ≤ 0 não faz sentido.
- **(b) Rejeitar `≤ 0` em `ParcelaPrice`.** Muda resultado do nome antigo e exige regra nova em `Divergencias.cs`, com fonte.

## Independente de D-1 (faço junto)

- Nota no `guia-de-uso.md`: `ReadOnlySpan<T>` não aceita `List<T>` nem LINQ sem `.ToArray()` (ou `CollectionsMarshal.AsSpan(lista)`).

## Como será aplicado

- Renomeações de **métodos e tipos**: o nome antigo **não fica** (a biblioteca está em 2.0.0-alpha e não tem consumidores). Cada nome antigo da camada `FormulasFinanceiras.Compatibilidade` continua e passa a apontar para o nome novo.
- Um commit por grupo, com os testes e a documentação (README, GUIA-DE-USO, PARAMETROS, XML doc) atualizados no mesmo commit.
- O `CHANGELOG.md` ganha uma lista "nome atual → nome novo" em "Quebra de compatibilidade".
- Aceite: build sem avisos, todos os testes verdes, golden master sem regra nova (os nomes novos não afetam os 1.997 casos, que passam pela camada de compatibilidade).
