# Plano de evolução — o que fazer depois da auditoria de 29/10/2026

> Roteiro para executar em outra sessão. Cada etapa é pequena, verificável e reversível. Os IDs
> `C-xx` apontam para [ACHADOS.md](achados.md); o diagnóstico está em
> [REVISAO-TECNICA.md](revisao-tecnica.md).

## Antes de começar

1. Ler `docs/interno/estado-do-projeto.md` e este arquivo.
2. Conferir o ponto de partida:
   ```bash
   git status
   git log --oneline -1          # auditoria feita em 28d99cc; se mudou, reconferir as linhas citadas
   dotnet build FormulasFinanceiras.slnx -c Release --no-incremental
   dotnet test --project tests/FormulasFinanceiras.Testes/FormulasFinanceiras.Testes.csproj -c Release
   ```
   Esperado: 0 avisos, 2802 testes aprovados (mais os que já tiverem entrado).
3. Responder às decisões pendentes (seção abaixo) que travam a etapa escolhida.

### Regras do projeto que valem para todas as etapas

- Toda mudança de resultado numérico entra com um teste que falha antes, a explicação e a fonte do
  valor correto; registrar em `docs/mudancas-de-resultado.md` e no `CHANGELOG.md`.
- Nunca regravar o golden master para "fazer passar": divergência só entra como regra em
  `tests/FormulasFinanceiras.Testes/Caracterizacao/Divergencias.cs`.
- Valor regulatório cita a norma lida na fonte primária ou fica `// A CONFIRMAR`. Não aproveitar
  texto de outro agente sem baixar a fonte.
- Commits pequenos, Conventional Commits em pt-BR, **sem trailer `Co-authored-by` de IA**.
- Push, PR, tag, release e publicação só com autorização explícita.
- Antes de afirmar "0 avisos", compilar com `--no-incremental`.

## Decisões pendentes (do responsável)

| ID | Pergunta | Opções | Recomendação da auditoria | Trava |
|---|---|---|---|---|
| D-1 | Padronizar a API (C-16, e o tipo da exceção de NaN em C-14) antes do 2.0.0 estável? | (a) padronizar agora, em alpha, numa etapa só; (b) congelar como está | (a): não há consumidores; depois do 2.0 estável vira quebra | Etapa 6 |
| D-2 | Repositório definitivo | (a) repositório novo sem vínculo de fork, preservando o histórico; (b) fork `ernanicl/...` | Já registrada em `estado-do-projeto.md` (pendência 3) | Etapas 0 e 7 |
| D-3 | Horizonte do calendário ANBIMA (C-07) | (a) manter 2025–2030; (b) estender o fim (ex.: até 2078, horizonte da planilha da ANBIMA) conferindo os anos; (c) também abrir anos anteriores a 2024 sem o 20/11 | (b); (c) só se houver uso histórico | Etapa 5 |
| D-4 | `TaxaSeriePorValorPresente` com 0 < n < 1 (C-02) | (a) exigir n ≥ 1; (b) resolver o caso ampliando o intervalo | (b) com conferência do resíduo; (a) se preferir o mínimo | Etapa 1 |
| D-5 | Séries crescentes com i = g (C-15) | (a) devolver o limite, como na taxa zero; (b) manter a exceção | (a), por coerência com a decisão 4b aprovada | Etapa 1 |
| D-6 | Pasta local de saídas das conferências (C-10) | (a) versionar conferências em `docs/fontes/` e PDFs públicos; (b) versionar só conferências + URL e SHA-256 dos PDFs; (c) só pôr no `.gitignore` | (a) ou (b); (c) perde a prova | Etapa 4 |

## Etapas

Ordem sugerida: 0 → 1 → 2 → 3 → 4 → 5 → 6 → 7. As etapas 1 a 5 não dependem de D-2.

### Etapa 0 — Cópia de segurança (C-01) · P1

- [ ] Sem decisão D-2: `git bundle create <fora-da-máquina>/FormulasFinanceiras-AAAAMMDD.bundle --all` e conferir com `git bundle verify`.
- [ ] Com D-2 decidida: criar o remote e fazer o push das branches (**só com autorização**).

Aceite: o bundle verifica, ou `git ls-remote <remote>` lista `fase-7/documentacao`.

### Etapa 1 — Correções numéricas (C-02, C-03, C-11, C-12, C-13, C-15) · P2/P3

Um commit por item, cada um com teste vermelho → verde.

1. [x] **C-02** `Internos/TaxaDeSerie.cs` e `MatematicaFinanceira.TaxaSeriePorValorPresente`.
   - Teste: `TaxaSeriePorValorPresente(1, 0, 0,5, valorFuturo: 100) = 9999` (ou exceção, conforme D-4); n = 0,9, VF = 10 → 10^(1/0,9) − 1.
   - Implementar: com D-4 (b), dobrar `alto` enquanto `Valor(alto) > vp`; em ambos os casos, conferir `|Valor(raiz) − vp|` relativo no fim e lançar `ArgumentException` se não convergir.
   - Atualizar o `<remarks>` (linhas 13–15 do `TaxaDeSerie.cs` justificam o limite só para n ≥ 1) e o `<exception>`.
   - Propriedade nova em `PropriedadesTests`: ida e volta `ValorPresente`/`TaxaSerie` com n fracionário.
2. [x] **C-03** `AnaliseInvestimentos.ResolverTaxa`.
   - Teste: fluxos `[-1000, 10 × 70, -5]` com chutes 5 e −0,999, e `[-100, 3 × 78, -50]` com −0,99 e 50: devolvem uma raiz (conferir VPL ≈ 0 relativo) ou `ArgumentException`, nunca `ArithmeticException`.
   - Implementar: avaliar `double.IsNaN`/`IsInfinity` antes de `Math.Sign`; pontos não finitos da grade não viram `anterior`; na bisseção, tratar `valorMeio` não finito.
   - Garantir que `TirTests` e as propriedades VPL(TIR) = 0 seguem verdes (a raiz escolhida nos casos atuais não muda).
3. [x] **C-11** `AnaliseInvestimentos.VPL`.
   - Teste: taxa −0,99 com 30 fluxos e taxa 10 com 40 fluxos → `OverflowException` com a mensagem pt-BR do `MatematicaDecimal` (ou o comportamento escolhido), nunca `DivideByZeroException`.
   - Documentar no `<exception>`.
4. [x] **C-12** `Bancario.TabelaSAC` (e conferir `TabelaPrice`).
   - Teste: `TabelaSAC(100, 0,01, 40, Arredondar(0, AwayFromZero))` e `TabelaSAC(1, 0,01, 200, Arredondar(2, AwayFromZero))`: saldo nunca negativo, soma das amortizações = principal.
   - Implementar: amortização = mín(amortização arredondada, saldo).
5. [x] **C-13** `RendaFixa.TributarResgate` com 0 dia: decidir e testar (sem rendimento → IOF 0 e IR 0).
6. [x] **C-15** (se D-5 = a): limites com i = g nas quatro funções de série crescente:
   - VP = n·P1/(1+i); VF = n·P1·(1+i)^(n−1); P1 pelo VP = VP·(1+i)/n; P1 pelo VF = VF/(n·(1+i)^(n−1)).
   - Teste de continuidade (i = g ± 1e-12) como em `Testes/Mudancas/TaxaZeroTests`.
   - Como muda resultado (exceção → valor), verificar se o golden master tem caso com i = g; se tiver, regra nova em `Divergencias.cs`.

Aceite da etapa: build sem avisos (`--no-incremental`), todos os testes verdes, `mudancas-de-resultado.md` e `CHANGELOG.md` atualizados.

### Etapa 2 — Fortalecer os testes (C-04, C-05, C-06, C-19) · P2

1. [x] **C-04** Arquivo novo, por exemplo `Testes/Propriedades/BordasDeColecoesTests.cs`, com chamadas diretas (sem reflexão) aos métodos com `ReadOnlySpan` listados em C-04: coleção vazia, um elemento, valores extremos (±1e20), taxas −0,999 e 1e3, fluxos longos (360). Regra: só `ArgumentException` (e derivadas) ou `OverflowException` com mensagem pt-BR.
2. [x] **C-04** `RobustezDeArgumentosTests`: corrigir o gerador para 60 combinações distintas e alinhar o comentário da linha 13 ao código da linha 87 (ou restringir o `OverflowException` aceito).
3. [x] **C-05** `Divergencias.cs`: limitar a regra `a-potencia-exata` a uma lista explícita de métodos; acrescentar teste que compara a contagem de casos por regra com valores fixos.
   - Prova: mutar o 12º dígito de uma fórmula via double e ver o golden master falhar; desfazer a mutação **restaurando de cópia, nunca com `git checkout <arquivo>`**.
4. [x] **C-06** CET com várias parcelas, valor de fonte externa citada no teste (BCB ou Excel `XTIR` arredondado a 4 casas).
5. [x] **C-19** Propriedades: n até 360; Price/SAC com `PoliticaArredondamento` de 2 casas; parcela da Price = `ParcelaPrice` arredondada; saldo monótono; TIRM; efetiva ↔ nominal; over ↔ efetiva; VPL decrescente na taxa (fluxo convencional); composição do fator CDI.
6. [x] **C-19** Trocar asserções fracas por valores exatos onde há cálculo possível (`TabelasAmortizacaoTests.cs:41`, os "> 0" listados); substituir os oráculos circulares (`ApiNovaTests`, `BdvPeriodoAPeriodo`, `CreditoRegulatorioTests.cs:112`) por valores com fonte.
7. [x] **C-19** Corrigir `ValidacaoTests.cs:31` (`ParamName`).
8. [ ] Opcional: executar também os blocos do README e do `guia-de-uso.md` no `ExemplosDaDocumentacaoTests` (ou extrair para exemplos testados) e aceitar separador de milhar no regex.

Aceite: os testes novos de C-04 falhariam no commit `28d99cc` (C-03/C-11) e passam depois da etapa 1; cobertura ≥ a atual.

Feito em 29/10/2026 (branch `auditoria/etapa-2`). O item 8 (executar os blocos do README e do GUIA-DE-USO) ficou de fora por ser opcional.
Resíduos do C-19: os oráculos com `Math.Pow`/`Math.Log` (`TaxaOverEDescontosTests`, `MatematicaDecimalTests`) e os testes só de monotonicidade do Tesouro (`PrecoTituloComCupons_MaiorTaxaMenorPreco`) não foram trocados, porque faltam valores de fonte externa.

Achados novos desta etapa:

- **A-01** (corrigido na etapa 3, 25 funções) Com valores extremos, dezenas de funções lançam `OverflowException` com a mensagem padrão em inglês ("Value was either too large or too small for a Decimal"), e não a mensagem pt-BR do `MatematicaDecimal`. Os testes aceitam qualquer `OverflowException`. Tratar junto com a etapa 3 (C-14).
- **A-02** (corrigido: limite de 1.500.000.000, `Bancario.MaximoDeParcelas`) `TabelaPrice` e `TabelaSAC` não tinham limite de parcelas: com 2.000.000.000 lançam `OutOfMemoryException` (pré-alocação da lista). Precisa de decisão (limite máximo de parcelas); está listado em `LacunasConhecidas` do `RobustezDeArgumentosTests`.
- **A-03** (corrigido) 14 funções lançavam `DivideByZeroException` quando o fator de desconto arredondava para zero (`TIRM`, `XVPL`, `AntecipacaoDeRecebiveis` e 11 sem `Span`). Ver `mudancas-de-resultado.md`.

### Etapa 3 — Contratos e mensagens (C-14) · P3

- [x] Trocar as 14 chamadas `ArgumentOutOfRangeException.ThrowIf*` por `Validar` (criar `Validar.NaoNegativo(int)`, `Validar.MaiorQueZero(int)`, `Validar.Entre(...)` se faltarem), mantendo o mesmo tipo de exceção e o mesmo `ParamName`.
- [x] Validar o `MidpointRounding` em `PoliticaArredondamento.Arredondar` (`Enum.IsDefined`), com teste.
- [x] NaN → tipo de exceção: só com D-1. (D-1 = padronizar agora; feito em 29/10/2026 em `MatematicaDecimal.ParaDecimal`.)

Feito em 29/10/2026 (branch `auditoria/etapa-3`), com a tradução do estouro do decimal (A-01) e o limite de parcelas (A-02). `Validar` ganhou `NoMinimo`, `Entre` e `NaoMaiorQue`. O ParamName das coleções deixou de levar o índice (`diasAteCadaParcela[i]` → `diasAteCadaParcela`). O NaN virou `ArgumentOutOfRangeException` com a decisão D-1 (a).

Aceite: `grep -rn "ThrowIf" FormulasFinanceiras/` sem chamadas de mensagem padrão (ou cada uma justificada); golden master verde (mesmo tipo de exceção).

### Etapa 4 — Regulatório e rastreabilidade (C-08, C-10) · P2

- [x] **C-08** Ler a IN RFB 2.296/2025 pela API da Receita (método em `parametros-regulatorios.md`, "Armadilhas" do cérebro); registrar no item 14 do PARAMETROS e no `<remarks>` de `LimiteJurosSobreCapitalProprio`. Mudar código só se a IN mudar a conta (hoje os lucros acumulados são parâmetro).
- [x] Situação da ADC 96 no portal do STF (andamento processual); atualizar o item 1 do PARAMETROS.
- [ ] Revisar o `EBITDA` depois de 01/01/2027 (fim da Res. CVM 156).
- [x] **C-10** Aplicar D-6; atualizar as referências em `estado-do-projeto.md:213`, `parametros-regulatorios.md:340` e `Testes/Nucleos/DepreciacaoRfbTests.cs:17`.

Aceite: nenhum arquivo versionado cita a pasta local de saídas (ou a pasta é versionada).

Feito em 29/10/2026 (branch `auditoria/etapa-4`):

- **C-08:** a IN RFB 2.296/2025 foi lida na API de normas da Receita (idAto 148102). Ela acrescenta o inciso VI ao § 1º do art. 75 da IN RFB 1.700/2017: a conta de lucros acumulados do JCP é a apurada no exercício social anterior, com valores incorporados ao patrimônio líquido depois do encerramento. Não muda a conta (os lucros acumulados são parâmetro); a documentação de `LimiteJurosSobreCapitalProprio` e o item 14 do PARAMETROS citam a regra.
- **ADC 96:** lida no portal do STF (decisão de 16/07/2025 e andamentos até 26/08/2026): cautelar monocrática, `ad referendum` do Plenário, sem referendo nem mérito. Só os §§ 15, 23 e 24 (risco sacado) seguem suspensos; as alíquotas do código não mudam.
- **C-10 (D-6 a):** conferências e fontes oficiais em `docs/fontes/`, com índice e SHA-256. O caderno de fórmulas da B3 ficou de fora (só o hash), porque não verifiquei a licença de redistribuição. Nenhum arquivo versionado cita a pasta local de saídas; ela fica fora do Git por `.git/info/exclude`.
- **EBITDA:** a revisão depende de 01/01/2027 (fim da Res. CVM 156) e fica para depois dessa data.
### Etapa 5 — Calendário (C-07) · P2

- [x] Aplicar D-3. Para cada ano novo, conferir os feriados contra a planilha oficial da ANBIMA e acrescentar testes por ano (Carnaval, Sexta-feira Santa, Corpus Christi).
- [x] Atualizar `PrimeiroAno`/`UltimoAno`, o XML doc, o item 7 do PARAMETROS e o README.

Aceite: testes por ano com fonte; `DiasUteis` até o vencimento da NTN-B mais longa em circulação funciona.

Feito em 29/10/2026 (branch `auditoria/etapa-5`), com D-3 (b): o horizonte vai a 2099, o da planilha oficial da ANBIMA ("Feriados nacionais", 2001 a 2099), e não a 2078. O algoritmo reproduz as 975 datas de 2025 a 2099 sem nenhuma diferença; `tests/FormulasFinanceiras.Testes/Calendario/feriados-anbima-2025-2099.csv` guarda as datas e o `CalendarioAnbimaPorAnoTests` confere o ano inteiro, dia a dia (e não só Carnaval, Sexta-feira Santa e Corpus Christi). A planilha em si não foi versionada (licença não verificada); o `docs/fontes/README.md` traz a URL e o SHA-256.
### Etapa 6 — API (C-16) · P3, só com D-1

- [x] Se D-1 = padronizar: escrever primeiro a tabela "nome atual → nome novo" e aprová-la; aplicar numa etapa só; registrar em "Quebra de compatibilidade" do CHANGELOG.
- [x] Independente de D-1: nota no `guia-de-uso.md` sobre `ReadOnlySpan<T>` (`lista.ToArray()` ou `CollectionsMarshal.AsSpan(lista)`); alinhar a validação de `ParcelaPrice` com `TabelaPrice` (rejeitar `valorFinanciado ≤ 0` é mudança de contrato: decidir junto com D-1).

Feito em 30/10/2026 (branch `auditoria/etapa-6`): tabela aprovada em [TABELA-PADRONIZACAO-API.md](tabela-padronizacao-api.md) (grupos A a F), aplicada num commit por grupo. A validação de `ParcelaPrice` ficou como está (grupo F, opção a): é o `PGTO` do Excel e o golden master tem principal negativo; a diferença para `TabelaPrice` está documentada.

### Etapa 7 — Documentação e distribuição (C-09, C-17, C-18) · P2/P3

Documentação (pode ser feita a qualquer momento; C-09 tem prioridade):

- [x] **C-09** `convencoes.md`: linhas 27–28, 44–46, 54 e 69.
- [x] **C-17** `estado-do-projeto.md`: estrutura (linhas 112–113, 158–159, 166–167), "Como rodar" (132), contagem de branches (46), cobertura medida com data (150; medida em 29/10: 99,14%/96,48%), "16 funções" (3), SACRE (41).
- [x] **C-17** README: completar a tabela "O que tem"; `parametros-regulatorios.md:39`; reorganizar o CHANGELOG no formato Keep a Changelog.

Distribuição (depende de D-2; push e publicação só com autorização):

- [x] `RepositoryUrl`, `PackageProjectUrl` e Source Link no csproj; conferir `dotnet pack` e o `.snupkg`.
- [x] Links absolutos no README empacotado.
- [x] `ci.yml`: gatilho da branch principal escolhida (e das branches de trabalho, se desejado).
- [x] `[Obsolete(..., DiagnosticId = "FF0001", UrlFormat = ...)]` na compatibilidade (é mudança que afeta quem suprime CS0618: registrar no CHANGELOG).
- [x] Remover ou usar `FinancialFormulas.png` (`PackageIcon`).

## Oportunidades (P4, sem compromisso)

| Item | Benefício | Esforço | Validação |
|---|---|---|---|
| Matriz de rastreabilidade função → teste → fonte (gerada a partir do XML doc e dos testes) | Mostra o que não tem fonte independente | M | Matriz gerada no CI |
| Benchmarks de novo após a etapa 1 | Confirmar que a TIR e a TaxaSerie não pioraram | P | `docs/benchmarks.md` atualizado |
| SACRE | Completa os sistemas de amortização | — | Bloqueado: sem fonte da fórmula (PARAMETROS, item 8) |
| Boleto (fator de vencimento, DV) | Funcionalidade comum | M | Depende de regra FEBRABAN lida |
| Fundos (Lei 14.754/2023) | Tributação de fundos | G | Depende de leitura da lei |
| Atualizar pacotes de teste (xunit.v3 4.0.2, CsCheck 5.0.0, coverlet.MTP 10.1.0) | Manutenção; nenhum é de segurança | P | Testes verdes |

## Apêndice — sonda de reprodução

Console fora do repositório que referencia a DLL de Release. Útil para conferir C-02, C-03, C-11,
C-12, C-13, C-15 e C-07 antes e depois das correções.

`Sonda.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable><NoWarn>CS0618</NoWarn></PropertyGroup>
  <ItemGroup><Reference Include="FormulasFinanceiras"><HintPath>C:/Claude/FormulasFinanceiras/FormulasFinanceiras/bin/Release/net10.0/FormulasFinanceiras.dll</HintPath></Reference></ItemGroup>
</Project>
```

`Program.cs` (trecho essencial):

```csharp
using System;
using System.Linq;
using FormulasFinanceiras;

static void T(string nome, Func<object?> f)
{
    try { Console.WriteLine($"{nome} => {f()}"); }
    catch (Exception e) { Console.WriteLine($"{nome} => {e.GetType().Name}: {e.Message}"); }
}

// C-02: esperado 9999; em 28d99cc devolve 100
T("TaxaSerie n=0,5", () => MatematicaFinanceira.TaxaSeriePorValorPresente(1m, 0m, 0.5m, valorFuturo: 100m));

// C-03: em 28d99cc lança ArithmeticException
var dif = new decimal[] { -1000m }.Concat(Enumerable.Repeat(10m, 70)).Concat(new[] { -5m }).ToArray();
T("TIR chute 5", () => AnaliseInvestimentos.TIR(dif, 5m));

// C-11: em 28d99cc lança DivideByZeroException
T("VPL -0,99", () => AnaliseInvestimentos.VPL(0m, Enumerable.Repeat(1m, 30).ToArray(), -0.99m));

// C-12: em 28d99cc o saldo mínimo é -17
T("SAC 0 casas", () => Bancario.TabelaSAC(100m, 0.01m, 40,
    PoliticaArredondamento.Arredondar(0, MidpointRounding.AwayFromZero)).Min(l => l.SaldoDevedor));

// C-13: em 28d99cc lança ArgumentOutOfRangeException
T("TributarResgate 0 dia", () => RendaFixa.TributarResgate(1000m, 1000m, 0));

// C-15: em 28d99cc lança ArgumentException; limite = 500
T("Série crescente i=g", () => MatematicaFinanceira.ValorPresenteSerieCrescente(110m, 0.1m, 0.1m, 5m));

// C-07: em 28d99cc lança ArgumentOutOfRangeException
T("DiasUteis 2031", () => CalendarioAnbima.DiasUteis(new DateOnly(2030, 12, 30), new DateOnly(2031, 1, 3)));
```

Rodar com `dotnet run -c Release` depois de `dotnet build FormulasFinanceiras.slnx -c Release`.
