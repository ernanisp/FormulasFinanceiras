<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LucroBruto

`Contabil.LucroBruto` · [Contábil](README.md)

Calcula o lucro bruto.

```csharp
public static decimal LucroBruto(decimal receitaLiquida, decimal custoMercadoriasVendidas)
```

## Como é calculado

Lucro bruto = receita líquida − custo das mercadorias vendidas (CMV).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `receitaLiquida` | `decimal` | Receita líquida, em moeda. |
| `custoMercadoriasVendidas` | `decimal` | Custo das mercadorias vendidas (ou dos produtos/serviços), em moeda. |

## Retorno

Lucro bruto, em moeda.

## Exemplo

```csharp
var lucroBruto = Contabil.LucroBruto(750m, 450m); // 300
```

## Nome na biblioteca original

- `FinancialFormulas.CalcGrossProfit` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
