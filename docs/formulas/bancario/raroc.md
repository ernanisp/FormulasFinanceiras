<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RAROC

`Bancario.RAROC` · [Bancário](README.md)

Calcula o RAROC (retorno ajustado ao risco sobre o capital).

```csharp
public static decimal RAROC(decimal retornoEsperado, decimal capitalEconomico)
```

## Como é calculado

RAROC = Retorno esperado / Capital econômico.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `retornoEsperado` | `decimal` | Retorno esperado, em moeda. |
| `capitalEconomico` | `decimal` | Capital econômico alocado, em moeda; não pode ser zero. |

## Retorno

O RAROC, em fração (0,25 = 25%).

## Exemplo

```csharp
decimal raroc = Bancario.RAROC(50m, 200m); // 0,25
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `capitalEconomico` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcRiskAdjustedReturnOnCapital` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
