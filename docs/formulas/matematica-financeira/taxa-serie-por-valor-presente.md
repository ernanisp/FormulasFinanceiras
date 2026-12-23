<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaSeriePorValorPresente

`MatematicaFinanceira.TaxaSeriePorValorPresente` · [Matemática financeira](README.md)

Calcula a taxa por período de uma série uniforme de pagamentos postecipados que quita um valor presente: a taxa implícita de um financiamento.

```csharp
public static decimal TaxaSeriePorValorPresente(decimal valorPresente, decimal pagamento, decimal numeroPeriodos, decimal valorFuturo = 0m, bool antecipado = false)
```

## Como é calculado

É a taxa i que resolve VP = PMT × (1 − (1 + i)^(−n)) / i + VF × (1 + i)^(−n); com pagamento antecipado, o termo dos pagamentos é multiplicado por (1 + i). Não tem fórmula fechada: sai por cálculo iterativo em double (~15 dígitos). Equivale à função TAXA do Excel, `TAXA(n; −PMT; VP; −VF; tipo)`: lá o pagamento e o valor futuro entram com sinal oposto ao do valor presente, e o tipo 1 corresponde a `antecipado` verdadeiro.

Cobre o caso de um financiamento: recebe-se VP e devolvem-se os pagamentos e o valor futuro (balão ou resíduo). Se PMT × n + VF = VP, a taxa é zero; se for menor, a taxa sai negativa. A taxa vem na unidade de tempo dos períodos (parcelas mensais dão taxa mensal); para anualizar, use `MatematicaFinanceira.TaxaEquivalente`. Para fluxos irregulares, use `AnaliseInvestimentos.TIR`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorPresente` | `decimal` | Valor financiado, em moeda. Precisa ser maior que zero. |
| `pagamento` | `decimal` | Valor de cada pagamento, em moeda; não pode ser negativo. |
| `numeroPeriodos` | `decimal` | Quantidade de pagamentos. Precisa ser maior que zero; com pagamento antecipado, pelo menos 1. |
| `valorFuturo` | `decimal` | Valor pago junto com o último período (balão), em moeda; não pode ser negativo. Padrão 0. |
| `antecipado` | `bool` | Verdadeiro quando os pagamentos são no início de cada período (tipo 1 do Excel). Padrão falso. |

## Retorno

Taxa de juros por período, em fração (0,01 = 1%).

## Exemplo

```csharp
// Exemplo da função TAXA do Excel: R$ 8.000 em 48 parcelas de R$ 200
var taxa = Math.Round(MatematicaFinanceira.TaxaSeriePorValorPresente(8000m, 200m, 48m), 6); // 0,007701
// Sem juros: 4 parcelas de 250 quitam 1000
var semJuros = MatematicaFinanceira.TaxaSeriePorValorPresente(1000m, 250m, 4m); // 0
// Com balão: 1100 quitados com 3 parcelas de 100 e 800 no fim, sem juros
var comBalao = MatematicaFinanceira.TaxaSeriePorValorPresente(1100m, 100m, 3m, valorFuturo: 800m); // 0
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `valorPresente` ou `numeroPeriodos` é menor ou igual a zero, ou `pagamento` ou `valorFuturo` é negativo. |
| `ArgumentException` | `pagamento` e `valorFuturo` são ambos zero; ou, com pagamento antecipado, `numeroPeriodos` é menor que 1, `valorPresente` não é maior que `pagamento`, ou há um só pagamento e nenhum valor futuro (sem taxa definida); ou a busca não encontra uma taxa que zere o resíduo. |
