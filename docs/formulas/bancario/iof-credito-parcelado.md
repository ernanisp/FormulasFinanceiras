<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IOFCreditoParcelado

`Bancario.IOFCreditoParcelado` · [Bancário](README.md)

IOF de um crédito pago em parcelas: a alíquota diária incide sobre cada principal amortizado, pelo prazo até a sua parcela, e a adicional sobre o principal total.

```csharp
public static decimal IOFCreditoParcelado(ReadOnlySpan<decimal> principaisAmortizados, ReadOnlySpan<int> diasAteCadaParcela, decimal aliquotaDiaria, decimal aliquotaAdicional)
```

## Como é calculado

IOF = Σ (principal amortizado k × alíquota diária × min(dias k, 365)) + (Σ principais amortizados) × alíquota adicional. Mesmas ressalvas de `Bancario.IOFCredito`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `principaisAmortizados` | `ReadOnlySpan<decimal>` | Principal amortizado em cada parcela, em moeda; nenhum pode ser negativo. |
| `diasAteCadaParcela` | `ReadOnlySpan<int>` | Dias corridos entre a liberação e cada parcela, na mesma ordem e com o mesmo tamanho de `principaisAmortizados`; nenhum pode ser negativo. |
| `aliquotaDiaria` | `decimal` | Alíquota diária, em fração por dia (0,000082 = 0,0082% ao dia); não pode ser negativa. |
| `aliquotaAdicional` | `decimal` | Alíquota adicional, em fração do principal total (0,0038 = 0,38%); não pode ser negativa. |

## Retorno

O valor total do IOF, em moeda.

## Exemplo

```csharp
// 5.000 × 0,000082 × 30 + 5.000 × 0,000082 × 60 + 10.000 × 0,0038 = 12,3 + 24,6 + 38
decimal iof = Bancario.IOFCreditoParcelado(new[] { 5000m, 5000m }, new[] { 30, 60 }, 0.000082m, 0.0038m); // 74,9
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentException` | `principaisAmortizados` e `diasAteCadaParcela` têm tamanhos diferentes. |
| `ArgumentOutOfRangeException` | `aliquotaDiaria`, `aliquotaAdicional`, algum principal amortizado ou algum prazo em dias é negativo. |
| `OverflowException` | Um valor intermediário ou o resultado não cabe em `Decimal` (valores extremos). |
