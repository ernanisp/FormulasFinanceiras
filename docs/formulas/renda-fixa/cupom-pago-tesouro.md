<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# CupomPagoTesouro

`RendaFixa.CupomPagoTesouro` · [Renda fixa](README.md)

Calcula o cupom semestral pago pela STN na data de pagamento ou no vencimento.

```csharp
public static decimal CupomPagoTesouro(decimal valorBase, decimal taxaCupomAnual)
```

## Como é calculado

Fórmula: `cupom = valorBase × fator`, com `fator = (1 + taxa)^0,5 − 1` arredondado em 8 casas e o cupom truncado em 6. Para a NTN-F o valor base é o valor nominal (1.000) e a taxa é `RendaFixa.TaxaCupomNTNF`; para a NTN-B é o VNA da data e `RendaFixa.TaxaCupomNTNB`. Fonte: Metodologia de Cálculo dos Títulos Públicos Federais (STN), exemplos de cupom da NTN-B e da NTN-F.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorBase` | `decimal` | Valor nominal (NTN-F) ou VNA da data de pagamento (NTN-B), em moeda. |
| `taxaCupomAnual` | `decimal` | Taxa anual do cupom, em fração (0,10 = 10% a.a.); precisa ser maior que −1. |

## Retorno

Valor do cupom pago, em moeda, com 6 casas decimais.

## Exemplo

```csharp
var cupom = RendaFixa.CupomPagoTesouro(1000m, RendaFixa.TaxaCupomNTNF);
// cupom = 48,808850 (exemplo da STN)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `taxaCupomAnual` é menor ou igual a −1. |
