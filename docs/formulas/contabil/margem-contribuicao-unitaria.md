<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# MargemContribuicaoUnitaria

`Contabil.MargemContribuicaoUnitaria` · [Contábil](README.md)

Calcula a margem de contribuição unitária.

```csharp
public static decimal MargemContribuicaoUnitaria(decimal precoVendaUnitario, decimal custoVariavelUnitario)
```

## Como é calculado

Margem de contribuição unitária = preço de venda unitário − custo variável unitário.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `precoVendaUnitario` | `decimal` | Preço de venda por unidade, em moeda. |
| `custoVariavelUnitario` | `decimal` | Custo variável por unidade, em moeda. |

## Retorno

Margem de contribuição por unidade, em moeda.

## Exemplo

```csharp
var margem = Contabil.MargemContribuicaoUnitaria(50m, 30m); // 20
```

## Nome na biblioteca original

- `CorporateFormulas.CalcContributionMargin` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
