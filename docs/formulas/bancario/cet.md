<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CET

`Bancario.CET` · [Bancário](README.md)

Custo Efetivo Total anual: a TIR anual do fluxo de caixa do crédito, com todos os valores recebidos e pagos pelo cliente, arredondada para 2 casas em percentual (4 casas na fração).

```csharp
public static decimal CET(ReadOnlySpan<decimal> fluxos, ReadOnlySpan<DateOnly> datas, MidpointRounding modoDeArredondamento)
```

## Como é calculado

Fonte: Res. CMN 4.881/2020, arts. 3º e 4º. A fórmula do art. 4º desconta cada valor por `(dj − d0)/365`, com os intervalos em dias corridos, igual ao `AnaliseInvestimentos.XTIR` (conferido no texto oficial em 01/10/2026). O parágrafo único manda divulgar a taxa anual com 2 casas decimais pelas regras da NBR 5891 (ABNT). **A regra de empate da NBR 5891 não foi conferida** (`docs/parametros-regulatorios.md`, item 2), então o modo de arredondamento continua parâmetro obrigatório: quem divulga o CET precisa escolher o modo que a norma pede. Cópias de terceiros da edição de 2014 indicam arredondar ao par (`MidpointRounding.ToEven`), mas a vigência dessa edição também não foi confirmada. O modo só muda o resultado num empate exato, como 12,345% (12,34% com `ToEven`, 12,35% com `AwayFromZero`). O fluxo deve conter todos os valores cobrados do cliente (amortizações, juros, tarifas, tributos, seguros e qualquer outro custo vinculado à operação, art. 4º, II), e o valor liberado deve vir já deduzido das despesas e tarifas pagas antecipadamente (art. 4º, I).

O fluxo entra como o cliente o vive: o valor liberado com um sinal e tarifas, seguros, tributos e parcelas com o sinal oposto. Indexadores variáveis não entram como previsão.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxos` | `ReadOnlySpan<decimal>` | Fluxo de caixa do crédito, em moeda, com o valor liberado num sinal e os pagamentos no sinal oposto; ao menos dois valores, com um positivo e um negativo. |
| `datas` | `ReadOnlySpan<DateOnly>` | Data de cada fluxo, na mesma ordem e com o mesmo tamanho de `fluxos`; nenhuma anterior à primeira. |
| `modoDeArredondamento` | `MidpointRounding` | Modo de arredondamento das 4 casas da fração; sem padrão, quem chama escolhe. |

## Retorno

O CET anual, em fração com 4 casas (0,10 = 10,00% a.a.).

## Exemplo

```csharp
var datas = new[] { new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1) };
decimal cet = Bancario.CET(new[] { 1000m, -1100m }, datas, MidpointRounding.AwayFromZero); // 0,10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `fluxos` tem menos de dois valores ou não tem ao menos um positivo e um negativo, os tamanhos de `fluxos` e `datas` diferem, alguma data é anterior à primeira, ou a taxa não converge (ver `AnaliseInvestimentos.XTIR`). |
