<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LTV

`Bancario.LTV` · [Bancário](README.md)

Calcula o LTV (loan-to-value): a razão entre o valor financiado e o valor da garantia.

```csharp
public static decimal LTV(decimal valorFinanciado, decimal valorGarantia)
```

## Como é calculado

LTV = Valor financiado / Valor da garantia.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFinanciado` | `decimal` | Valor financiado, em moeda. |
| `valorGarantia` | `decimal` | Valor da garantia (por exemplo, o imóvel), em moeda; não pode ser zero. |

## Retorno

O LTV, em fração (0,8 = 80%).

## Exemplo

```csharp
decimal ltv = Bancario.LTV(80000m, 100000m); // 0,8
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorGarantia` é zero. |

## Nome na biblioteca original

- `BankingFormulas.CalcLoanToValueRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
