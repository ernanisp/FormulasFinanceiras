<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# SpreadCompraVenda

`MercadoFinanceiro.SpreadCompraVenda` · [Mercado financeiro](README.md)

Calcula o spread entre as melhores ofertas de venda e de compra (bid-ask).

```csharp
public static decimal SpreadCompraVenda(decimal melhorOfertaCompra, decimal melhorOfertaVenda)
```

## Como é calculado

Spread = melhor oferta de venda − melhor oferta de compra. Mede o custo implícito de negociar o ativo. Não valida os argumentos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `melhorOfertaCompra` | `decimal` | Melhor preço de compra (bid), em moeda. |
| `melhorOfertaVenda` | `decimal` | Melhor preço de venda (ask), em moeda. |

## Retorno

Spread, em moeda.

## Exemplo

```csharp
var spread = MercadoFinanceiro.SpreadCompraVenda(9.98m, 10.02m); // 0,04
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcBidAskSpread` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
