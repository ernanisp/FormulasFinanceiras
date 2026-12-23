<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# IOFRegressivo

`RendaFixa.IOFRegressivo` · [Renda fixa](README.md)

Calcula o IOF regressivo de um resgate de renda fixa com menos de 30 dias.

```csharp
public static decimal IOFRegressivo(decimal valorAplicado, decimal valorResgate, int diasCorridos)
```

## Como é calculado

Fórmula: `IOF = mín(1% × diasCorridos × valorResgate, limite(diasCorridos) × rendimento)`, com `rendimento = valorResgate − valorAplicado`. Fonte: Decreto 6.306/2007, art. 32, caput ("um por cento ao dia sobre o valor do resgate [...], limitado ao rendimento da operação, em função do prazo, conforme tabela constante do Anexo"). Sem rendimento, ou a partir do 30º dia, não há imposto; sem rendimento, o resgate no mesmo dia (0 dia) é aceito e devolve zero. Sem arredondamento: o decreto não fixa casas decimais.

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `valorAplicado` | `decimal` | Valor aplicado, em moeda; não pode ser negativo. |
| `valorResgate` | `decimal` | Valor do resgate, em moeda; não pode ser negativo. |
| `diasCorridos` | `int` | Prazo da aplicação, em dias corridos; precisa ser pelo menos 1 quando há rendimento (0 é aceito sem rendimento). |

## Retorno

O IOF devido, em moeda.

## Exemplo

```csharp
var iof = RendaFixa.IOFRegressivo(10000m, 11000m, 10);
// iof = 660 (66% do rendimento de 1.000)
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentOutOfRangeException` | `valorAplicado` ou `valorResgate` é negativo, `diasCorridos` é negativo, ou é menor que 1 com rendimento. |
