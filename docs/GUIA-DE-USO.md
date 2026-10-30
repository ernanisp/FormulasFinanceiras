# Guia de uso

Receitas por perfil. Todos os valores abaixo vêm dos exemplos da documentação XML ou dos testes do
repositório. Os testes conferem os exemplos da documentação a cada build.

Convenções que valem para tudo (taxa em fração, sinais, arredondamento): [CONVENCOES.md](CONVENCOES.md).

```csharp
using FormulasFinanceiras;
```

## Analista de crédito e bancos

**Financiamento pela tabela Price ou SAC.** O arredondamento é escolha sua: não existe norma geral
para parcela, juros e amortização, então a política é parâmetro.

```csharp
var centavos = PoliticaArredondamento.Arredondar(2, MidpointRounding.AwayFromZero);
var tabela = Bancario.TabelaPrice(10000m, 0.01m, 12, centavos);
// tabela[0]: Parcela 888,49, Juros 100,00, Amortizacao 788,49; saldo final 0

var sac = Bancario.TabelaSAC(1200m, 0.01m, 4);
// Parcelas 312, 309, 306, 303; amortização de 300 em todas
```

**Juros e amortização de uma parcela ou de um intervalo.** Sem gerar a tabela inteira, como `IPGTO`,
`PPGTO`, `PGTOJURACUM` e `PGTOCAPACUM` do Excel (parcelas de fim de período, sem arredondamento).

```csharp
decimal juros37 = Bancario.JurosDaParcela(250000m, 0.0089m, 360, 37);
decimal amortizacao37 = Bancario.AmortizacaoDaParcela(250000m, 0.0089m, 360, 37);
decimal jurosDoAno2 = Bancario.JurosAcumulados(125000m, 0.0075m, 360, 13, 24);           // ≈ 11135,23
decimal amortizadoNoAno2 = Bancario.AmortizacaoAcumulada(125000m, 0.0075m, 360, 13, 24); // ≈ 934,11
```

**Taxa implícita de um financiamento.** Dado o valor financiado, a parcela e o prazo, a taxa sai por
cálculo iterativo, como a `TAXA` do Excel. Aceita balão no fim (`valorFuturo`) e parcelas antecipadas
(`antecipado`, o tipo 1 do Excel).

```csharp
decimal taxaMensal = MatematicaFinanceira.TaxaSeriePorValorPresente(8000m, 200m, 48m); // ≈ 0,0077 (0,77% a.m.)
decimal taxaAnual = MatematicaFinanceira.TaxaEquivalente(taxaMensal, 1m, 12m);          // ≈ 0,0964 (9,64% a.a.)
decimal comBalao = MatematicaFinanceira.TaxaSeriePorValorPresente(50000m, 1200m, 36m, valorFuturo: 15000m);
decimal comEntrada = MatematicaFinanceira.TaxaSeriePorValorPresente(8000m, 200m, 48m, antecipado: true);
```

**CET.** É a TIR anual do fluxo do cliente: o valor liberado com um sinal; parcelas, tarifas, seguros e
tributos com o sinal oposto. O modo de arredondamento é obrigatório.

```csharp
var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) };
decimal cet = Bancario.CET(new[] { 1000m, -1100m }, datas, MidpointRounding.AwayFromZero); // 0,10
```

**IOF de crédito.** As alíquotas são parâmetros obrigatórios, sem padrão: elas variam por tipo de
tomador e por data do fato gerador, e a situação do decreto vigente ainda não foi confirmada. Os
números abaixo são **entrada de exemplo, não as alíquotas oficiais**.

```csharp
decimal iof = Bancario.IOFCredito(10000m, 30, aliquotaDiaria: 0.000082m, aliquotaAdicional: 0.0038m); // 62,6
```

**Boleto em atraso e antecipação de recebíveis.** Multa e juros vêm do contrato.

```csharp
decimal valor = Bancario.ValorBoletoEmAtraso(1000m, 10, percentualMulta: 0.02m, taxaJurosMensal: 0.01m);
// 1023,3333... (multa de 2% e juros de 1% a.m. pro rata por 10 dias)
decimal liquido = Bancario.AntecipacaoDeRecebiveis(new[] { 1000m }, new[] { 0 }, 0.05m); // 1000 (vence hoje)
```

Não há SACRE na biblioteca: nenhuma fonte define a fórmula.

## Investidor de renda fixa

**Dias úteis e prazos.** A contagem inclui a liquidação e exclui o vencimento.

```csharp
int du = CalendarioAnbima.DiasUteis(new DateOnly(2025, 7, 7), new DateOnly(2025, 7, 12)); // 5
DateOnly data = CalendarioAnbima.AdicionarDiasUteis(new DateOnly(2025, 6, 16), 5);
```

**IR regressivo e CDB × LCI** (pessoa física; LCI/LCA são isentas):

```csharp
decimal aliquota = RendaFixa.AliquotaIRRegressivo(181);   // 0,20
var r = RendaFixa.CompararCDBComLCI(taxaAnualCdb: 0.12m, taxaAnualLci: 0.10m, diasCorridos: 365);
// r.AliquotaIR = 0,175
// r.RendimentoLiquidoCDB ≈ 0,099 (12% bruto, menos 17,5% de IR)
// r.RendimentoLiquidoLCI ≈ 0,10
// r.TaxaAnualCDBEquivalente: o CDB bruto que empata com a LCI (≈ 12,12% a.a.)
```

**Resgate com menos de 30 dias.** O IOF regressivo sai primeiro e o IR incide sobre o rendimento
líquido do IOF. Os dias são `dataResgate − dataAplicacao` (`RendaFixa.DiasParaIR`).

```csharp
var t = RendaFixa.TributarResgate(valorAplicado: 10000m, valorResgate: 11000m, diasCorridos: 10);
// t.IOF = 660 (66% do rendimento de 1.000, tabela do Decreto 6.306/2007)
// t.IR = 76,5 ((1.000 − 660) × 22,5%)
// t.RendimentoLiquido = 263,5
```

**Tesouro Direto e CDI.** O Tesouro usa base de 252 dias úteis.

```csharp
decimal pu = RendaFixa.PrecoLTN(1000m, 0.1436m, 532);                  // 753,315323: exemplo da LTN na metodologia da STN
decimal precoNtnb = RendaFixa.PrecoNTNB(1728.461136m, 0.0829m, new[] { 61, 190, 314, 439, 564 }); // 1.678,012540: exemplo da STN
decimal fatorDI = RendaFixa.FatorAcumuladoCDI(new[] { 0.1365m, 0.1365m }, 1.10m); // Fator DI de 110% do CDI, regra da B3
```

**Taxa ao vencimento, duration e convexidade** de títulos com cupons periódicos. Tudo sai por período
do cupom: com cupom semestral, a duration vem em semestres.

```csharp
decimal ytm = RendaFixa.TaxaAoVencimento(cupomPorPeriodo: 10m, valorFace: 100m, preco: 95m, numeroPeriodos: 3); // ≈ 12,1%
var fluxos = new[] { 10m, 10m, 110m };
decimal duration = RendaFixa.DurationMacaulay(fluxos, 0.10m);           // ≈ 2,7355 períodos
decimal dmod = RendaFixa.DurationModificada(duration, 0.10m);           // ≈ 2,4869
decimal convexidade = RendaFixa.Convexidade(fluxos, 0.10m);             // ≈ 8,7562
decimal variacao = RendaFixa.VariacaoPrecoEstimada(dmod, convexidade, 0.01m); // ≈ −2,44% para +1 p.p.
```

Os truncamentos e arredondamentos seguem a Tabela 3 da metodologia da STN e o caderno de fórmulas da
B3 (`docs/PARAMETROS-REGULATORIOS.md`, itens 5 e 6). Limite: o VNA acumulado (Selic, IPCA) e os du
de cada cupom são entradas suas; `VNAProjetadoLFT` e `VNAProjetadoNTNB` só fazem a projeção até a
liquidação.

## Analista financeiro e de projetos

```csharp
decimal vpl = AnaliseInvestimentos.VPL(100m, new[] { 110m }, 0.1m);          // 0
decimal tir = AnaliseInvestimentos.TIR(new[] { -100m, 110m });                // ≈ 0,10
decimal? payback = AnaliseInvestimentos.Payback(new[] { -1000m, 300m, 400m, 500m }); // 2,6
decimal? nunca = AnaliseInvestimentos.Payback(new[] { -1000m, 100m, 100m });  // null: o projeto nunca se paga
```

`XVPL` e `XTIR` recebem as datas dos fluxos e usam 365 dias corridos. `TIR` e `XTIR` exigem pelo menos
um fluxo negativo e um positivo, e lançam `ArgumentException` quando não convergem.

**Onde entra o investimento inicial.** O `VPL` recebe o investimento **fora** dos fluxos, e o primeiro
fluxo fica no período 1, como no `VPL` do Excel. `TIR`, `TIRM`, `XVPL`, `XTIR` e `Payback` recebem o
investimento como **primeiro fluxo**, no período 0 (na data inicial, no caso de `XVPL` e `XTIR`),
como as funções de mesmo nome do Excel. `VPL(i, fluxos, taxa)` é o valor presente da lista
`[-i, ...fluxos]` com o primeiro valor no período 0, que é a conta que a `TIR` zera.

**Coleções.** As funções que recebem uma série (`VPL`, `TIR`, `Volatilidade`, `Beta`, `CET` e outras)
usam `ReadOnlySpan<T>`. Um array passa direto; uma `List<T>` ou o resultado de um LINQ precisa de
`.ToArray()` (ou `CollectionsMarshal.AsSpan(lista)`, sem copiar):

```csharp
var fluxos = new List<decimal> { -100m, 110m };
decimal tir = AnaliseInvestimentos.TIR(fluxos.ToArray());
decimal igual = AnaliseInvestimentos.TIR(CollectionsMarshal.AsSpan(fluxos)); // using System.Runtime.InteropServices;
```

**Custo de capital e valuation.** A alíquota de imposto do WACC e do valor econômico agregado é da
empresa e entra como parâmetro.

```csharp
decimal beta = Acoes.Beta(retornosDoAtivo, retornosDoIbovespa);               // inclinação, como INCLINAÇÃO do Excel
decimal ke = Acoes.CAPM(0.10m, beta, 0.15m);
decimal wacc = AnaliseInvestimentos.WACC(600m, 400m, 0.15m, 0.10m, 0.34m);   // 0,1164
decimal ev = Acoes.ValorDaFirma(1000m, 400m, 100m);                           // 1300
decimal evEbitda = Acoes.ValorDaFirmaSobreEBITDA(ev, 260m);                   // 5
decimal alavancagem = IndicadoresFinanceiros.DividaLiquidaSobreEBITDA(
    IndicadoresFinanceiros.DividaLiquida(400m, 100m), 120m);                  // 2,5
decimal eva = IndicadoresFinanceiros.ValorEconomicoAgregado(1000m, 0.34m, 2000m, 0.12m); // 420
```

**Risco e retorno.** A volatilidade é o desvio padrão amostral, como o `DESVPAD.A` do Excel.

```csharp
decimal vol = MercadoFinanceiro.Volatilidade(retornosDiarios);
decimal volAnual = MercadoFinanceiro.AnualizarVolatilidade(vol, 252m);        // × √252
decimal sharpe = MercadoFinanceiro.IndiceSharpe(0.15m, 0.10m, 0.20m);         // 0,25
decimal cov = MercadoFinanceiro.Covariancia(retornosA, retornosB);             // amostral, COVARIAÇÃO.A
decimal rho = MercadoFinanceiro.Correlacao(retornosA, retornosB);              // de −1 a 1, CORREL
```

## Contador

```csharp
decimal depreciacao = Contabil.DepreciacaoLinear(10000m, 2000m, 8m);          // 1000 por período
decimal quota = Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m);           // 1000 no ano
decimal taxa = Contabil.TaxaDepreciacaoFiscal("8704.21.10");                   // 0,25 (caminhão, 4 anos)
decimal usado = Contabil.VidaUtilBemUsado(10m, 3m);                            // 7 anos
decimal roe = IndicadoresFinanceiros.ROE(100m, 500m);                          // 0,2
```

**Métodos acelerados de depreciação.** Soma dos dígitos dos anos e saldo decrescente, como `SDA`,
`BDD` e `BDV` do Excel. São métodos contábeis; a dedução fiscal segue a `DepreciacaoFiscal`.

```csharp
decimal sda = Contabil.DepreciacaoSomaDosDigitos(30000m, 7500m, 10m, 1m);              // ≈ 4090,91
decimal bdd = Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 1);           // 480
decimal bdv = Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 0m, 10, 7); // 157,2864 (já no linear)
```

A taxa de depreciação fiscal sai do Anexo III da IN RFB 1.700/2017 pelo NCM do bem
(`TaxaDepreciacaoFiscal`); instalações e edificações têm constantes próprias. Quando o NCM não está no
anexo, ou tem mais de um prazo conforme o bem, a consulta lança exceção e a taxa entra à mão. O
coeficiente de turnos (1, 1,5 ou 2, só para bens móveis) segue parâmetro, porque depende de quantos
turnos o bem opera.

**Juros sobre capital próprio.** O limite é o menor entre a base × a variação da TJLP no período e a
metade do maior entre o lucro antes dos juros e lucros acumulados + reservas de lucros (Lei 9.249/1995,
art. 9º, caput e § 1º). O IR na fonte é escolhido pela data do pagamento: 15% até 2025 e 17,5% desde
01/01/2026 (LC 224/2025).

```csharp
decimal limite = Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0.07m, 100000m, 30000m, 20000m); // 50000
decimal irJcp = Contabil.IRJurosSobreCapitalProprio(50000m, new DateOnly(2026, 3, 31));             // 8750
```

A base de cálculo (só as contas do PL do § 8º, com os ajustes de partes dependentes) e a variação da
TJLP pro rata dia são entradas: a lei não fixa a convenção de contagem.

Os indicadores de liquidez, endividamento, giro e prazo médio
estão em `IndicadoresFinanceiros`; o ponto de equilíbrio e a necessidade de capital de giro também.

## Quem vem do Excel ou da HP-12C

Os valores saem **sempre positivos**: o Excel devolve negativo nos pagamentos (`PGTO`, `IPGTO` e
outros). Taxa zero funciona nas séries uniformes (o limite), sem erro de divisão por zero.

| Excel | Biblioteca | Observação |
|---|---|---|
| `VF`, `VP` | `MatematicaFinanceira.ValorFuturo`, `ValorPresente`; séries em `ValorFuturoSerieUniforme`, `ValorPresenteSerieUniforme` | Antecipadas em `...SerieAntecipada` |
| `PGTO` | `MatematicaFinanceira.PagamentoPorValorPresente`, `PagamentoPorValorFuturo`; `Bancario.ParcelaPrice`, `ParcelaComBalao` | |
| `IPGTO`, `PPGTO` | `Bancario.JurosDaParcela`, `AmortizacaoDaParcela` | Tipo 0, sem valor futuro |
| `PGTOJURACUM`, `PGTOCAPACUM` | `Bancario.JurosAcumulados`, `AmortizacaoAcumulada` | Tipo 0 |
| `TAXA` | `MatematicaFinanceira.TaxaSeriePorValorPresente` | Valor futuro e tipo como parâmetros opcionais |
| `NPER` | `MatematicaFinanceira.NumeroPeriodosSeriePorValorPresente`, `NumeroPeriodosSeriePorValorFuturo` | |
| `PDURAÇÃO` | `MatematicaFinanceira.NumeroPeriodos` | |
| `TAXAJURO` (`RRI`) | `RendaFixa.TaxaZeroCupom` | `TaxaZeroCupom(vf, vp, n)` |
| `EFETIVA`, `NOMINAL` | `MatematicaFinanceira.TaxaNominalParaEfetiva`, `TaxaEfetivaParaNominal` | O Excel trunca as capitalizações para inteiro; aqui não |
| `VFPLANO` | `MercadoFinanceiro.CorrigirPorVariacoes` | |
| `VPL`, `XVPL` | `AnaliseInvestimentos.VPL`, `XVPL` | O `VPL` recebe o investimento inicial **separado** dos fluxos futuros, como no Excel |
| `TIR`, `XTIR`, `MTIR` | `AnaliseInvestimentos.TIR`, `XTIR`, `TIRM` | |
| `DPD` | `Contabil.DepreciacaoLinear` | |
| `SDA` | `Contabil.DepreciacaoSomaDosDigitos` | |
| `BDD` | `Contabil.DepreciacaoSaldoDecrescenteDuplo` | Períodos inteiros |
| `BDV` | `Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear` | Um período inteiro, com troca; para um intervalo, some as cotas |
| `DESVPAD.A` | `MercadoFinanceiro.Volatilidade` | |
| `COVARIAÇÃO.A`, `CORREL` | `MercadoFinanceiro.Covariancia`, `Correlacao` | |
| `INCLINAÇÃO` | `Acoes.Beta` | Retornos do ativo sobre os do mercado |

Ficam de fora as funções de títulos com as bases de contagem americanas (`PREÇO`, `LUCRO`,
`DURAÇÃO`, `JUROSACUM`, `CUPDIAS` e semelhantes): o mercado brasileiro usa dias úteis/252, que a
biblioteca segue pela metodologia da STN. Para a duration de fluxos por período, use
`RendaFixa.DurationMacaulay` e `DurationModificada`.

## Quem usava a biblioteca original

```csharp
using FormulasFinanceiras.Compatibilidade;   // antes: using srbrettle.FinancialFormulas;
```

Cada método antigo está marcado `[Obsolete]` com a mensagem do substituto. Três mudanças pedem
atenção:

- `CalcPegRatio` recebia o crescimento em pontos percentuais; `Acoes.PEG` recebe fração.
- `CalcWeightedAverage` não normalizava pela soma dos pesos; `MatematicaFinanceira.MediaPonderada` normaliza.
- `CalcNumberOfPeriodsForPresentValueToReachFutureValue` recebia (VF, VP, taxa);
  `MatematicaFinanceira.NumeroPeriodos` recebe (VP, VF, taxa).

O que mudou nos resultados e por quê está em [MUDANCAS-DE-RESULTADO.md](MUDANCAS-DE-RESULTADO.md).
