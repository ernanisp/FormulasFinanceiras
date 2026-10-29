#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using FormulasFinanceiras;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Xunit;

namespace UnitTest_FinancialFormulas.Documentacao
{
    // Executa os blocos <example><code> da XML doc e confere cada linha "var x = ...; // valor".
    // Assim um exemplo desatualizado ou com número errado quebra o build, em vez de enganar quem lê.
    // Valores aceitos no comentário: número com vírgula decimal (opcionalmente com ≈), null, true,
    // false e data ISO. Comentários explicativos e valores fora desses formatos não são conferidos.
    public class ExemplosDaDocumentacaoTests
    {
        private static readonly Regex Atribuicao = new(
            @"^\s*(?:var|decimal\??|int|bool|DateOnly)\s+(?<nome>\w+)\s*=\s*.+;\s*//\s*(?:\k<nome>\s*=\s*)?(?<valor>.+?)\s*$",
            RegexOptions.Compiled);

        // Os blocos usam System.Linq e DateOnly, que o ScriptOptions.Default não referencia no .NET moderno.
        private static readonly ScriptOptions Opcoes = ScriptOptions.Default
            .WithReferences(AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .Append(typeof(MatematicaFinanceira).Assembly)
                .Distinct())
            .AddImports("System", "System.Linq", "FormulasFinanceiras");

        private static IEnumerable<(string Membro, string Codigo)> Blocos()
        {
            var xml = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "FormulasFinanceiras.xml"));
            foreach (var membro in xml.Descendants("member"))
            {
                var nome = (string)membro.Attribute("name")!;
                if (nome.Contains(".Compatibilidade.", StringComparison.Ordinal))
                    continue;
                foreach (var codigo in membro.Descendants("example").Descendants("code"))
                    yield return (nome, codigo.Value);
            }
        }

        private static bool TentaLerValor(string texto, out object? valor, out bool aproximado)
        {
            aproximado = texto.StartsWith('≈');
            texto = texto.TrimStart('≈', ' ');
            // Descarta explicações depois do valor, como "(sábado)" ou "(segunda a sexta)".
            texto = Regex.Replace(texto, @"\s*\(.*\)\s*$", "").Trim();
            valor = null;
            if (texto == "null") return true;
            if (bool.TryParse(texto, out var b)) { valor = b; return true; }
            if (DateOnly.TryParseExact(texto, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)) { valor = d; return true; }
            if (Regex.IsMatch(texto, @"^[−-]?\d+(,\d+)?$")
                && decimal.TryParse(texto.Replace('−', '-').Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var n))
            {
                valor = n;
                return true;
            }
            return false;
        }

        [Fact]
        public async Task OsValoresDosExemplosBatemComOCodigo()
        {
            var conferidos = 0;
            var falhas = new List<string>();
            foreach (var (membro, codigo) in Blocos())
            {
                var linhas = codigo.Split('\n').Select(l => l.TrimEnd('\r')).ToList();
                ScriptState<object> estado;
                try
                {
                    estado = await CSharpScript.RunAsync(codigo, Opcoes, cancellationToken: TestContext.Current.CancellationToken);
                }
                catch (CompilationErrorException e)
                {
                    falhas.Add($"{membro}: o exemplo não compila ({e.Diagnostics.First()})");
                    continue;
                }

                foreach (var linha in linhas)
                {
                    var m = Atribuicao.Match(linha);
                    if (!m.Success || !TentaLerValor(m.Groups["valor"].Value, out var esperado, out var aproximado))
                        continue;
                    var obtido = estado.GetVariable(m.Groups["nome"].Value)?.Value;
                    conferidos++;
                    if (!Confere(esperado, obtido, aproximado))
                        falhas.Add($"{membro}: {m.Groups["nome"].Value} esperado {esperado ?? "null"}, obtido {obtido ?? "null"}");
                }
            }

            Assert.True(falhas.Count == 0, string.Join(Environment.NewLine, falhas));
            Assert.True(conferidos >= 100, $"Só {conferidos} valores de exemplo foram conferidos; o extrator parou de achar os exemplos.");
        }

        private static bool Confere(object? esperado, object? obtido, bool aproximado)
        {
            if (esperado is null || obtido is null) return esperado is null && obtido is null;
            if (esperado is decimal e && obtido is decimal o)
            {
                // Os exemplos arredondam na escrita: "0,10" vale 0,1 e "≈ 1,9167" vale até a 4ª casa.
                var tolerancia = aproximado ? 0.0001m : 1e-9m;
                return Math.Abs(e - o) <= tolerancia;
            }
            if (esperado is decimal ed && obtido is int oi) return ed == oi;
            return esperado.Equals(obtido);
        }
    }
}
