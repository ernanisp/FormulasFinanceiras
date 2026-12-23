<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LucroOperacional

`Contabil.LucroOperacional` · [Contábil](README.md)

Calcula o lucro operacional.

```csharp
public static decimal LucroOperacional(decimal lucroBruto, decimal despesasOperacionais)
```

## Como é calculado

Lucro operacional = lucro bruto − despesas operacionais.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `lucroBruto` | `decimal` | Lucro bruto, em moeda. |
| `despesasOperacionais` | `decimal` | Despesas operacionais, em moeda. |

## Retorno

Lucro operacional, em moeda.

## Exemplo

```csharp
var lucroOperacional = Contabil.LucroOperacional(300m, 120m); // 180
```

## Nome na biblioteca original

- `FinancialFormulas.CalcOperatingProfit` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
