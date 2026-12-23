using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using UnitTest_FinancialFormulas.Caracterizacao;

namespace GeradorCaracterizacao
{
    // Percorre todos os métodos "public static decimal" do pacote FinancialFormulas 1.3.1 e grava,
    // para cada um, o resultado (ou o tipo da exceção) de um conjunto determinístico de entradas:
    // um caso típico + uma variação por parâmetro para cada valor de borda do seu grupo.
    internal static class Program
    {
        private const string Origem = "NuGet FinancialFormulas 1.3.1 (srbrettle)";

        // Fora do golden master por decisão da Fase 1 (analise.md §8.5): removido na Fase 3.
        private static readonly HashSet<string> Excluidos = new HashSet<string> { "CalcInventoryConversionRatio" };

        private static readonly decimal[] ValoresTipicos = { 1000m, 400m, 250m, 120m, 60m, 30m };
        private static readonly decimal[] ValoresBorda = { 0m, 1m, 250000.55m, 1000000000m, -500m };

        private static readonly decimal[] TaxasTipicas = { 0.04m, 0.03m, 0.02m };
        private static readonly decimal[] TaxasBorda = { 0m, 0.01m, 0.12m, -0.02m, -1.5m };

        private static readonly decimal PrazoTipico = 10m;
        private static readonly decimal[] PrazosBorda = { 0m, 1m, 0.5m, 360m, -10m };

        private static readonly decimal BetaTipico = 1.2m;
        private static readonly decimal[] BetasBorda = { 0m, 0.5m, 2m, -0.5m };

        private static readonly decimal[][] FluxosDeCaixa =
        {
            new[] { 35000m, 55000m, 45000m, 20000m, 5000m },
            new decimal[0],
            Enumerable.Repeat(1000m, 360).ToArray(),
            new[] { -100m, 50m, 80m },
            new[] { 0m, 0m, 0m },
        };

        private static readonly decimal[][] Retornos =
        {
            new[] { 0.11m, 0.09m, 0.08m, 0.07m, 0.05m },
            new decimal[0],
            new[] { 0.1m },
            new[] { -0.5m, 0.2m },
            new[] { -1.2m, 0.1m },
            new[] { 0m, 0m },
        };

        private static readonly (decimal, decimal)[][] Pares =
        {
            new[] { (0.06m, 0.25m), (0.05m, 0.25m), (0.02m, 0.5m) },
            new (decimal, decimal)[0],
            new[] { (0.06m, 2m), (0.05m, 2m), (0.02m, 4m) },
            new[] { (0.1m, 1m) },
        };

        private static int Main(string[] args)
        {
            var destino = args.Length > 0 ? args[0] : Path.Combine("..", "..", "tests", "FormulasFinanceiras.Testes", "Caracterizacao");
            Directory.CreateDirectory(destino);

            var assembly = typeof(srbrettle.FinancialFormulas.BankingFormulas).Assembly;
            var opcoes = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            };

            int totalMetodos = 0, totalCasos = 0;
            foreach (var tipo in assembly.GetExportedTypes().OrderBy(t => t.FullName, StringComparer.Ordinal))
            {
                var arquivo = new ArquivoCaracterizacao { Origem = Origem, Classe = tipo.FullName };
                var metodos = tipo.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                    .Where(m => m.ReturnType == typeof(decimal) && !Excluidos.Contains(m.Name))
                    .OrderBy(m => m.Name, StringComparer.Ordinal)
                    .ThenBy(m => Assinatura(m), StringComparer.Ordinal);

                foreach (var metodo in metodos)
                {
                    var registro = new MetodoCaracterizado
                    {
                        Nome = metodo.Name,
                        Parametros = metodo.GetParameters().Select(p => Argumentos.NomeDoTipo(p.ParameterType)).ToList(),
                        ViaDouble = UsaDouble(metodo, new HashSet<MethodBase>()),
                    };
                    foreach (var entrada in Entradas(metodo))
                        registro.Casos.Add(Executar(metodo, registro.Parametros, entrada));

                    arquivo.Metodos.Add(registro);
                    totalMetodos++;
                    totalCasos += registro.Casos.Count;
                }

                if (arquivo.Metodos.Count == 0) continue;
                var caminho = Path.Combine(destino, tipo.Name + ".json");
                File.WriteAllText(caminho, JsonSerializer.Serialize(arquivo, opcoes) + "\n");
                Console.WriteLine($"{caminho}: {arquivo.Metodos.Count} métodos, {arquivo.Metodos.Sum(m => m.Casos.Count)} casos");
            }

            Console.WriteLine($"Total: {totalMetodos} métodos, {totalCasos} casos");
            return 0;
        }

        private static string Assinatura(MethodInfo m) =>
            string.Join(",", m.GetParameters().Select(p => Argumentos.NomeDoTipo(p.ParameterType)));

        private static CasoCaracterizado Executar(MethodInfo metodo, List<string> tipos, List<JsonNode> entrada)
        {
            var caso = new CasoCaracterizado { Argumentos = entrada };
            var argumentos = entrada.Select((no, i) => Argumentos.Materializar(tipos[i], no)).ToArray();
            try
            {
                caso.Resultado = Argumentos.Texto((decimal)metodo.Invoke(null, argumentos));
            }
            catch (TargetInvocationException e)
            {
                caso.Excecao = e.InnerException.GetType().FullName;
            }
            return caso;
        }

        // Caso típico + uma variação por parâmetro para cada valor de borda do grupo do parâmetro.
        private static IEnumerable<List<JsonNode>> Entradas(MethodInfo metodo)
        {
            var parametros = metodo.GetParameters();
            var grupos = new List<(JsonNode tipico, JsonNode[] bordas)>();
            int iValor = 0, iTaxa = 0;
            foreach (var p in parametros)
            {
                if (p.ParameterType == typeof(decimal))
                {
                    switch (Grupo(p.Name))
                    {
                        case "taxa":
                            grupos.Add((No(TaxasTipicas[iTaxa++ % TaxasTipicas.Length]), TaxasBorda.Select(No).ToArray()));
                            break;
                        case "prazo":
                            grupos.Add((No(PrazoTipico), PrazosBorda.Select(No).ToArray()));
                            break;
                        case "beta":
                            grupos.Add((No(BetaTipico), BetasBorda.Select(No).ToArray()));
                            break;
                        default:
                            grupos.Add((No(ValoresTipicos[iValor++ % ValoresTipicos.Length]), ValoresBorda.Select(No).ToArray()));
                            break;
                    }
                }
                else if (Argumentos.NomeDoTipo(p.ParameterType) == Argumentos.TipoPares)
                {
                    var todos = Pares.Select(NoPares).ToArray();
                    grupos.Add((todos[0], todos.Skip(1).ToArray()));
                }
                else if (p.ParameterType == typeof(System.Collections.ICollection))
                {
                    var fonte = p.Name == "cashFlows" ? FluxosDeCaixa : Retornos;
                    var todos = fonte.Select(NoColecao).ToArray();
                    grupos.Add((todos[0], todos.Skip(1).ToArray()));
                }
                else
                {
                    throw new NotSupportedException($"{metodo.Name}: parâmetro {p.Name} do tipo {p.ParameterType}");
                }
            }

            var tipica = grupos.Select(g => g.tipico).ToList();
            yield return Clonar(tipica);
            for (int i = 0; i < grupos.Count; i++)
            {
                foreach (var borda in grupos[i].bordas)
                {
                    if (JsonNode.DeepEquals(borda, grupos[i].tipico)) continue;
                    var variacao = Clonar(tipica);
                    variacao[i] = borda.DeepClone();
                    yield return variacao;
                }
            }
        }

        private static string Grupo(string nome)
        {
            var n = nome.ToLowerInvariant();
            string[] prazos =
            {
                "numberofperiods", "time", "numberofpayments", "timetomaturity", "yearstomaturity",
                "daystomaturity", "numberoftimescompounded", "usefullifeofasset",
            };
            if (prazos.Contains(n)) return "prazo";
            if (n == "beta") return "beta";
            if (n.Contains("returnsandallowances")) return "valor";
            if (n.Contains("turnover")) return "valor";
            if (n.Contains("rate") || n.Contains("yield") || n.Contains("return") || n == "equityratio") return "taxa";
            return "valor";
        }

        private static JsonNode No(decimal d) => JsonValue.Create(Argumentos.Texto(d));

        private static JsonNode NoColecao(decimal[] valores) => new JsonArray(valores.Select(No).ToArray());

        private static JsonNode NoPares((decimal, decimal)[] pares) =>
            new JsonArray(pares.Select(p => (JsonNode)new JsonArray(No(p.Item1), No(p.Item2))).ToArray());

        private static List<JsonNode> Clonar(List<JsonNode> nos) => nos.Select(n => n.DeepClone()).ToList();

        // Procura no IL (transitivamente, dentro da própria biblioteca) chamadas que recebem ou
        // devolvem double, ou que estão em System.Math. Falso positivo só afrouxa a comparação.
        private static bool UsaDouble(MethodBase metodo, HashSet<MethodBase> visitados)
        {
            if (!visitados.Add(metodo)) return false;
            var il = metodo.GetMethodBody()?.GetILAsByteArray();
            if (il == null) return false;
            for (int i = 0; i + 4 < il.Length; i++)
            {
                if (il[i] != 0x28 && il[i] != 0x6F && il[i] != 0x73) continue; // call, callvirt, newobj
                int token = BitConverter.ToInt32(il, i + 1);
                MethodBase chamado;
                try { chamado = metodo.Module.ResolveMethod(token); }
                catch (Exception) { continue; } // bytes que não são token de método

                if (chamado.DeclaringType == typeof(Math)) return true;
                if (chamado is MethodInfo mi && mi.ReturnType == typeof(double)) return true;
                if (chamado.GetParameters().Any(p => p.ParameterType == typeof(double))) return true;
                if (chamado.Module == metodo.Module && UsaDouble(chamado, visitados)) return true;
            }
            return false;
        }
    }
}
