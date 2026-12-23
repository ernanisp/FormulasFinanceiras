<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VPA

`Acoes.VPA` · [Ações](README.md)

Calcula o valor patrimonial por ação (VPA).

```csharp
public static decimal VPA(decimal patrimonioLiquido, decimal numeroAcoes)
```

## Como é calculado

VPA = patrimônio líquido / número de ações. Quanto o patrimônio contábil atribui a cada ação.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `patrimonioLiquido` | `decimal` | Patrimônio líquido, em moeda. |
| `numeroAcoes` | `decimal` | Número de ações, em unidades. |

## Retorno

Valor patrimonial por ação, em moeda por ação.

## Exemplo

```csharp
var vpa = Acoes.VPA(1000m, 100m); // 10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `numeroAcoes` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcBookValuePerShare` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
