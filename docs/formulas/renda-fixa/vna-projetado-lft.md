<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VNAProjetadoLFT

`RendaFixa.VNAProjetadoLFT` · [Renda fixa](README.md)

Projeta o VNA da LFT por um dia útil pela Meta Selic, pela regra da STN.

```csharp
public static decimal VNAProjetadoLFT(decimal vna, decimal metaSelicAnual)
```

## Como é calculado

Fórmula: `VNA projetado = VNA × (1 + Meta Selic)^(1/252)`, com o VNA truncado em 6 casas, a Meta Selic truncada em 4 casas na forma percentual (6 na fração), o expoente 1/252 truncado em 14 casas e o resultado truncado em 6. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), exemplo da LFT.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vna` | `decimal` | VNA do dia útil anterior à liquidação, em moeda. |
| `metaSelicAnual` | `decimal` | Meta Selic anual, em fração (0,1175 = 11,75% a.a.); precisa ser maior que −1. |

## Retorno

VNA projetado para a liquidação, em moeda, com 6 casas decimais.

## Exemplo

```csharp
var vna = RendaFixa.VNAProjetadoLFT(3449.694215m, 0.1175m);
// vna = 3.451,215345 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `metaSelicAnual` é menor ou igual a −1. |
