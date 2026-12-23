<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LPADiluido

`Acoes.LPADiluido` · [Ações](README.md)

Calcula o lucro por ação (LPA) diluído, somando as ações potenciais ao denominador.

```csharp
public static decimal LPADiluido(decimal lucroLiquido, decimal mediaPonderadaAcoes, decimal acoesPotenciais, decimal dividendosPreferenciais = 0m)
```

## Como é calculado

LPA diluído = (lucro líquido − dividendos preferenciais) / (média ponderada de ações + ações potenciais). As ações potenciais (opções, conversíveis etc.) são informadas já como quantidade equivalente de ações; o método não ajusta o numerador por efeitos de conversão.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroLiquido` | `decimal` | Lucro líquido do período, em moeda. |
| `mediaPonderadaAcoes` | `decimal` | Média ponderada de ações em circulação, em unidades. |
| `acoesPotenciais` | `decimal` | Ações adicionais que existiriam com a conversão dos instrumentos diluidores, em unidades. |
| `dividendosPreferenciais` | `decimal` | Dividendos das ações preferenciais a deduzir do lucro, em moeda. Padrão 0. |

## Retorno

Lucro diluído por ação, em moeda por ação.

## Exemplo

```csharp
var lpaDiluido = Acoes.LPADiluido(1000m, 80m, 20m); // 10
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | A soma de `mediaPonderadaAcoes` e `acoesPotenciais` é zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcDilutedEarningsPerShare` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
