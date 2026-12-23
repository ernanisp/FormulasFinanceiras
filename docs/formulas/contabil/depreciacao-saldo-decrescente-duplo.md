<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DepreciacaoSaldoDecrescenteDuplo

`Contabil.DepreciacaoSaldoDecrescenteDuplo` · [Contábil](README.md)

Calcula a depreciação do período pelo saldo decrescente com fator sobre a taxa linear (saldo duplo, por padrão).

```csharp
public static decimal DepreciacaoSaldoDecrescenteDuplo(decimal custoAquisicao, decimal valorResidual, decimal vidaUtil, int periodo, decimal fator = 2m)
```

## Como é calculado

Depreciação = mín(valor contábil × fator / vida útil, valor contábil − residual), sem passar de zero, com o valor contábil no início do período = custo × (1 − fator / vida útil)^(período − 1). A cota para quando o valor contábil chega ao residual. Com fator / vida útil de 1 ou mais, o bem se deprecia todo no primeiro período. Equivale à função BDD do Excel. Para trocar para o método linear quando ele der cota maior, use `Contabil.DepreciacaoSaldoDecrescenteComTrocaParaLinear`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `custoAquisicao` | `decimal` | Custo de aquisição do bem, em moeda; não pode ser negativo. |
| `valorResidual` | `decimal` | Valor residual, em moeda; de zero ao custo de aquisição. |
| `vidaUtil` | `decimal` | Vida útil do bem, em períodos; precisa ser maior que zero. |
| `periodo` | `int` | Período da cota, de 1 à vida útil. |
| `fator` | `decimal` | Fator sobre a taxa linear; precisa ser maior que zero. Padrão 2 (saldo duplo). |

## Retorno

Depreciação do período, em moeda.

## Exemplo

```csharp
// Exemplos da função BDD do Excel: custo 2.400, residual 300, 10 anos
var primeiroAno = Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 1); // 480
var segundoAno = Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 2, 1.5m); // 306
var decimoAno = Math.Round(Contabil.DepreciacaoSaldoDecrescenteDuplo(2400m, 300m, 10m, 10), 2); // 22,12
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `custoAquisicao` ou `valorResidual` é negativo, `vidaUtil` ou `fator` é menor ou igual a zero, ou `periodo` é menor que 1 ou maior que `vidaUtil`. |
| `ArgumentException` | `valorResidual` é maior que `custoAquisicao`. |
