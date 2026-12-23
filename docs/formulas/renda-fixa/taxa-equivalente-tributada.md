<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaEquivalenteTributada

`RendaFixa.TaxaEquivalenteTributada` · [Renda fixa](README.md)

Calcula a taxa tributada equivalente a uma taxa isenta de imposto de renda.

```csharp
public static decimal TaxaEquivalenteTributada(decimal taxaIsenta, decimal aliquotaIR)
```

## Como é calculado

Fórmula: `taxaTributada = taxaIsenta / (1 − aliquotaIR)`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaIsenta` | `decimal` | Taxa do investimento isento, em fração (0,10 = 10%). |
| `aliquotaIR` | `decimal` | Alíquota de IR do investimento tributado, em fração (0,15 = 15%); precisa ser menor que 1. |

## Retorno

Taxa bruta de um investimento tributado que empata com a isenta, em fração.

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `aliquotaIR` é maior ou igual a 1 (100%). |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcTaxEquivalentYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
