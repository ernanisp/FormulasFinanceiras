<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PaybackDescontadoFluxoConstante

`AnaliseInvestimentos.PaybackDescontadoFluxoConstante` · [Análise de investimentos](README.md)

Calcula o payback descontado de um investimento com fluxo constante por período, por fórmula fechada.

```csharp
public static decimal PaybackDescontadoFluxoConstante(decimal investimentoInicial, decimal taxaDesconto, decimal fluxoPorPeriodo)
```

## Como é calculado

Payback = ln(1 / (1 − I × i / F)) / ln(1 + i), em períodos (fracionário). Com taxa zero, vale o payback simples I / F (limite quando i tende a 0). Se I × i ≥ F, o fluxo não cobre os juros do investimento e o projeto nunca se paga: a chamada falha em vez de devolver `null`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `investimentoInicial` | `decimal` | Investimento inicial (I), em moeda. |
| `taxaDesconto` | `decimal` | Taxa de desconto (i) por período, em fração (0,1 = 10%); precisa ser maior que −1. |
| `fluxoPorPeriodo` | `decimal` | Fluxo de caixa constante (F) por período, em moeda; precisa ser maior que zero. |

## Retorno

O payback descontado em número de períodos.

## Exemplo

```csharp
// taxa zero: igual ao payback simples, 1000 / 250
decimal periodos = AnaliseInvestimentos.PaybackDescontadoFluxoConstante(1000m, 0m, 250m); // 4
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaDesconto` é menor ou igual a −1 (−100%), ou `fluxoPorPeriodo` é menor ou igual a zero. |
| `ArgumentException` | Com taxa diferente de zero, `investimentoInicial` × `taxaDesconto` não é menor que `fluxoPorPeriodo`: o projeto nunca se paga. |

## Nome na biblioteca original

- `CorporateFormulas.CalcDiscountedPaybackPeriod` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
