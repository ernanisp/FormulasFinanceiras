<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LimiteJurosSobreCapitalProprio

`Contabil.LimiteJurosSobreCapitalProprio` · [Contábil](README.md)

Calcula o limite dos juros sobre capital próprio de um período.

```csharp
public static decimal LimiteJurosSobreCapitalProprio(decimal baseDeCalculo, decimal variacaoTJLP, decimal lucroAntesDosJuros, decimal lucrosAcumulados, decimal reservasDeLucros)
```

## Como é calculado

Fórmula: `limite = máx(0, mín(base × variaçãoTJLP, máx(lucroAntesDosJuros, lucrosAcumulados + reservasDeLucros) / 2))`.

O primeiro termo é o caput do art. 9º da Lei 9.249/1995: juros "calculados sobre as contas do patrimônio líquido e limitados à variação, pro rata dia, da TJLP". O segundo vem do § 1º (redação da Lei 9.430/1996): o pagamento ou crédito depende de "lucros, computados antes da dedução dos juros, ou de lucros acumulados e reservas de lucros, em montante igual ou superior ao valor de duas vezes os juros".

Fica a cargo de quem chama: a base, só com as contas do § 8º (capital social integralizado; reservas de capital do art. 13, § 2º, e do art. 14, parágrafo único, da Lei 6.404/1976; reservas de lucros, exceto a de incentivo fiscal do art. 195-A; ações em tesouraria, que reduzem; lucros ou prejuízos acumulados) e com os ajustes dos §§ 8º-A e 8º-B para atos entre partes dependentes, em vigor desde 01/01/2024 (§ 8º-C); a variação da TJLP no período, porque a lei diz "pro rata dia" sem fixar a convenção de contagem; e o lucro do período, porque a lei não diz se é antes ou depois do IR e da CSLL.

Os lucros acumulados, tanto na base quanto no segundo termo, seguem a IN RFB 1.700/2017, art. 75, § 1º, VI (redação da IN RFB 2.296/2025, em vigor desde 04/12/2025): a conta é "aquela apurada no decorrer do exercício social anterior, cujos valores foram incorporados ao patrimônio líquido após o encerramento desse período, momento a partir do qual poderão ser utilizados como base de cálculo dos juros sobre o capital próprio". O lucro do exercício em curso fica fora dessa conta; quem chama informa só o que já foi incorporado ao patrimônio líquido. A função não tem como conferir isso.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `baseDeCalculo` | `decimal` | Soma das contas do patrimônio líquido do § 8º, em moeda; negativa não gera juros. |
| `variacaoTJLP` | `decimal` | Variação da TJLP no período, pro rata dia, em fração (0,07 = 7%); não pode ser negativa. |
| `lucroAntesDosJuros` | `decimal` | Lucro do período antes da dedução dos juros, em moeda (pode ser negativo). |
| `lucrosAcumulados` | `decimal` | Lucros acumulados do exercício social anterior já incorporados ao patrimônio líquido (IN RFB 1.700/2017, art. 75, § 1º, VI), em moeda (pode ser negativo). |
| `reservasDeLucros` | `decimal` | Reservas de lucros, em moeda. |

## Retorno

Maior valor de juros sobre capital próprio dedutível e pagável no período, em moeda; nunca negativo.

## Exemplo

```csharp
var limite = Contabil.LimiteJurosSobreCapitalProprio(1000000m, 0.07m, 100000m, 30000m, 20000m); // 50000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `variacaoTJLP` é negativa. |
