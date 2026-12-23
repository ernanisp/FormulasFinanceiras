<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# RentabilidadeAnualizadaSimples

`RendaFixa.RentabilidadeAnualizadaSimples` · [Renda fixa](README.md)

Calcula a rentabilidade anualizada simples (juros lineares) de uma compra a preço de desconto.

```csharp
public static decimal RentabilidadeAnualizadaSimples(decimal valorFace, decimal preco, decimal diasAteVencimento, BaseDias baseDias = BaseDias.Corridos365)
```

## Como é calculado

Fórmula: `rentabilidade = ((valorFace − preco) / preco) × (diasPorAno / diasAteVencimento)`. Os dias por ano vêm de `baseDias` (365 corridos por padrão).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorFace` | `decimal` | Valor de face recebido no vencimento, em moeda. |
| `preco` | `decimal` | Preço pago, em moeda; não pode ser zero. |
| `diasAteVencimento` | `decimal` | Dias até o vencimento, na contagem de `baseDias`; precisa ser maior que zero. |
| `baseDias` | `BaseDias` | Base de dias do ano usada para anualizar; padrão `BaseDias.Corridos365`. |

## Retorno

Rentabilidade anualizada, em fração (0,10 = 10% a.a.).

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `preco` é zero, ou `diasAteVencimento` é menor ou igual a zero. |

## Nome na biblioteca original

- `StocksBondsFormulas.CalcBondEquivalentYield` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
