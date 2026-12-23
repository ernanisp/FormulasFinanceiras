<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DepreciacaoFiscal

`Contabil.DepreciacaoFiscal` · [Contábil](README.md)

Quota de depreciação fiscal do período: `custo × taxa × coeficiente × meses / 12`, limitada ao que falta depreciar do custo.

```csharp
public static decimal DepreciacaoFiscal(decimal custoAquisicao, decimal taxaAnual, decimal coeficienteDeTurnos, decimal meses, decimal depreciacaoAcumulada = 0m)
```

## Como é calculado

Quota = taxa anual × custo de aquisição (RIR/2018, Decreto 9.580/2018, art. 319; IN RFB 1.700/2017, art. 123), proporcional aos meses do período (art. 319, § 1º). Em quotas mensais, o mês em que o bem é posto em funcionamento ou baixado entra inteiro (art. 319, § 2º). A quota é dedutível a partir de quando o bem é instalado, posto em serviço ou em condições de produzir, e o acumulado não pode passar do custo de aquisição (art. 317, §§ 2º e 3º). O resultado nunca é negativo nem excede `custo − depreciação acumulada`.

A taxa anual do Anexo III da IN RFB 1.700/2017 sai de `Contabil.TaxaDepreciacaoFiscal`; para bem usado, use `Contabil.VidaUtilBemUsado`. O coeficiente de turnos vale só para bens móveis: 1 para um turno de oito horas, 1,5 para dois turnos e 2 para três turnos (RIR/2018, art. 323; Lei 3.470/1958, art. 69; conferidos no texto oficial em 29/10/2026). Ele é parâmetro obrigatório, sem padrão, porque depende de quantos turnos o bem opera. A depreciação acelerada incentivada (por exemplo, Lei 14.871/2024) fica fora desta função; essa lei manda calculá-la antes dos coeficientes de turnos (art. 2º, § 10).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custoAquisicao` | `decimal` | Custo de aquisição do bem, em moeda. |
| `taxaAnual` | `decimal` | Taxa anual de depreciação do bem, em fração (0,10 = 10% ao ano). |
| `coeficienteDeTurnos` | `decimal` | Coeficiente de turnos de trabalho, adimensional (1 para um turno). |
| `meses` | `decimal` | Número de meses do período, em meses. |
| `depreciacaoAcumulada` | `decimal` | Depreciação já acumulada do bem, em moeda. Padrão 0. |

## Retorno

Quota de depreciação do período, em moeda.

## Exemplo

```csharp
var quota = Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m); // 1000
var ultima = Contabil.DepreciacaoFiscal(10000m, 0.10m, 1m, 12m, depreciacaoAcumulada: 9800m); // 200
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `custoAquisicao`, `taxaAnual`, `meses` ou `depreciacaoAcumulada` é negativo, ou `coeficienteDeTurnos` é menor ou igual a zero. |
