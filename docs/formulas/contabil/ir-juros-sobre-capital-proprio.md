<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IRJurosSobreCapitalProprio

`Contabil.IRJurosSobreCapitalProprio` · [Contábil](README.md)

Calcula o IR na fonte sobre juros sobre capital próprio.

```csharp
public static decimal IRJurosSobreCapitalProprio(decimal juros, DateOnly dataPagamentoOuCredito)
```

## Como é calculado

Fórmula: `IR = juros × alíquota(dataPagamentoOuCredito)`, com a alíquota de `Contabil.AliquotaIRJurosSobreCapitalProprio`. Sem arredondamento.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `juros` | `decimal` | Juros pagos ou creditados, em moeda; não pode ser negativo. |
| `dataPagamentoOuCredito` | `DateOnly` | Data do pagamento ou do crédito ao beneficiário; a partir de 01/01/1996. |

## Retorno

IR retido na fonte, em moeda.

## Exemplo

```csharp
var ir = Contabil.IRJurosSobreCapitalProprio(10000m, new DateOnly(2026, 3, 31)); // 1750
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `juros` é negativo ou `dataPagamentoOuCredito` é anterior a 01/01/1996. |
