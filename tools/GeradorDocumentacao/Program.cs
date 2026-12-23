using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FormulasFinanceiras;

// Assunto (pasta) de cada tipo público, na ordem do índice.
(string Pasta, string Titulo, Type[] Tipos)[] assuntos =
[
    ("matematica-financeira", "Matemática financeira", [typeof(MatematicaFinanceira)]),
    ("bancario", "Bancário", [typeof(Bancario), typeof(LinhaAmortizacao), typeof(PoliticaArredondamento)]),
    ("contabil", "Contábil", [typeof(Contabil)]),
    ("indicadores-financeiros", "Indicadores financeiros", [typeof(IndicadoresFinanceiros)]),
    ("analise-investimentos", "Análise de investimentos", [typeof(AnaliseInvestimentos)]),
    ("acoes", "Ações", [typeof(Acoes)]),
    ("renda-fixa", "Renda fixa", [typeof(RendaFixa), typeof(ComparacaoCDBLCI), typeof(TributacaoResgate)]),
    ("mercado-financeiro", "Mercado financeiro", [typeof(MercadoFinanceiro)]),
    ("calendario-anbima", "Calendário ANBIMA", [typeof(CalendarioAnbima), typeof(BaseDias)]),
];

var biblioteca = typeof(MatematicaFinanceira).Assembly;

var semAssunto = biblioteca.GetExportedTypes()
    .Where(t => t.Namespace == "FormulasFinanceiras" && !assuntos.Any(a => a.Tipos.Contains(t)))
    .ToList();
if (semAssunto.Count > 0)
    throw new InvalidOperationException("Tipos sem pasta de documentação: " + string.Join(", ", semAssunto.Select(t => t.Name)));

var xml = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "FormulasFinanceiras.xml"))
    .Descendants("member")
    .ToDictionary(m => (string)m.Attribute("name")!);

// "Bancario.ParcelaPrice" -> nomes antigos em inglês que apontam para ele.
var antigos = biblioteca.GetExportedTypes()
    .Where(t => t.Namespace == "FormulasFinanceiras.Compatibilidade")
    .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
    .Select(m => (Metodo: m, Uso: Regex.Match(m.GetCustomAttribute<ObsoleteAttribute>()?.Message ?? "", @"^Use (\w+\.\w+)")))
    .Where(p => p.Uso.Success)
    .ToLookup(p => p.Uso.Groups[1].Value, p => $"{p.Metodo.DeclaringType!.Name}.{p.Metodo.Name}");

var raiz = Path.Combine(RaizDoRepositorio(), "docs", "formulas");
if (Directory.Exists(raiz))
    Directory.Delete(raiz, recursive: true);

var indiceGeral = new StringBuilder(Aviso() + "# Fórmulas\n\n| Assunto | Fórmulas |\n|---|---|\n");
var tocGeral = new StringBuilder("- name: Índice\n  href: README.md\n");
var total = 0;

foreach (var (pasta, titulo, tipos) in assuntos)
{
    var destino = Path.Combine(raiz, pasta);
    Directory.CreateDirectory(destino);

    var indice = new StringBuilder(Aviso() + $"# {titulo}\n\n");
    foreach (var tipo in tipos.Where(t => xml.ContainsKey("T:" + t.FullName)))
    {
        var doc = xml["T:" + tipo.FullName];
        indice.Append($"## `{tipo.Name}`\n\n{Markdown(doc.Element("summary"))}\n\n");
        if (doc.Element("remarks") is { } obs)
            indice.Append($"{Markdown(obs)}\n\n");
    }

    var constantes = tipos.Where(t => !t.IsEnum)
        .SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static))
        .Where(f => f.IsLiteral)
        .ToList();
    if (constantes.Count > 0)
    {
        indice.Append("## Constantes\n\n| Nome | Valor | Descrição |\n|---|---|---|\n");
        foreach (var c in constantes)
        {
            var doc = xml.GetValueOrDefault($"F:{c.DeclaringType!.FullName}.{c.Name}");
            var texto = Celula(Markdown(doc?.Element("summary")) + " " + Markdown(doc?.Element("remarks")));
            indice.Append(FormattableString.Invariant($"| `{c.Name}` | `{c.GetRawConstantValue()}` | {texto} |\n"));
        }
        indice.Append('\n');
    }

    var grupos = tipos.Where(t => t.IsClass)
        .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        .Where(m => !m.IsSpecialName)
        .GroupBy(m => (Tipo: m.DeclaringType!, m.Name))
        .OrderBy(g => g.Key.Name, StringComparer.Ordinal)
        .ToList();

    var toc = new StringBuilder("- name: Índice\n  href: README.md\n");
    indice.Append("## Fórmulas\n\n| Fórmula | O que calcula |\n|---|---|\n");
    foreach (var grupo in grupos)
    {
        var (tipo, nome) = grupo.Key;
        var arquivo = Kebab(nome) + ".md";
        var sobrecargas = grupo.OrderBy(m => m.GetParameters().Length).ThenBy(Assinatura, StringComparer.Ordinal).ToList();
        var docs = sobrecargas.Select(m => (Metodo: m, Doc: xml.GetValueOrDefault(Id(m)))).ToList();
        var resumo = Markdown(docs.Select(d => d.Doc?.Element("summary")).FirstOrDefault(e => e is not null));

        var pagina = new StringBuilder(Aviso() + $"# {nome}\n\n`{tipo.Name}.{nome}` · [{titulo}](README.md)\n\n{resumo}\n");
        foreach (var (metodo, doc) in docs)
            Escrever(pagina, metodo, doc, docs.Count > 1, resumo);
        var nomesAntigos = antigos[$"{tipo.Name}.{nome}"].Order(StringComparer.Ordinal).ToList();
        if (nomesAntigos.Count > 0)
            pagina.Append("\n## Nome na biblioteca original\n\n" +
                string.Concat(nomesAntigos.Select(n => $"- `{n}` (obsoleto, em `FormulasFinanceiras.Compatibilidade`)\n")));

        Gravar(Path.Combine(destino, arquivo), pagina.ToString());
        indice.Append($"| [{nome}]({arquivo}) | {Celula(resumo)} |\n");
        toc.Append($"- name: {nome}\n  href: {arquivo}\n");
        total++;
    }

    Gravar(Path.Combine(destino, "README.md"), indice.ToString());
    Gravar(Path.Combine(destino, "toc.yml"), toc.ToString());
    indiceGeral.Append($"| [{titulo}]({pasta}/README.md) | {grupos.Count} |\n");
    tocGeral.Append($"- name: {titulo}\n  href: {pasta}/toc.yml\n");
}

Gravar(Path.Combine(raiz, "README.md"), indiceGeral.ToString());
Gravar(Path.Combine(raiz, "toc.yml"), tocGeral.ToString());
Console.WriteLine($"{total} fórmulas em {raiz}");

void Escrever(StringBuilder pagina, MethodInfo metodo, XElement? doc, bool sobrecarga, string resumoDaPagina)
{
    if (doc is null)
        throw new InvalidOperationException("Sem XML doc: " + Id(metodo));

    var secao = sobrecarga ? "###" : "##";
    if (sobrecarga)
    {
        pagina.Append($"\n## {metodo.Name}({string.Join(", ", metodo.GetParameters().Select(p => p.Name))})\n");
        var resumo = Markdown(doc.Element("summary"));
        if (resumo != resumoDaPagina)
            pagina.Append($"\n{resumo}\n");
    }

    pagina.Append($"\n```csharp\n{Assinatura(metodo)}\n```\n");

    if (doc.Element("remarks") is { } obs)
        pagina.Append($"\n{secao} Como é calculado\n\n{Markdown(obs)}\n");

    var parametros = metodo.GetParameters();
    if (parametros.Length > 0)
    {
        pagina.Append($"\n{secao} Parâmetros\n\n| Nome | Tipo | Descrição |\n|---|---|---|\n");
        foreach (var p in parametros)
        {
            var texto = Celula(Markdown(doc.Elements("param").FirstOrDefault(e => (string?)e.Attribute("name") == p.Name)));
            pagina.Append($"| `{p.Name}` | `{Nome(p.ParameterType)}` | {texto} |\n");
        }
    }

    if (doc.Element("returns") is { } retorno)
        pagina.Append($"\n{secao} Retorno\n\n{Markdown(retorno)}\n");

    if (doc.Element("example")?.Element("code") is { } codigo)
        pagina.Append($"\n{secao} Exemplo\n\n```csharp\n{SemRecuo(codigo.Value)}\n```\n");

    var erros = doc.Elements("exception").ToList();
    if (erros.Count > 0)
    {
        pagina.Append($"\n{secao} Erros\n\n| Exceção | Quando |\n|---|---|\n");
        foreach (var erro in erros)
            pagina.Append($"| `{Curto((string)erro.Attribute("cref")!)}` | {Celula(Markdown(erro))} |\n");
    }
}

static string Aviso() => "<!-- Gerado por tools/GeradorDocumentacao a partir da XML doc. Não edite à mão. -->\n";

static void Gravar(string caminho, string texto) => File.WriteAllText(caminho, texto, new UTF8Encoding(false));

static string RaizDoRepositorio()
{
    var pasta = new DirectoryInfo(Directory.GetCurrentDirectory());
    while (pasta is not null && !File.Exists(Path.Combine(pasta.FullName, "FormulasFinanceiras.slnx")))
        pasta = pasta.Parent;
    return pasta?.FullName ?? throw new InvalidOperationException("Rode dentro do repositório.");
}

static string Markdown(XElement? elemento)
{
    if (elemento is null)
        return "";
    var texto = new StringBuilder();
    Percorrer(elemento, texto);
    // Junta as linhas de cada parágrafo, mantendo parágrafos e itens de lista.
    var paragrafos = Regex.Split(texto.ToString().Replace("\r", ""), @"\n[ \t]*\n")
        .Select(p => Regex.Replace(Regex.Replace(p, @"\s*\n\s*(?!- )", " "), @"\n\s*(?=- )", "\n").Trim())
        .Where(p => p.Length > 0);
    return string.Join("\n\n", paragrafos);
}

static void Percorrer(XElement elemento, StringBuilder texto)
{
    foreach (var no in elemento.Nodes())
    {
        if (no is XText t)
        {
            texto.Append(Escapar(t.Value));
            continue;
        }
        if (no is not XElement e)
            continue;
        switch (e.Name.LocalName)
        {
            case "c":
                texto.Append('`').Append(e.Value).Append('`');
                break;
            case "code":
                texto.Append("\n\n`").Append(e.Value.Trim()).Append("`\n\n");
                break;
            case "paramref":
                texto.Append('`').Append((string)e.Attribute("name")!).Append('`');
                break;
            case "see" or "seealso":
                texto.Append('`').Append((string?)e.Attribute("langword") ?? Curto((string)e.Attribute("cref")!)).Append('`');
                break;
            case "para":
                texto.Append("\n\n");
                Percorrer(e, texto);
                texto.Append("\n\n");
                break;
            case "item":
                texto.Append("\n- ");
                Percorrer(e, texto);
                break;
            case "b":
                texto.Append("**");
                Percorrer(e, texto);
                texto.Append("**");
                break;
            default:
                Percorrer(e, texto);
                break;
        }
    }
}

static string Escapar(string s) => s.Replace("&", "&amp;").Replace("<", "&lt;").Replace("*", "\\*");

static string Celula(string s) => s.Trim().Replace("\n", " ").Replace("|", "\\|");

// "M:FormulasFinanceiras.Bancario.ParcelaPrice(System.Decimal)" -> "Bancario.ParcelaPrice"
static string Curto(string cref)
{
    var nome = cref[(cref.IndexOf(':') + 1)..].Split('(')[0];
    var partes = nome.Split('.');
    return cref.StartsWith("T:", StringComparison.Ordinal) || partes.Length < 2 ? partes[^1] : $"{partes[^2]}.{partes[^1]}";
}

static string Id(MethodInfo m)
{
    var parametros = m.GetParameters();
    var lista = parametros.Length == 0 ? "" : $"({string.Join(",", parametros.Select(p => IdTipo(p.ParameterType)))})";
    return $"M:{m.DeclaringType!.FullName}.{m.Name}{lista}";
}

static string IdTipo(Type t)
{
    if (t.IsByRef)
        return IdTipo(t.GetElementType()!) + "@";
    if (t.IsArray)
        return IdTipo(t.GetElementType()!) + "[]";
    if (t.IsGenericType)
        return $"{t.Namespace}.{t.Name.Split('`')[0]}{{{string.Join(",", t.GetGenericArguments().Select(IdTipo))}}}";
    return t.FullName!.Replace('+', '.');
}

static string Nome(Type t)
{
    if (Nullable.GetUnderlyingType(t) is { } interno)
        return Nome(interno) + "?";
    if (t.IsArray)
        return Nome(t.GetElementType()!) + "[]";
    if (t.IsGenericType)
        return $"{t.Name.Split('`')[0]}<{string.Join(", ", t.GetGenericArguments().Select(Nome))}>";
    return Type.GetTypeCode(t) switch
    {
        TypeCode.Decimal => "decimal",
        TypeCode.Int32 when !t.IsEnum => "int",
        TypeCode.Boolean => "bool",
        TypeCode.Double => "double",
        TypeCode.String => "string",
        _ => t.Name,
    };
}

static string Assinatura(MethodInfo m) =>
    $"public static {Nome(m.ReturnType)} {m.Name}({string.Join(", ", m.GetParameters().Select(p => $"{Nome(p.ParameterType)} {p.Name}{Padrao(p)}"))})";

static string Padrao(ParameterInfo p)
{
    if (!p.HasDefaultValue)
        return "";
    return p.DefaultValue switch
    {
        null => Nullable.GetUnderlyingType(p.ParameterType) is null && p.ParameterType.IsValueType ? " = default" : " = null",
        bool b => b ? " = true" : " = false",
        var v when p.ParameterType.IsEnum => $" = {p.ParameterType.Name}.{Enum.ToObject(p.ParameterType, v)}",
        var v => FormattableString.Invariant($" = {v}{(v is decimal ? "m" : "")}"),
    };
}

static string SemRecuo(string codigo)
{
    var linhas = codigo.Replace("\r", "").Trim('\n').TrimEnd().Split('\n');
    var recuo = linhas.Where(l => l.Trim().Length > 0).Min(l => l.Length - l.TrimStart().Length);
    return string.Join("\n", linhas.Select(l => l.Length >= recuo ? l[recuo..] : ""));
}

// TaxaNominalParaEfetiva -> taxa-nominal-para-efetiva; TabelaSAC -> tabela-sac.
static string Kebab(string nome) =>
    Regex.Replace(nome, "(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", "-").ToLowerInvariant();
