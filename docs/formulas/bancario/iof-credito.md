<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IOFCredito

`Bancario.IOFCredito` · [Bancário](README.md)

IOF de uma operação de crédito com pagamento único: `principal × (alíquota diária × min(dias, 365) + alíquota adicional)`.

```csharp
public static decimal IOFCredito(decimal principal, int diasDoPrazo, decimal aliquotaDiaria, decimal aliquotaAdicional)
```

## Como é calculado

Fonte: Decreto 6.306/2007, art. 7º. As alíquotas variam por tipo de tomador e por data do fato gerador. Na ADC 96, em 16/07/2025, o relator do STF restabeleceu a eficácia do Decreto 12.499/2025 (ad referendum do Plenário, com efeitos desde a edição) e manteve suspensa só a redação de 2025 dos §§ 15, 23 e 24 do art. 7º, que tratam do "risco sacado". Em 29/10/2026 o portal do STF não mostra referendo do Plenário nem julgamento de mérito (`docs/parametros-regulatorios.md`, item 1). Por isso as duas alíquotas são parâmetros obrigatórios, sem padrão. O teto de 365 dias vale quando a base não é a soma de saldos diários (art. 7º, §1º).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `principal` | `decimal` | Valor do principal da operação, em moeda; não pode ser negativo. |
| `diasDoPrazo` | `int` | Prazo da operação, em dias corridos; não pode ser negativo (acima de 365, vale 365). |
| `aliquotaDiaria` | `decimal` | Alíquota diária, em fração por dia (0,000082 = 0,0082% ao dia); não pode ser negativa. |
| `aliquotaAdicional` | `decimal` | Alíquota adicional, em fração do principal (0,0038 = 0,38%); não pode ser negativa. |

## Retorno

O valor do IOF, em moeda.

## Exemplo

```csharp
// 10.000 × (0,000082 × 30 + 0,0038)
decimal iof = Bancario.IOFCredito(10000m, 30, 0.000082m, 0.0038m); // 62,6
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `principal`, `diasDoPrazo`, `aliquotaDiaria` ou `aliquotaAdicional` é negativo. |
