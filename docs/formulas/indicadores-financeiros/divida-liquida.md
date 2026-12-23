<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DividaLiquida

`IndicadoresFinanceiros.DividaLiquida` · [Indicadores financeiros](README.md)

Calcula a dívida líquida.

```csharp
public static decimal DividaLiquida(decimal dividaBruta, decimal caixaEEquivalentes)
```

## Como é calculado

Dívida líquida = dívida bruta − caixa e equivalentes. Negativa quando o caixa supera a dívida (caixa líquido). Quais dívidas e aplicações entram é definição de quem chama. Não valida os argumentos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dividaBruta` | `decimal` | Dívida bruta (empréstimos, financiamentos e debêntures), em moeda. |
| `caixaEEquivalentes` | `decimal` | Caixa, equivalentes de caixa e aplicações financeiras líquidas, em moeda. |

## Retorno

A dívida líquida, em moeda.

## Exemplo

```csharp
var dividaLiquida = IndicadoresFinanceiros.DividaLiquida(400m, 100m); // 300
```
