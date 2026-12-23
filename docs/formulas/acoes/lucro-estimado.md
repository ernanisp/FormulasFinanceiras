<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# LucroEstimado

`Acoes.LucroEstimado` · [Ações](README.md)

Calcula o lucro estimado a partir da receita e das despesas projetadas.

```csharp
public static decimal LucroEstimado(decimal receitaProjetada, decimal despesasProjetadas)
```

## Como é calculado

Lucro estimado = receita projetada − despesas projetadas. Não valida sinais; resultado negativo indica prejuízo projetado.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `receitaProjetada` | `decimal` | Receita projetada, em moeda. |
| `despesasProjetadas` | `decimal` | Despesas projetadas, em moeda. |

## Retorno

Lucro estimado, em moeda.

## Exemplo

```csharp
var lucro = Acoes.LucroEstimado(1000m, 800m); // 200
```

## Nome na biblioteca original

- `StocksBondsFormulas.CalcEstimatedEarnings` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
