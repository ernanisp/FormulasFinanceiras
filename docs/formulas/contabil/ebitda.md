<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# EBITDA

`Contabil.EBITDA` · [Contábil](README.md)

Calcula o EBITDA (lucro antes de juros, impostos, depreciação e amortização).

```csharp
public static decimal EBITDA(decimal ebit, decimal depreciacao, decimal amortizacao)
```

## Como é calculado

EBITDA = EBIT + depreciação + amortização. Até 31/12/2026, a Res. CVM 156/2022, art. 3º, I, define o LAJIDA divulgado pelas companhias abertas como "resultado líquido do período, acrescido dos tributos sobre o lucro, das despesas financeiras líquidas das receitas financeiras e das depreciações, amortizações e exaustões", sem excluir itens não recorrentes. Dá o mesmo valor quando o EBIT é o LAJIR do art. 3º, II, e a exaustão vai junto da depreciação. Ajustes só no valor "ajustado" (arts. 4º e 5º).

A Res. CVM 237/2025 revoga a 156 em 01/01/2027, para exercícios iniciados a partir dessa data, e torna obrigatório o CPC 51 (IFRS 18). Daí em diante nenhuma norma da CVM fixa a fórmula. O CPC 51, item 118(b), trata o "lucro ou prejuízo operacional antes de depreciação, amortização e reduções ao valor recuperável" como subtotal que não é medida de desempenho definida pela administração; ele parte do lucro operacional do CPC 51 (item 70) e soma também as reduções ao valor recuperável, então pode diferir desta função. Um EBITDA calculado de outro jeito e usado em comunicados públicos é medida de desempenho definida pela administração, divulgada numa única nota explicativa (itens 117, 119 e 122). A Res. CVM 80/2022, formulário de referência, item 2.5, continua pedindo o valor do Lajida divulgado, a conciliação com as demonstrações auditadas e o motivo de usá-lo.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ebit` | `decimal` | EBIT, em moeda. |
| `depreciacao` | `decimal` | Depreciação do período, em moeda; inclua a exaustão, se houver. |
| `amortizacao` | `decimal` | Amortização do período, em moeda. |

## Retorno

EBITDA, em moeda.

## Exemplo

```csharp
var ebitda = Contabil.EBITDA(200m, 50m, 10m); // 260
```

## Nome na biblioteca original

- `FinancialFormulas.CalcEbitda` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
