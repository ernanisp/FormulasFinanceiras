<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PEG

`Acoes.PEG` · [Ações](README.md)

Calcula o índice PEG (preço/lucro ajustado pelo crescimento do lucro).

```csharp
public static decimal PEG(decimal precoSobreLucro, decimal crescimentoLpa)
```

## Como é calculado

PEG = P/L / (crescimento do LPA × 100). O crescimento é recebido em fração (0,10 = 10%); a convenção de mercado divide pelo crescimento em pontos percentuais, por isso o método multiplica por 100.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `precoSobreLucro` | `decimal` | Múltiplo P/L, em vezes. |
| `crescimentoLpa` | `decimal` | Crescimento esperado do LPA, em fração (0,10 = 10%). |

## Retorno

Índice PEG, adimensional.

## Exemplo

```csharp
var peg = Acoes.PEG(15m, 0.10m); // 1,5
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `crescimentoLpa` é zero. |

## Nome na biblioteca original

- `FinancialFormulas.CalcPegRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
