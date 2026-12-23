<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ValorDaFirma

`Acoes.ValorDaFirma` · [Ações](README.md)

Calcula o valor da firma (EV, enterprise value).

```csharp
public static decimal ValorDaFirma(decimal valorDeMercado, decimal dividaBruta, decimal caixaEEquivalentes)
```

## Como é calculado

EV = valor de mercado das ações + dívida bruta − caixa e equivalentes. É o valor do negócio para todos os financiadores. Versão simples: participação de não controladores e ações preferenciais resgatáveis, quando relevantes, entram na dívida de quem chama. Não valida os argumentos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorDeMercado` | `decimal` | Valor de mercado das ações (cotação × quantidade de ações), em moeda. |
| `dividaBruta` | `decimal` | Dívida bruta (empréstimos, financiamentos e debêntures), em moeda. |
| `caixaEEquivalentes` | `decimal` | Caixa, equivalentes de caixa e aplicações financeiras líquidas, em moeda. |

## Retorno

O valor da firma, em moeda.

## Exemplo

```csharp
var ev = Acoes.ValorDaFirma(1000m, 400m, 100m); // 1300
```
