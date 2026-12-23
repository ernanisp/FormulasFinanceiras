<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LPA

`Acoes.LPA` · [Ações](README.md)

Calcula o lucro por ação (LPA) básico.

```csharp
public static decimal LPA(decimal lucroLiquido, decimal mediaPonderadaAcoes, decimal dividendosPreferenciais = 0m)
```

## Como é calculado

LPA = (lucro líquido − dividendos preferenciais) / média ponderada de ações. Convenção do CPC 41: o lucro atribuível aos acionistas ordinários é dividido pela média ponderada das ações em circulação no período.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `mediaPonderadaAcoes` | `decimal` | Média ponderada de ações em circulação no período, em unidades. |
| `dividendosPreferenciais` | `decimal` | Dividendos das ações preferenciais a deduzir do lucro, em moeda. Padrão 0. |

## Retorno

Lucro por ação, em moeda por ação.

## Exemplo

```csharp
var lpa = Acoes.LPA(1000m, 100m, dividendosPreferenciais: 100m); // 9
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `mediaPonderadaAcoes` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcEarningsPerShare` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
- `StocksBondsFormulas.CalcEarningsPerShare` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
