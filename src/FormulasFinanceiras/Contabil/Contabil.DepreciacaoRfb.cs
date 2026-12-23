using System;
using System.Linq;
using FormulasFinanceiras.Internos;

namespace FormulasFinanceiras;

// Prazos de vida útil da Receita Federal (Anexo III da IN RFB 1.700/2017) e bens adquiridos usados.
public static partial class Contabil
{
    #region Prazos de vida útil da RFB

    /// <summary>Prazo de vida útil fiscal das instalações: 10 anos (taxa de 10% ao ano).</summary>
    /// <remarks>Fonte: IN RFB 1.700/2017, Anexo III, linha "INSTALAÇÕES", sem referência NCM.</remarks>
    public const int PrazoVidaUtilFiscalInstalacoes = 10;

    /// <summary>Prazo de vida útil fiscal das edificações: 25 anos (taxa de 4% ao ano).</summary>
    /// <remarks>
    /// Fonte: IN RFB 1.700/2017, Anexo III, linha "EDIFICAÇÕES", sem referência NCM. A quota começa na
    /// conclusão e no início da utilização, e o valor do terreno não se deprecia (RIR/2018, art. 318).
    /// </remarks>
    public const int PrazoVidaUtilFiscalEdificacoes = 25;

    /// <summary>Obtém o prazo de vida útil admissível de um bem pela sua classificação NCM, em anos.</summary>
    /// <remarks>
    /// <para>
    /// Fonte: IN RFB 1.700/2017, art. 124, § 1º ("O prazo de vida útil admissível é aquele estabelecido
    /// no Anexo III"), e RIR/2018 (Decreto 9.580/2018), art. 320, § 1º. A tabela embutida é o Anexo III
    /// publicado pela Receita, conferido em 29/10/2026; o anexo não mudou desde a retificação de
    /// 13/04/2017.
    /// </para>
    /// <para>
    /// O anexo lista posições de 4 dígitos, algumas subposições de 5 e 6 dígitos e o capítulo 57
    /// inteiro. A consulta usa o código mais específico do anexo que seja prefixo do NCM informado:
    /// <c>8471.30.12</c> cai em <c>8471</c>, e <c>5701.10.11</c> no capítulo 57. Os códigos são os da
    /// NCM da época do anexo; um NCM renumerado depois pode não estar na tabela.
    /// </para>
    /// <para>
    /// Fica a cargo de quem chama: instalações e edificações (<see cref="PrazoVidaUtilFiscalInstalacoes"/>
    /// e <see cref="PrazoVidaUtilFiscalEdificacoes"/>), as notas do anexo (fornos para vidro da posição
    /// 8417 em 3 anos; máquinas, equipamentos e instalações da indústria química em 5 anos) e o prazo
    /// diferente provado pelo contribuinte (art. 124, § 1º) ou por perícia do INT (§ 2º).
    /// </para>
    /// </remarks>
    /// <param name="ncm">Código NCM do bem, com ou sem pontos (de 4 a 8 dígitos).</param>
    /// <returns>Prazo de vida útil, em anos.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="ncm"/> é nulo.</exception>
    /// <exception cref="System.ArgumentException">
    /// <paramref name="ncm"/> não tem de 4 a 8 dígitos, não está no Anexo III, ou cai num código com mais de
    /// um prazo conforme a descrição do bem (3926.90: correias em 2 anos, artigos de laboratório em 5).
    /// </exception>
    /// <example>
    /// <code>
    /// var notebook = Contabil.PrazoVidaUtilFiscal("8471.30.12"); // 5
    /// var caminhao = Contabil.PrazoVidaUtilFiscal("8704"); // 4
    /// </code>
    /// </example>
    public static int PrazoVidaUtilFiscal(string ncm)
    {
        var digitos = DigitosDoNcm(ncm);
        for (var tamanho = digitos.Length; tamanho >= 2; tamanho--)
        {
            var prefixo = digitos[..tamanho];
            var linhas = AnexoIIIDepreciacao.Linhas.Where(l => l.Codigo == prefixo).ToArray();
            if (linhas.Length == 0)
                continue;
            if (linhas.Any(l => l.PrazoEmAnos != linhas[0].PrazoEmAnos))
                throw new ArgumentException(
                    $"O NCM '{ncm}' tem mais de um prazo no Anexo III da IN RFB 1.700/2017, conforme o bem: "
                    + string.Join("; ", linhas.Select(l => $"{l.Bens} ({l.PrazoEmAnos} anos)"))
                    + ". Informe o prazo do bem diretamente.", nameof(ncm));
            return linhas[0].PrazoEmAnos;
        }
        throw new ArgumentException(
            $"O NCM '{ncm}' não está no Anexo III da IN RFB 1.700/2017 com esse nível de detalhe. Informe o prazo do bem diretamente.",
            nameof(ncm));
    }

    /// <summary>Obtém a taxa anual de depreciação fiscal de um bem pela sua classificação NCM.</summary>
    /// <remarks>
    /// Taxa = 1 / <see cref="PrazoVidaUtilFiscal(string)"/>. A taxa sai do prazo, que é o que o art.
    /// 124, § 1º, da IN RFB 1.700/2017 fixa, e não da coluna de taxas do anexo: 3 anos dá 1/3 exato, e
    /// não os 33,3% impressos. A coluna impressa diverge do prazo em duas linhas: 8517 traz "0%", corrigido
    /// para 20% pela retificação do DOU de 13/04/2017, e 8905 traz "%" sem número desde a IN SRF 162/1998;
    /// aqui sai 5%, de 20 anos. Use o resultado como <c>taxaAnual</c> de <see cref="DepreciacaoFiscal"/>.
    /// </remarks>
    /// <param name="ncm">Código NCM do bem, com ou sem pontos (de 4 a 8 dígitos).</param>
    /// <returns>Taxa anual de depreciação, em fração (0,20 = 20% ao ano).</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="ncm"/> é nulo.</exception>
    /// <exception cref="System.ArgumentException">O NCM não tem prazo único no Anexo III (veja <see cref="PrazoVidaUtilFiscal(string)"/>).</exception>
    /// <example>
    /// <code>
    /// var taxa = Contabil.TaxaDepreciacaoFiscal("8704"); // 0,25
    /// </code>
    /// </example>
    public static decimal TaxaDepreciacaoFiscal(string ncm) => 1m / PrazoVidaUtilFiscal(ncm);

    private static string DigitosDoNcm(string ncm)
    {
        ArgumentNullException.ThrowIfNull(ncm);
        var digitos = string.Concat(ncm.Where(c => c != '.' && !char.IsWhiteSpace(c)));
        if (digitos.Length is < 4 or > 8 || !digitos.All(char.IsAsciiDigit))
            throw new ArgumentException($"O NCM '{ncm}' precisa ter de 4 a 8 dígitos, com ou sem pontos.", nameof(ncm));
        return digitos;
    }

    #endregion

    #region Bens adquiridos usados

    /// <summary>Calcula a vida útil fiscal de um bem adquirido usado, em anos.</summary>
    /// <remarks>
    /// Fonte: RIR/2018 (Decreto 9.580/2018), art. 322: a taxa "será fixada tendo em vista o maior dos
    /// seguintes prazos: I - a metade da vida útil admissível para o bem adquirido novo; ou II - o restante
    /// da vida útil, considerada esta em relação à primeira instalação para utilização do bem".
    /// Fórmula: <c>máx(vidaUtilBemNovo / 2, vidaUtilBemNovo − tempoDeUso)</c>. A taxa anual é
    /// <see cref="TaxaDepreciacaoAnual(decimal)"/> do resultado.
    /// </remarks>
    /// <param name="vidaUtilBemNovo">Vida útil admissível do bem novo, em anos (por exemplo, <see cref="PrazoVidaUtilFiscal(string)"/>).</param>
    /// <param name="tempoDeUso">Tempo desde a primeira instalação para utilização do bem, em anos.</param>
    /// <returns>Vida útil do bem usado, em anos.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">
    /// <paramref name="vidaUtilBemNovo"/> é menor ou igual a zero, ou <paramref name="tempoDeUso"/> é negativo.
    /// </exception>
    /// <example>
    /// <code>
    /// var restante = Contabil.VidaUtilBemUsado(10m, 3m); // 7
    /// var metade = Contabil.VidaUtilBemUsado(10m, 8m); // 5
    /// </code>
    /// </example>
    public static decimal VidaUtilBemUsado(decimal vidaUtilBemNovo, decimal tempoDeUso)
    {
        Validar.MaiorQueZero(vidaUtilBemNovo);
        Validar.NaoNegativo(tempoDeUso);
        return Math.Max(vidaUtilBemNovo / 2, vidaUtilBemNovo - tempoDeUso);
    }

    #endregion
}
