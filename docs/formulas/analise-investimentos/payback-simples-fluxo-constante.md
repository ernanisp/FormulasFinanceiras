<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PaybackSimplesFluxoConstante

`AnaliseInvestimentos.PaybackSimplesFluxoConstante` · [Análise de investimentos](README.md)

Calcula o payback simples de um investimento com fluxo constante por período.

```csharp
public static decimal PaybackSimplesFluxoConstante(decimal investimentoInicial, decimal fluxoPorPeriodo)
```

## Como é calculado

Payback = I / F, em períodos (fracionário, sem arredondar para períodos inteiros).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `investimentoInicial` | `decimal` | Investimento inicial (I), em moeda. |
| `fluxoPorPeriodo` | `decimal` | Fluxo de caixa constante (F) por período, em moeda; precisa ser maior que zero. |

## Retorno

O payback em número de períodos.

## Exemplo

```csharp
decimal periodos = AnaliseInvestimentos.PaybackSimplesFluxoConstante(1000m, 250m); // 4
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `fluxoPorPeriodo` é menor ou igual a zero. |

## Nome na biblioteca original

- `CorporateFormulas.CalcPaybackPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
