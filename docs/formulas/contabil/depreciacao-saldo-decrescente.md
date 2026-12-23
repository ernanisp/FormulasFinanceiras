<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# DepreciacaoSaldoDecrescente

`Contabil.DepreciacaoSaldoDecrescente` · [Contábil](README.md)

Calcula a depreciação do período pelo método do saldo decrescente.

```csharp
public static decimal DepreciacaoSaldoDecrescente(decimal taxaDepreciacao, decimal valorContabilInicioPeriodo)
```

## Como é calculado

Depreciação = taxa de depreciação × valor contábil no início do período. A cota diminui a cada período porque a base é o saldo contábil remanescente. Não valida os argumentos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `taxaDepreciacao` | `decimal` | Taxa de depreciação por período, em fração (0,20 = 20%). |
| `valorContabilInicioPeriodo` | `decimal` | Valor contábil do bem no início do período, em moeda. |

## Retorno

Depreciação do período, em moeda.

## Exemplo

```csharp
var cota = Contabil.DepreciacaoSaldoDecrescente(0.20m, 10000m); // 2000
```

## Nome na biblioteca original

- `FinancialFormulas.CalcDecliningBalance` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
