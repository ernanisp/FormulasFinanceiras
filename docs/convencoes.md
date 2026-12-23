# Convenções

O que vale em toda a biblioteca. Quando uma função foge de uma regra, o `<remarks>` do método diz.

## Taxas

- **Sempre em fração**: `0,04` é 4%, `0,0038` é 0,38%. Nenhuma função devolve percentual vezes 100.
  A formatação (`P2`, por exemplo) fica na camada de apresentação.
- **A unidade de tempo da taxa tem que ser a do prazo.** Taxa mensal com prazo em meses, anual com
  anos. Para converter, use `MatematicaFinanceira.TaxaEquivalente(taxa, periodosOrigem, periodosDestino)`.
- Taxa de capitalização composta precisa ser maior que −100%. Abaixo disso a função lança
  `ArgumentOutOfRangeException`.
- Taxa zero é aceita nas séries uniformes (o resultado é o limite, como no Excel), em vez de dividir
  por zero.

## Prazos e bases de dias

- Funções de prazo médio e anualização recebem `BaseDias`: `Corridos360`, `Corridos365` (padrão, o
  da biblioteca original) e `Uteis252` (mercado financeiro brasileiro).
- **Dias úteis** (`CalendarioAnbima`): a contagem inclui a data de liquidação e exclui a de
  vencimento, a convenção do Tesouro Direto. Feriado que cai em fim de semana não é deslocado.
- **Calendário**: só 2025 a 2099 estão conferidos. Qualquer data fora disso lança
  `ArgumentOutOfRangeException`, em fim de semana ou não, em vez de devolver um calendário não
  conferido.
- `XVPL` e `XTIR` usam base de 365 dias corridos. `CET` usa o `XTIR`; a base de 365 dias corridos é a do art. 4º da
  Res. CMN 4.881/2020 (conferida no texto oficial em 01/10/2026).
- A contagem de dias do IR (`RendaFixa.DiasParaIR`) só subtrai as datas, sem somar um dia: é a
  regra do CTN, art. 210, a mesma da IN RFB 1.585, art. 4º, I. Nenhuma norma do IR a escreve de
  forma expressa (ver [parametros-regulatorios.md](parametros-regulatorios.md), item 3).

## Sinais

- Valores entram **positivos**, como no enunciado. `PagamentoPorValorPresente(1000, i, n)` devolve a
  parcela positiva, diferente do `PGTO` do Excel, que devolve negativo para um valor presente
  positivo. Quem compara com planilha precisa inverter o sinal.
- **Fluxos de caixa** (`TIR`, `XTIR`, `VPL`, `Payback`, `CET`) usam o sinal como o cliente vive o
  fluxo: saídas negativas, entradas positivas. `TIR` e `XTIR` exigem pelo menos um fluxo de cada
  sinal.
- Valores contábeis podem ser negativos (prejuízo, passivo a descoberto): a biblioteca não valida o
  sinal de patrimônio, lucro ou resultado.

## Arredondamento e precisão

- **Nada é arredondado dentro das fórmulas.** O `decimal` volta cheio.
- Tabelas Price e SAC recebem uma `PoliticaArredondamento`. O padrão (`default`) é
  `PoliticaArredondamento.Nenhuma`: não arredonda. Não existe norma geral para o arredondamento de
  parcela, juros e amortização: é convenção do contrato ou da instituição, então, quando se pede
  arredondamento, o modo (`MidpointRounding`) não tem padrão e quem chama escolhe.
- `CET` arredonda a taxa anual em 4 casas da fração (2 casas em percentual), como a Res. CMN
  4.881/2020, mas o modo de arredondamento também é parâmetro obrigatório.
- Taxas sem fórmula fechada (`TIR`, `XTIR`, `TaxaSeriePorValorPresente`, `TaxaAoVencimento`) saem
  por cálculo iterativo em `double`, com cerca de 15 dígitos. Os exemplos arredondam em 12 casas.
- A potência com expoente inteiro é exata em `decimal`, com cerca de 28 dígitos. Com expoente
  fracionário o cálculo passa por `double`, com cerca de 15 dígitos; o resultado pode diferir no
  último dígito entre sistemas operacionais.
- Tesouro e CDI seguem, desde 15/10/2026, a Tabela 3 da STN (precisão de cada etapa do PU) e o
  caderno de fórmulas da B3 (fator do CDI), com os exemplos oficiais nos testes. As duas fontes não
  escrevem a regra de empate do arredondamento (ver
  [parametros-regulatorios.md](parametros-regulatorios.md)).

## Resultados que podem não existir

- `Payback` e `PaybackDescontado` de fluxos irregulares devolvem `null` quando o projeto nunca se
  paga. Com fluxo constante, `PaybackDescontadoFluxoConstante` lança `ArgumentException` nesse caso.
- Funções que dividem lançam, em geral, `ArgumentOutOfRangeException` com o nome do parâmetro que é o divisor
  quando ele é zero.

## Validação

- Argumento inválido lança `ArgumentException` ou `ArgumentOutOfRangeException`, com mensagem em
  português e o nome do parâmetro. A biblioteca não deixa vazar `DivideByZeroException`,
  `NullReferenceException` nem `InvalidCastException`.
- `OverflowException` só aparece quando o resultado estoura o `decimal` de verdade, com mensagem em
  português. Quando a conta não tem resultado real (NaN, como potência fracionária de base negativa),
  a função lança `ArgumentOutOfRangeException`, porque o argumento está fora do domínio da fórmula.
- A validação rejeita só o que a fórmula não calcula ou o que daria um resultado sem sentido.

## Valores regulatórios

- Nenhuma alíquota, prazo ou teto é codificado sem norma citada no `<remarks>`. O que não foi
  confirmado vira **parâmetro obrigatório, sem padrão** (IOF, multa e juros de boleto). O mesmo vale
  para o que depende da operação de quem chama, mesmo confirmado (coeficiente de turnos da
  depreciação fiscal).
- Tabela oficial embutida no código é testada contra uma cópia byte a byte da fonte, guardada em
  `tests/FormulasFinanceiras.Testes/Referencia/Fontes` (por exemplo, o Anexo III da IN RFB 1.700/2017). Linha em que a fonte
  publicada está errada entra no teste como exceção nomeada, com a correção e a fonte dela.
- Os itens pendentes e o status de cada fonte estão em
  [parametros-regulatorios.md](parametros-regulatorios.md).

## Nomes

- Funções sem prefixo `Calc`, parâmetros em camelCase e em português. Siglas consagradas ficam como
  são: `VPL`, `TIR`, `EBIT`, `EBITDA`, `CAPM`, `LPA`, `VPA`, `ROA`, `ROE`, `ROI`, `ROIC`, `LTV`,
  `RAROC`, `PEG`, `CET`, `IOF`, `WACC`. O valor da firma (EV) e o EVA ficam por extenso:
  `ValorDaFirma` e `ValorEconomicoAgregado`.
- **Siglas sempre em maiúsculas**, também dentro de um nome composto: `VNAProjetadoLFT`,
  `CompararCDBComLCI`, `IRRegressivo`, `FatorAcumuladoCDI`.
- **Conversões: origem `Para` destino**: `TaxaNominalParaEfetiva`, `TaxaOverParaEfetiva`.
- **Ordem dos parâmetros: valores e coleções, depois taxa, depois prazo ou datas**:
  `ValorFuturo(valorPresente, taxaPorPeriodo, numeroPeriodos)`, `XVPL(fluxos, datas, taxaAnual)`.
- **Tipos: `int` para contagem exata** (dias úteis, dias corridos, índice de parcela, linhas de um
  cronograma); **`decimal` quando a fórmula aceita fração** (prazo médio, `ParcelaPrice`, que é o
  `PGTO` do Excel, e `RentabilidadeAnualizadaSimples`, que mantém o prazo fracionário do 1.3.1).
- **Um nome de parâmetro por conceito**: `taxaPorPeriodo`, `numeroPeriodos`, `valorFace`.
  `valorNominal` fica nos descontos e no Tesouro, porque é o termo da norma e da STN.
- Cada fórmula tem um só núcleo. Um nome alternativo só existe quando o público muda, por exemplo
  `ParcelaPrice` (crédito) e `PagamentoPorValorPresente` (quem vem do Excel).
- Os nomes antigos em inglês estão em `FormulasFinanceiras.Compatibilidade`, todos `[Obsolete]`.
