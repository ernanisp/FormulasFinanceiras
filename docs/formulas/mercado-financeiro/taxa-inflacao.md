<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaInflacao

`MercadoFinanceiro.TaxaInflacao` · [Mercado financeiro](README.md)

Calcula a taxa de inflação entre dois números-índice.

```csharp
public static decimal TaxaInflacao(decimal numeroIndiceInicial, decimal numeroIndiceFinal)
```

## Como é calculado

Taxa de inflação = (número-índice final − número-índice inicial) / número-índice inicial.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `numeroIndiceInicial` | `decimal` | Número-índice no início do período, adimensional. |
| `numeroIndiceFinal` | `decimal` | Número-índice no fim do período, adimensional. |

## Retorno

Taxa de inflação do período, em fração (0,10 = 10%).

## Exemplo

```csharp
var inflacao = MercadoFinanceiro.TaxaInflacao(100m, 110m); // 0,10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `numeroIndiceInicial` é zero. |

## Nome na biblioteca original

- `FinancialMarketsFormulas.CalcRateOfInflation` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
