# FormulasFinanceiras

Fórmulas financeiras e contábeis em C#, em português, com precisão `decimal` e funções para o
mercado brasileiro: tabelas Price e SAC, CET, IOF de crédito, CDI, Tesouro Direto, IR e IOF regressivos,
CDB × LCI, calendário de dias úteis da ANBIMA, TIR/XTIR, payback, depreciação e indicadores.

> **Estado:** `2.0.0-alpha.1`, ainda **não publicada** no NuGet. A API pública já está documentada,
> mas pode mudar até a primeira versão estável. Veja [o estado do projeto](https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/ESTADO-DO-PROJETO.md).

Esta biblioteca deriva da [Financial-Formulas-Library](https://github.com/srbrettle/Financial-Formulas-Library-.NET-Standard)
de **Scott Brettle** (licença MIT, pacote `FinancialFormulas 1.3.1`). O crédito do autor original
fica no [aviso MIT](https://github.com/ernanisp/FormulasFinanceiras/blob/main/licencas/MIT-Scott-Brettle.txt), no [NOTICE](https://github.com/ernanisp/FormulasFinanceiras/blob/main/NOTICE) e aqui.

## Requisitos

- .NET SDK 10 (`net10.0`, C# 14).

## Como usar

Enquanto o pacote não é publicado, referencie o projeto:

```bash
dotnet add reference caminho/para/FormulasFinanceiras/FormulasFinanceiras.csproj
```

```csharp
using FormulasFinanceiras;

// Juros compostos: R$ 1.000 a 10% por período, 2 períodos.
decimal vf = MatematicaFinanceira.ValorFuturo(1000m, 0.10m, 2m);              // 1210

// Taxa equivalente: 21% em 2 períodos equivale a 10% por período.
decimal taxa = MatematicaFinanceira.TaxaEquivalente(0.21m, 2m, 1m);          // 0,10

// Dias úteis entre duas datas (liquidação inclusive, vencimento exclusive).
int du = CalendarioAnbima.DiasUteis(new DateOnly(2025, 7, 7), new DateOnly(2025, 7, 12)); // 5

// IR regressivo e comparação CDB × LCI (prazo de 365 dias corridos).
decimal aliquota = RendaFixa.AliquotaIRRegressivo(181);                       // 0,20
var r = RendaFixa.CompararCDBComLCI(taxaAnualCdb: 0.12m, taxaAnualLci: 0.10m, diasCorridos: 365);
// r.AliquotaIR = 0,175; r.RendimentoLiquidoCDB ≈ 0,099; r.RendimentoLiquidoLCI ≈ 0,10

// Tabela SAC: 4 parcelas de um financiamento de R$ 1.200 a 1% por período.
var tabela = Bancario.TabelaSAC(1200m, 0.01m, 4);                             // parcelas 312, 309, 306, 303
```

Mais exemplos, por perfil de uso, no [guia de uso](https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/GUIA-DE-USO.md).

## O que tem

| Classe | Conteúdo |
|---|---|
| `MatematicaFinanceira` | Juros simples e compostos, valor presente e futuro, séries uniformes, antecipadas e crescentes, perpetuidades, taxas equivalente, nominal, efetiva e *over*, descontos, regra dos 72 |
| `Bancario` | Parcela e tabelas Price e SAC, parcela com balão, saldo devedor, CET, IOF de crédito, boleto em atraso, antecipação de recebíveis, LTV, comprometimento de renda |
| `Contabil` | Equação patrimonial, DRE, depreciação (linear, saldo decrescente, soma dos dígitos, saldo decrescente duplo com troca para linear, unidades produzidas, fiscal pela tabela da RFB), juros sobre capital próprio (limite e IR na fonte) |
| `IndicadoresFinanceiros` | Liquidez, endividamento, rentabilidade, giros e prazos médios, ciclo financeiro, necessidade de capital de giro, ponto de equilíbrio, alavancagem operacional e financeira, análise vertical e horizontal |
| `AnaliseInvestimentos` | VPL, TIR, TIRM, XVPL, XTIR, payback simples e descontado, valor anual uniforme, fluxo de caixa livre, WACC |
| `Acoes` | LPA, VPA, P/L, PEG, dividend yield, payout, CAPM, beta, modelo de Gordon, retorno total |
| `RendaFixa` | Zero cupom, rendimentos, CDI, Tesouro (LTN, LFT, NTN-F, NTN-B), duration de Macaulay e modificada, convexidade, IR e IOF regressivos, CDB × LCI |
| `MercadoFinanceiro` | Inflação, taxa real, correção por índice, prêmio de risco, spread, valor da cota, volatilidade, índice de Sharpe, covariância e correlação |
| `CalendarioAnbima` | Feriados e dias úteis de 2025 a 2099 |

## Princípios

- **Taxas em fração**: `0,04` é 4%. Nenhuma função devolve percentual multiplicado por 100.
- **Sem arredondamento escondido**: a biblioteca devolve o `decimal` cheio. Onde arredondar é
  convenção (parcela de financiamento, CET), o modo de arredondamento é parâmetro.
- **Nada de regra legal inventada**: alíquotas e prazos só entram com a norma citada. O que ainda
  não foi confirmado fica como parâmetro obrigatório, sem valor padrão. A lista está em
  [PARAMETROS-REGULATORIOS.md](https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/PARAMETROS-REGULATORIOS.md).
- **Validação com mensagens em português**: entrada que a fórmula não calcula lança
  `ArgumentException` ou `ArgumentOutOfRangeException`.

Todas as convenções estão em [CONVENCOES.md](https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/CONVENCOES.md).

## Quem usava a biblioteca original

Os nomes em inglês (`CalcFutureValue`, `CalcLoanPayment` etc.) continuam disponíveis em
`FormulasFinanceiras.Compatibilidade`, marcados como `[Obsolete]`, cada um apontando o substituto.
Troque o `using srbrettle.FinancialFormulas;` por `using FormulasFinanceiras.Compatibilidade;` e
migre aos poucos. Os resultados antigos são preservados, com as mudanças descritas em
[MUDANCAS-DE-RESULTADO.md](https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/MUDANCAS-DE-RESULTADO.md).

## Limites conhecidos

- **SACRE** não está implementado: nenhuma fonte define a fórmula.
- **Tesouro e CDI** seguem a Tabela 3 da STN e o caderno de fórmulas da B3. O VNA acumulado (Selic,
  IPCA) e os du de cada cupom são entradas, e o spread sobre o DI não está implementado.
- **IOF**: as alíquotas são parâmetros obrigatórios. O Decreto 12.499/2025 está em vigor, com os §§ 15,
  23 e 24 suspensos por cautelar do STF (ADC 96); falta o julgamento do Plenário para criar uma tabela por vigência.
- **Calendário**: só 2025 a 2099 (o horizonte da planilha da ANBIMA). Datas fora do intervalo lançam exceção.

Detalhes e o motivo de cada um em [ESTADO-DO-PROJETO.md](https://github.com/ernanisp/FormulasFinanceiras/blob/main/docs/ESTADO-DO-PROJETO.md).

## Desenvolvimento

```bash
dotnet build FormulasFinanceiras.slnx -c Release
dotnet test --project Testes/FormulasFinanceiras.Testes.csproj -c Release
```

Os testes incluem o *golden master* do pacote original 1.3.1, propriedades com CsCheck e a conferência
dos exemplos da documentação XML. O `ci.yml` exige 90% de cobertura (hoje: cerca de 99% das linhas e 98% dos ramos, medidos localmente).

## Licença

[LGPL-3.0-or-later](https://github.com/ernanisp/FormulasFinanceiras/blob/main/COPYING.LESSER), que complementa a [GPL-3.0](https://github.com/ernanisp/FormulasFinanceiras/blob/main/COPYING).
Quem distribuir a biblioteca modificada deve disponibilizar o código das modificações sob a mesma
licença. O código original de Scott Brettle é MIT: veja o [aviso](https://github.com/ernanisp/FormulasFinanceiras/blob/main/licencas/MIT-Scott-Brettle.txt)
e o [NOTICE](https://github.com/ernanisp/FormulasFinanceiras/blob/main/NOTICE).
