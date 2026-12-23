<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# ReceitaLiquida

`Contabil.ReceitaLiquida` · [Contábil](README.md)

Calcula a receita líquida de vendas.

```csharp
public static decimal ReceitaLiquida(decimal receitaBruta, decimal devolucoesEAbatimentos, decimal tributosSobreVendas = 0m)
```

## Como é calculado

Receita líquida = receita bruta − devoluções e abatimentos − tributos sobre vendas (Lei 6.404/1976, art. 187, I). Quais tributos entram fica com quem chama. Na reforma tributária (EC 132/2023 e LC 214/2025): em 2026, CBS e IBS de teste, compensáveis com PIS e Cofins; a partir de 2027, CBS e Imposto Seletivo no lugar de PIS e Cofins; ICMS e ISS reduzidos de 2029 a 2032 e extintos em 2033, com o IBS no lugar (ADCT, arts. 125 a 129). IBS e CBS não integram a própria base (LC 214, art. 12, § 2º, I), e o CPC 47, item 47, exclui do preço da transação as quantias cobradas em nome de terceiros: se a receita bruta já vier sem eles, não os deduza de novo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `receitaBruta` | `decimal` | Receita bruta de vendas, em moeda. |
| `devolucoesEAbatimentos` | `decimal` | Devoluções e abatimentos, em moeda. |
| `tributosSobreVendas` | `decimal` | Tributos incidentes sobre as vendas, em moeda (por exemplo, ICMS, ISS, PIS, Cofins, CBS, IBS e Imposto Seletivo, conforme o ano). Padrão 0. |

## Retorno

Receita líquida, em moeda.

## Exemplo

```csharp
var receita = Contabil.ReceitaLiquida(1000m, 50m, tributosSobreVendas: 200m); // 750
```

## Nome na biblioteca original

- `FinancialFormulas.CalcSalesRevenue` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
