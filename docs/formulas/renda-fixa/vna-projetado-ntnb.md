<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# VNAProjetadoNTNB

`RendaFixa.VNAProjetadoNTNB` · [Renda fixa](README.md)

Projeta o VNA da NTN-B do dia 15 até a liquidação pela projeção do IPCA, pela regra da STN.

```csharp
public static decimal VNAProjetadoNTNB(decimal vna, decimal projecaoIPCA, int diasCorridosDecorridos, int diasCorridosDoPeriodo)
```

## Como é calculado

Fórmula: `VNA projetado = VNA × (1 + projeção)^pr`, com `pr = dias corridos do dia 15 até a liquidação / dias corridos entre os dois dias 15` truncado em 14 casas, a projeção arredondada em 2 casas na forma percentual (4 na fração), o VNA truncado em 6 casas e o resultado truncado em 6. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), Tabela 3 e exemplo da NTN-B.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `vna` | `decimal` | VNA no dia 15 do mês atual ou anterior, em moeda. |
| `projecaoIPCA` | `decimal` | Projeção do IPCA do mês, em fração (0,0046 = 0,46%); precisa ser maior que −1. |
| `diasCorridosDecorridos` | `int` | Dias corridos do dia 15 até a liquidação; de zero a `diasCorridosDoPeriodo`. |
| `diasCorridosDoPeriodo` | `int` | Dias corridos entre o dia 15 anterior e o seguinte; precisa ser maior que zero. |

## Retorno

VNA projetado para a liquidação, em moeda, com 6 casas decimais.

## Exemplo

```csharp
var vna = RendaFixa.VNAProjetadoNTNB(1726.926459m, 0.0046m, 6, 31);
// vna = 1.728,461136 (exemplo da STN: de 15/05 a 21/05/2008, sobre 15/05 a 15/06)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `projecaoIPCA` é menor ou igual a −1; `diasCorridosDoPeriodo` é menor ou igual a zero; ou `diasCorridosDecorridos` é negativo ou maior que `diasCorridosDoPeriodo`. |
