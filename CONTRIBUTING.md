# Como contribuir

Obrigado pelo interesse. Abra uma [issue](https://github.com/ernanisp/FormulasFinanceiras/issues) antes de mudanças grandes.

## Ambiente

Requer o .NET SDK 10.

```bash
dotnet build FormulasFinanceiras.slnx -c Release
dotnet test --project tests/FormulasFinanceiras.Testes/FormulasFinanceiras.Testes.csproj -c Release
```

## Pastas

| Pasta | Conteúdo |
|---|---|
| `src/` | A biblioteca |
| `tests/` | Os testes |
| `tools/` | Geradores e benchmarks; não entram no pacote |
| `docs/` | Documentação |

## Regras

- Siga as [convenções](docs/convencoes.md).
- Nenhuma alíquota, prazo ou teto sem a norma citada no `<remarks>`.
- Mudança de resultado numérico entra com um teste que falhava antes e a fonte do valor correto.
- Não regrave o golden master para fazer um teste passar.
- Commits em [Conventional Commits](https://www.conventionalcommits.org/pt-br/), em português.

## Documentação das fórmulas

As páginas de `docs/formulas/` são geradas dos comentários XML do código. Não as edite à mão: mude o
comentário e rode o comando abaixo. O CI falha se as páginas estiverem desatualizadas.

```bash
dotnet run --project tools/GeradorDocumentacao -c Release
```
