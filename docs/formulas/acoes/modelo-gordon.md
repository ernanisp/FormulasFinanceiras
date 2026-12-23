<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ModeloGordon

`Acoes.ModeloGordon` · [Ações](README.md)

Calcula o preço justo de uma ação pelo modelo de crescimento constante de Gordon.

```csharp
public static decimal ModeloGordon(decimal dividendoProximoPeriodo, decimal taxaRetornoExigida, decimal taxaCrescimento)
```

## Como é calculado

Preço = dividendo do próximo período / (taxa de retorno exigida − taxa de crescimento). É o valor presente de uma perpetuidade crescente: só converge se a taxa exigida superar o crescimento.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividendoProximoPeriodo` | `decimal` | Dividendo esperado no próximo período, em moeda por ação. |
| `taxaRetornoExigida` | `decimal` | Taxa de retorno exigida por período, em fração (0,10 = 10%). |
| `taxaCrescimento` | `decimal` | Taxa de crescimento perpétuo do dividendo por período, em fração (0,04 = 4%). |

## Retorno

Preço justo da ação, em moeda.

## Exemplo

```csharp
var preco = Acoes.ModeloGordon(6m, 0.10m, 0.04m); // 100
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaCrescimento` é menor ou igual a −100% (−1), ou `taxaRetornoExigida` é menor ou igual a `taxaCrescimento`. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcStockPresentValueWithConstantGrowth` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
