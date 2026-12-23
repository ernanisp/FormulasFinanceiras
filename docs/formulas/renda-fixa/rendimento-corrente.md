<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RendimentoCorrente

`RendaFixa.RendimentoCorrente` · [Renda fixa](README.md)

Calcula o rendimento corrente (current yield) de um título.

```csharp
public static decimal RendimentoCorrente(decimal cuponsAnuais, decimal precoAtual)
```

## Como é calculado

Fórmula: `rendimento = cuponsAnuais / precoAtual`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `cuponsAnuais` | `decimal` | Soma dos cupons pagos em um ano, em moeda. |
| `precoAtual` | `decimal` | Preço de mercado atual do título, em moeda; não pode ser zero. |

## Retorno

Rendimento corrente anual, em fração (0,10 = 10% a.a.).

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `precoAtual` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcCurrentYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
