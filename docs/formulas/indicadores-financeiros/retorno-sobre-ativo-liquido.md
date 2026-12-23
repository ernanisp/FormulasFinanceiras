<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RetornoSobreAtivoLiquido

`IndicadoresFinanceiros.RetornoSobreAtivoLiquido` · [Indicadores financeiros](README.md)

Calcula o retorno sobre o ativo líquido (ativo fixo mais capital de giro).

```csharp
public static decimal RetornoSobreAtivoLiquido(decimal lucroLiquido, decimal ativoFixo, decimal capitalGiro)
```

## Como é calculado

Retorno sobre ativo líquido = lucro líquido / (ativo fixo + capital de giro). Quanto maior, melhor o retorno sobre os recursos efetivamente empregados na operação.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `ativoFixo` | `decimal` | Ativo fixo, em moeda. |
| `capitalGiro` | `decimal` | Capital de giro, em moeda. |

## Retorno

Retorno em fração do período (0,2 = 20%).

## Exemplo

```csharp
var retorno = IndicadoresFinanceiros.RetornoSobreAtivoLiquido(150m, 500m, 250m); // 0,2
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | Quando a soma de `ativoFixo` e `capitalGiro` é zero (o nome do parâmetro informado é `capitalGiro`). |

## Nome na biblioteca original

- `FinancialFormulas.CalcReturnOnNetAssets` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
