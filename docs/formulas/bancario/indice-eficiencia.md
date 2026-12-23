<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IndiceEficiencia

`Bancario.IndiceEficiencia` · [Bancário](README.md)

Calcula o índice de eficiência: despesas não financeiras em relação às receitas.

```csharp
public static decimal IndiceEficiencia(decimal despesasNaoFinanceiras, decimal receitas)
```

## Como é calculado

Índice = Despesas não financeiras / Receitas. Quanto menor, menos despesa por unidade de receita.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `despesasNaoFinanceiras` | `decimal` | Despesas não financeiras, em moeda. |
| `receitas` | `decimal` | Receitas do mesmo período, em moeda; não pode ser zero. |

## Retorno

O índice de eficiência, em fração (0,6 = 60%).

## Exemplo

```csharp
decimal indice = Bancario.IndiceEficiencia(600m, 1000m); // 0,6
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `receitas` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcEfficiencyRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
