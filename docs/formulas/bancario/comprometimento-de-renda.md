<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ComprometimentoDeRenda

`Bancario.ComprometimentoDeRenda` · [Bancário](README.md)

Calcula o comprometimento de renda: a fatia da renda bruta mensal tomada pelas parcelas.

```csharp
public static decimal ComprometimentoDeRenda(decimal parcelasMensais, decimal rendaBrutaMensal)
```

## Como é calculado

Comprometimento = Parcelas mensais / Renda bruta mensal.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `parcelasMensais` | `decimal` | Soma das parcelas mensais de crédito, em moeda. |
| `rendaBrutaMensal` | `decimal` | Renda bruta mensal, em moeda; não pode ser zero. |

## Retorno

O comprometimento, em fração da renda (0,3 = 30%).

## Exemplo

```csharp
decimal comprometimento = Bancario.ComprometimentoDeRenda(1500m, 5000m); // 0,3
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `rendaBrutaMensal` é zero. |

## Nome na biblioteca original

- `BankingFormulas.CalcDebtToIncomeRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
