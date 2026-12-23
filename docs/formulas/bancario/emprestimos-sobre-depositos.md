<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# EmprestimosSobreDepositos

`Bancario.EmprestimosSobreDepositos` · [Bancário](README.md)

Calcula o índice de empréstimos sobre depósitos (loan-to-deposit) de uma instituição.

```csharp
public static decimal EmprestimosSobreDepositos(decimal emprestimos, decimal depositos)
```

## Como é calculado

Índice = Empréstimos / Depósitos.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `emprestimos` | `decimal` | Saldo da carteira de empréstimos, em moeda. |
| `depositos` | `decimal` | Saldo de depósitos, em moeda; não pode ser zero. |

## Retorno

O índice, em fração (0,8 = 80%).

## Exemplo

```csharp
decimal indice = Bancario.EmprestimosSobreDepositos(800m, 1000m); // 0,8
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `depositos` é zero. |

## Nome na biblioteca original

- `BankingFormulas.CalcLoanToDepositRatio` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)
