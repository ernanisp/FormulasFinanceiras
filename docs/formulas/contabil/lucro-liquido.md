<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LucroLiquido

`Contabil.LucroLiquido` · [Contábil](README.md)

Calcula o lucro líquido a partir do lucro bruto e das deduções.

```csharp
public static decimal LucroLiquido(decimal lucroBruto, decimal despesasOperacionais, decimal tributos, decimal despesasFinanceiras)
```

## Como é calculado

Lucro líquido = lucro bruto − despesas operacionais − tributos − despesas financeiras.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroBruto` | `decimal` | Lucro bruto, em moeda. |
| `despesasOperacionais` | `decimal` | Despesas operacionais, em moeda. |
| `tributos` | `decimal` | Tributos sobre o lucro, em moeda. |
| `despesasFinanceiras` | `decimal` | Despesas financeiras, em moeda. |

## Retorno

Lucro líquido, em moeda (negativo indica prejuízo).

## Exemplo

```csharp
var lucroLiquido = Contabil.LucroLiquido(300m, 120m, 30m, 20m); // 130
```

## Nome na biblioteca original

- `FinancialFormulas.CalcNetProfit` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
