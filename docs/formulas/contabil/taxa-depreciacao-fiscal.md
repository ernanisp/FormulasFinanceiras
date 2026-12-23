<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# TaxaDepreciacaoFiscal

`Contabil.TaxaDepreciacaoFiscal` · [Contábil](README.md)

Obtém a taxa anual de depreciação fiscal de um bem pela sua classificação NCM.

```csharp
public static decimal TaxaDepreciacaoFiscal(string ncm)
```

## Como é calculado

Taxa = 1 / `Contabil.PrazoVidaUtilFiscal`. A taxa sai do prazo, que é o que o art. 124, § 1º, da IN RFB 1.700/2017 fixa, e não da coluna de taxas do anexo: 3 anos dá 1/3 exato, e não os 33,3% impressos. A coluna impressa diverge do prazo em duas linhas: 8517 traz "0%", corrigido para 20% pela retificação do DOU de 13/04/2017, e 8905 traz "%" sem número desde a IN SRF 162/1998; aqui sai 5%, de 20 anos. Use o resultado como `taxaAnual` de `Contabil.DepreciacaoFiscal`.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ncm` | `string` | Código NCM do bem, com ou sem pontos (de 4 a 8 dígitos). |

## Retorno

Taxa anual de depreciação, em fração (0,20 = 20% ao ano).

## Exemplo

```csharp
var taxa = Contabil.TaxaDepreciacaoFiscal("8704"); // 0,25
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentNullException` | `ncm` é nulo. |
| `ArgumentException` | O NCM não tem prazo único no Anexo III (veja `Contabil.PrazoVidaUtilFiscal`). |
