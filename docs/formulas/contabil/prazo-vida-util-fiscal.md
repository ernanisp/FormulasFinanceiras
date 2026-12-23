<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->
# PrazoVidaUtilFiscal

`Contabil.PrazoVidaUtilFiscal` · [Contábil](README.md)

Obtém o prazo de vida útil admissível de um bem pela sua classificação NCM, em anos.

```csharp
public static int PrazoVidaUtilFiscal(string ncm)
```

## Como é calculado

Fonte: IN RFB 1.700/2017, art. 124, § 1º ("O prazo de vida útil admissível é aquele estabelecido no Anexo III"), e RIR/2018 (Decreto 9.580/2018), art. 320, § 1º. A tabela embutida é o Anexo III publicado pela Receita, conferido em 29/10/2026; o anexo não mudou desde a retificação de 13/04/2017.

O anexo lista posições de 4 dígitos, algumas subposições de 5 e 6 dígitos e o capítulo 57 inteiro. A consulta usa o código mais específico do anexo que seja prefixo do NCM informado: `8471.30.12` cai em `8471`, e `5701.10.11` no capítulo 57. Os códigos são os da NCM da época do anexo; um NCM renumerado depois pode não estar na tabela.

Fica a cargo de quem chama: instalações e edificações (`Contabil.PrazoVidaUtilFiscalInstalacoes` e `Contabil.PrazoVidaUtilFiscalEdificacoes`), as notas do anexo (fornos para vidro da posição 8417 em 3 anos; máquinas, equipamentos e instalações da indústria química em 5 anos) e o prazo diferente provado pelo contribuinte (art. 124, § 1º) ou por perícia do INT (§ 2º).

## Parâmetros

| Nome | Tipo | Descrição |
|---|---|---|
| `ncm` | `string` | Código NCM do bem, com ou sem pontos (de 4 a 8 dígitos). |

## Retorno

Prazo de vida útil, em anos.

## Exemplo

```csharp
var notebook = Contabil.PrazoVidaUtilFiscal("8471.30.12"); // 5
var caminhao = Contabil.PrazoVidaUtilFiscal("8704"); // 4
```

## Erros

| Exceção | Quando |
|---|---|
| `ArgumentNullException` | `ncm` é nulo. |
| `ArgumentException` | `ncm` não tem de 4 a 8 dígitos, não está no Anexo III, ou cai num código com mais de um prazo conforme a descrição do bem (3926.90: correias em 2 anos, artigos de laboratório em 5). |
