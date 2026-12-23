<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DepreciacaoSaldoDecrescenteComTrocaParaLinear

`Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear` · [Contábil](README.md)

Calcula a depreciação do período pelo saldo decrescente, trocando para o método linear quando ele der cota maior.

```csharp
public static decimal DepreciacaoSaldoDecrescenteComTrocaParaLinear(decimal custoAquisicao, decimal valorResidual, int vidaUtil, int periodo, decimal fator = 2m)
```

## Como é calculado

Em cada período, compara a cota do saldo decrescente (`Contabil.DepreciacaoSaldoDecrescenteDuplo`) com a linear sobre o que falta depreciar: (valor contábil − residual) / (vida útil − período + 1). No primeiro período em que a linear for maior, passa a usá-la até o fim, com a mesma cota. A soma das cotas da vida útil dá custo − residual.

Equivale à função BDV do Excel com períodos inteiros e troca ligada: `BDV(custo; residual; vida; período − 1; período; fator; FALSO)`. Para a depreciação de um intervalo de períodos, some as cotas. Períodos fracionários do BDV não estão cobertos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custoAquisicao` | `decimal` | Custo de aquisição do bem, em moeda; não pode ser negativo. |
| `valorResidual` | `decimal` | Valor residual, em moeda; de zero ao custo de aquisição. |
| `vidaUtil` | `int` | Vida útil do bem, em períodos inteiros; precisa ser maior que zero. |
| `periodo` | `int` | Período da cota, de 1 à vida útil. |
| `fator` | `decimal` | Fator sobre a taxa linear; precisa ser maior que zero. Padrão 2 (saldo duplo). |

## Retorno

Depreciação do período, em moeda.

## Exemplo

```csharp
// Custo 2.400, sem residual, 10 anos: a troca para o linear acontece no 7º ano (629,1456 / 4)
var setimoAno = Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear(2400m, 0m, 10, 7); // 157,2864
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `custoAquisicao` ou `valorResidual` é negativo, `vidaUtil` ou `fator` é menor ou igual a zero, ou `periodo` é menor que 1 ou maior que `vidaUtil`. |
| `ArgumentException` | `valorResidual` é maior que `custoAquisicao`. |
