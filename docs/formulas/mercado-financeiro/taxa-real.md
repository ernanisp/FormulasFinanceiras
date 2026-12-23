<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaReal

`MercadoFinanceiro.TaxaReal` · [Mercado financeiro](README.md)

Calcula a taxa real de juros descontando a inflação da taxa nominal.

```csharp
public static decimal TaxaReal(decimal taxaNominal, decimal taxaInflacao)
```

## Como é calculado

Taxa real = (1 + taxa nominal) / (1 + taxa de inflação) − 1 (equação de Fisher, forma exata, e não a aproximação taxa nominal − inflação). Nominal e inflação devem estar no mesmo período.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaNominal` | `decimal` | Taxa nominal do período, em fração (0,10 = 10%). |
| `taxaInflacao` | `decimal` | Taxa de inflação do mesmo período, em fração (0,05 = 5%). |

## Retorno

Taxa real do período, em fração.

## Exemplo

```csharp
var real = MercadoFinanceiro.TaxaReal(0.10m, 0.10m); // 0
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaNominal` ou `taxaInflacao` é menor ou igual a −100% (−1). |

## Nome na biblioteca original

- `FinancialMarketsFormulas.CalcRealRateOfReturn` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
