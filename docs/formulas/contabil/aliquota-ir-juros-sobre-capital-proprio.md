<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# AliquotaIRJurosSobreCapitalProprio

`Contabil.AliquotaIRJurosSobreCapitalProprio` · [Contábil](README.md)

Obtém a alíquota do IR na fonte sobre juros sobre capital próprio na data do pagamento ou do crédito.

```csharp
public static decimal AliquotaIRJurosSobreCapitalProprio(DateOnly dataPagamentoOuCredito)
```

## Como é calculado

O imposto incide "na data do pagamento ou do crédito ao beneficiário" (Lei 9.249/1995, art. 9º, § 2º): 15% até 31/12/2025 e 17,5% a partir de 01/01/2026 (LC 224/2025, arts. 8º e 14, III). A Lei 9.249 produz efeitos a partir de 01/01/1996 (art. 35). O tratamento do imposto retido (antecipação ou tributação definitiva, § 3º) depende do beneficiário e fica com quem chama.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `dataPagamentoOuCredito` | `DateOnly` | Data do pagamento ou do crédito ao beneficiário; a partir de 01/01/1996. |

## Retorno

Alíquota do IR na fonte, em fração (0,175 = 17,5%).

## Exemplo

```csharp
var aliquota = Contabil.AliquotaIRJurosSobreCapitalProprio(new DateOnly(2026, 3, 31)); // 0,175
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `dataPagamentoOuCredito` é anterior a 01/01/1996. |
