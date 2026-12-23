<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaAoVencimento

`RendaFixa.TaxaAoVencimento` · [Renda fixa](README.md)

Calcula a taxa ao vencimento (YTM) exata de um título com cupons periódicos.

```csharp
public static decimal TaxaAoVencimento(decimal cupomPorPeriodo, decimal valorFace, decimal preco, int numeroPeriodos)
```

## Como é calculado

É a taxa y que resolve `preco = Σ cupom / (1 + y)^t + valorFace / (1 + y)^n`, com t = 1 … n: o título comprado na data de um cupom, com o próximo cupom a um período. Não tem fórmula fechada: sai por cálculo iterativo em double (~15 dígitos), com a mesma conta da função TAXA do Excel. A taxa vem por período do cupom (cupom semestral dá taxa semestral); para anualizar, use `MatematicaFinanceira.TaxaEquivalente`. Para títulos públicos com prazo em dias úteis, use as funções do Tesouro.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `cupomPorPeriodo` | `decimal` | Cupom pago a cada período, em moeda; não pode ser negativo. |
| `valorFace` | `decimal` | Valor de face pago no vencimento, em moeda; não pode ser negativo. |
| `preco` | `decimal` | Preço pago, em moeda; precisa ser maior que zero. |
| `numeroPeriodos` | `int` | Número de cupons até o vencimento; precisa ser maior que zero. |

## Retorno

Taxa ao vencimento por período, em fração (0,05 = 5%).

## Exemplo

```csharp
// Comprado ao par, a taxa é a do cupom: 10 por período sobre face 100
var taxa = Math.Round(RendaFixa.TaxaAoVencimento(10m, 100m, 100m, 3), 12); // 0,10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `cupomPorPeriodo` ou `valorFace` é negativo, ou `preco` ou `numeroPeriodos` é menor ou igual a zero. |
| `ArgumentException` | `cupomPorPeriodo` e `valorFace` são ambos zero (parâmetro `valorFace`). |
