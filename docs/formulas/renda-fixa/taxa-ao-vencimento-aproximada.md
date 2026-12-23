<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaAoVencimentoAproximada

`RendaFixa.TaxaAoVencimentoAproximada` · [Renda fixa](README.md)

Calcula a taxa aproximada ao vencimento (YTM aproximada) de um título com cupom.

```csharp
public static decimal TaxaAoVencimentoAproximada(decimal cupom, decimal valorFace, decimal preco, decimal anosAteVencimento)
```

## Como é calculado

Fórmula: `YTM ≈ (cupom + (valorFace − preco) / anosAteVencimento) / ((valorFace + preco) / 2)`. É uma aproximação; para a taxa exata use `RendaFixa.TaxaAoVencimento`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `cupom` | `decimal` | Cupom pago por ano, em moeda. |
| `valorFace` | `decimal` | Valor de face recebido no vencimento, em moeda. |
| `preco` | `decimal` | Preço pago, em moeda. |
| `anosAteVencimento` | `decimal` | Prazo até o vencimento, em anos; precisa ser maior que zero. |

## Retorno

Taxa aproximada ao vencimento, em fração anual (0,10 = 10% a.a.).

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `anosAteVencimento` é menor ou igual a zero. |
| `ArgumentException` | A soma de `valorFace` e `preco` é zero (parâmetro `preco`). |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcApproxYieldToMaturity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
