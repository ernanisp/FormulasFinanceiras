<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# Calendário ANBIMA

## `CalendarioAnbima`

Calendário de dias úteis do mercado financeiro brasileiro (feriados nacionais da ANBIMA).

Feriados: Confraternização Universal (1/1), Carnaval (segunda e terça), Sexta-feira Santa, Tiradentes (21/4), Dia do Trabalho (1/5), Corpus Christi, Independência (7/9), Nossa Senhora Aparecida (12/10), Finados (2/11), Proclamação da República (15/11), Consciência Negra (20/11, feriado nacional desde a Lei 14.759/2023) e Natal (25/12). Feriado em fim de semana não é deslocado. Os móveis saem da data da Páscoa.

Só os anos 2025 a 2099 estão conferidos, contra a planilha oficial de feriados da ANBIMA, que vai até 2099 (`docs/parametros-regulatorios.md`, item 7). Datas fora desse intervalo lançam `ArgumentOutOfRangeException`, em vez de devolver um calendário não conferido.

## `BaseDias`

Convenção de contagem de dias usada para anualizar prazos e prazos médios.

O valor numérico de cada membro é o número de dias do ano da convenção, usado como divisor ou multiplicador ao converter prazos entre dias e anos.

## Constantes

| Nome | Valor | Descrição |
|---|---|---|
| `PrimeiroAno` | `2025` | Primeiro ano com calendário conferido: 2025. Fonte: planilha "Feriados nacionais" da ANBIMA (docs/parametros-regulatorios.md, item 7). Antes de 2024 o 20/11 não era feriado nacional, então o ano inicial protege contra um calendário errado. |
| `UltimoAno` | `2099` | Último ano com calendário conferido: 2099. Fonte: planilha "Feriados nacionais" da ANBIMA, que vai de 2001 a 2099; a regra da biblioteca reproduz a planilha dia a dia de 2025 a 2099 (docs/parametros-regulatorios.md, item 7). |

## Fórmulas

| Fórmula | O que calcula |
|---|---|
| [AdicionarDiasUteis](adicionar-dias-uteis.md) | Soma (ou subtrai, se negativo) dias úteis a uma data, que não precisa ser dia útil. |
| [DiasUteis](dias-uteis.md) | Conta os dias úteis de `inicio` (inclusive) a `fim` (exclusive), a contagem `du` da base 252 dos títulos públicos. |
| [EhDiaUtil](eh-dia-util.md) | Indica se a data é dia útil: não é sábado, domingo nem feriado nacional da ANBIMA. |
| [EhFeriado](eh-feriado.md) | Indica se a data é feriado nacional da ANBIMA. |
| [ProximoDiaUtil](proximo-dia-util.md) | Devolve a própria data, se for dia útil; senão, o dia útil seguinte. |
