<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorPresentePerpetuidade

`MatematicaFinanceira.ValorPresentePerpetuidade` · [Matemática financeira](README.md)

Calcula o valor presente de uma perpetuidade (fluxo constante e infinito).

```csharp
public static decimal ValorPresentePerpetuidade(decimal fluxoPorPeriodo, decimal taxaDesconto)
```

## Como é calculado

VP = F / i, com o primeiro fluxo ao fim do primeiro período.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `fluxoPorPeriodo` | `decimal` | Fluxo recebido a cada período, em moeda. |
| `taxaDesconto` | `decimal` | Taxa de desconto por período, em fração (0,05 = 5%). Precisa ser maior que zero. |

## Retorno

Valor presente da perpetuidade, em moeda.

## Exemplo

```csharp
var vp = MatematicaFinanceira.ValorPresentePerpetuidade(100m, 0.05m); // 2000
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | Quando `taxaDesconto` é menor ou igual a zero. |

## Nome na biblioteca original

- `GeneralFinanceFormulas.CalcPresentValueOfPerpetuity` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcPreferredStockValue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcStockPresentValueWithZeroGrowth` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
