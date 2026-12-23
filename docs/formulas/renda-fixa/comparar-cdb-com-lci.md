<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CompararCDBComLCI

`RendaFixa.CompararCDBComLCI` · [Renda fixa](README.md)

Compara um CDB tributado com uma LCI/LCA isenta (Lei 11.033/2004, art. 3º, II e IV) por taxa anual efetiva, para um prazo em dias corridos (base de 365 dias).

```csharp
public static ComparacaoCDBLCI CompararCDBComLCI(decimal taxaAnualCdb, decimal taxaAnualLci, int diasCorridos)
```

## Como é calculado

Com `anos = diasCorridos / 365`: rendimento bruto `(1 + taxa)^anos − 1` para cada título; o CDB é líquido do IR da tabela regressiva e a LCI/LCA é isenta. A taxa de CDB equivalente é `(brutoLci / (1 − alíquota) + 1)^(1/anos) − 1`. Não considera o IOF regressivo dos prazos com menos de 30 dias.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaAnualCdb` | `decimal` | Taxa anual bruta do CDB, em fração (0,12 = 12% a.a.); precisa ser maior que −1. |
| `taxaAnualLci` | `decimal` | Taxa anual da LCI/LCA, em fração (0,10 = 10% a.a.); precisa ser maior que −1. |
| `diasCorridos` | `int` | Prazo da aplicação, em dias corridos; precisa ser maior que zero. |

## Retorno

A alíquota aplicada, os rendimentos líquidos no prazo e a taxa anual de CDB que empata com a LCI/LCA.

## Exemplo

```csharp
var r = RendaFixa.CompararCDBComLCI(0.12m, 0.10m, 365);
// r.AliquotaIR = 0,175; r.RendimentoLiquidoCDB ≈ 0,099; r.RendimentoLiquidoLCI ≈ 0,10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaAnualCdb` ou `taxaAnualLci` é menor ou igual a −1, ou `diasCorridos` é menor ou igual a zero. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
