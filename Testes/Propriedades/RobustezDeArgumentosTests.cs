#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Propriedades
{
    // Nenhuma função pública pode vazar DivideByZero, NullReference, IndexOutOfRange ou InvalidCast com
    // argumentos extremos: ou devolve um número, ou lança ArgumentException (e derivadas).
    // OverflowException é aceita (estouro do decimal com argumentos extremos); o teste não confere a mensagem.
    // Métodos com ReadOnlySpan<T> não podem ser chamados por reflexão e ficam de fora: as bordas deles
    // estão em BordasDeColecoesTests.
    public class RobustezDeArgumentosTests
    {
        private static readonly decimal[] Candidatos =
        {
            0m, 1m, -1m, 0.5m, -0.5m, 0.1m, 1e-9m, 12m, 252m, 1000m, 1e12m, -1e12m,
        };

        private static readonly int[] Inteiros = { 0, 1, -1, 12, 252, 365, 1000, 5000, 2_000_000_000, -2_000_000_000 };

        private static readonly Type[] Classes =
        {
            typeof(MatematicaFinanceira), typeof(Bancario), typeof(Contabil), typeof(IndicadoresFinanceiros),
            typeof(AnaliseInvestimentos), typeof(Acoes), typeof(RendaFixa), typeof(MercadoFinanceiro),
        };

        private static bool Invocavel(MethodInfo m) =>
            !m.IsGenericMethod && m.GetParameters().All(p => !p.ParameterType.IsByRefLike && !p.ParameterType.IsByRef);

        private const int Combinacoes = 60;

        // Métodos que ainda lançam OutOfMemoryException com 2 bilhões de parcelas (achado A-02, etapa 2).
        private static readonly HashSet<string> LacunasConhecidas = new() { nameof(Bancario.TabelaPrice), nameof(Bancario.TabelaSAC) };

        // Quantos valores distintos o gerador pode dar para o tipo.
        private static int Opcoes(Type tipo) =>
            tipo == typeof(decimal) ? Candidatos.Length
            : tipo == typeof(int) || tipo == typeof(DateOnly) ? Inteiros.Length
            : tipo == typeof(BaseDias) ? 3
            : tipo == typeof(bool) ? 2
            : 1;

        private static object? Valor(Type tipo, int escolha)
        {
            if (tipo == typeof(decimal)) return Candidatos[escolha];
            if (tipo == typeof(int)) return Inteiros[escolha];
            if (tipo == typeof(DateOnly)) return new DateOnly(2025, 1, 2).AddDays(Math.Abs(Inteiros[escolha]) % 400);
            if (tipo == typeof(BaseDias)) return (BaseDias)new[] { 360, 365, 252 }[escolha];
            if (tipo == typeof(MidpointRounding)) return MidpointRounding.AwayFromZero;
            if (tipo == typeof(PoliticaArredondamento)) return default(PoliticaArredondamento);
            if (tipo == typeof(bool)) return escolha == 0;
            return tipo.IsValueType ? Activator.CreateInstance(tipo) : null;
        }

        // Até 60 combinações distintas de argumentos (menos, se o método não tem tantas), sorteadas com
        // semente fixa: a falha se reproduz igual em qualquer máquina.
        private static List<object?[]> GerarCombinacoes(ParameterInfo[] parametros)
        {
            var opcoes = parametros.Select(p => Opcoes(p.ParameterType)).ToArray();
            var possiveis = opcoes.Aggregate(1L, (total, n) => Math.Min(total * n, long.MaxValue / 64));
            var alvo = (int)Math.Min(Combinacoes, possiveis);
            var sorteio = new Random(20261029);
            var vistas = new HashSet<string>();
            var resultado = new List<object?[]>();
            for (var tentativa = 0; resultado.Count < alvo && tentativa < 100_000; tentativa++)
            {
                var escolhas = opcoes.Select(n => sorteio.Next(n)).ToArray();
                if (!vistas.Add(string.Join(",", escolhas)))
                    continue;
                resultado.Add(parametros.Select((p, i) => Valor(p.ParameterType, escolhas[i])).ToArray());
            }
            return resultado;
        }

        private static bool Suportado(MethodInfo m) => m.GetParameters().All(p =>
            p.ParameterType == typeof(decimal) || p.ParameterType == typeof(int) || p.ParameterType == typeof(DateOnly)
            || p.ParameterType == typeof(BaseDias) || p.ParameterType == typeof(MidpointRounding)
            || p.ParameterType == typeof(PoliticaArredondamento) || p.ParameterType == typeof(bool));

        public static TheoryData<string> Metodos()
        {
            var dados = new TheoryData<string>();
            foreach (var c in Classes)
                foreach (var m in c.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                             .Where(m => Invocavel(m) && Suportado(m)))
                    dados.Add(Nome(m));
            return dados;
        }

        private static string Nome(MethodInfo m) =>
            $"{m.DeclaringType!.Name}.{m.Name}({string.Join(",", m.GetParameters().Select(p => p.ParameterType.Name))})";

        private static readonly Dictionary<string, MethodInfo> Mapa = Classes
            .SelectMany(c => c.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(m => Invocavel(m) && Suportado(m))
            .ToDictionary(Nome);

        [Fact]
        public void CobreAMaioriaDosMetodosPublicos() =>
            Assert.True(Mapa.Count >= 120, $"A reflexão só encontrou {Mapa.Count} métodos chamáveis.");

        [Theory]
        [MemberData(nameof(Metodos))]
        public void NaoVazaExcecaoDeImplementacao(string nome)
        {
            var metodo = Mapa[nome];
            var parametros = metodo.GetParameters();
            var proibidas = new List<string>();
            var combinacoes = GerarCombinacoes(parametros);
            var possiveis = parametros.Aggregate(1L, (total, p) => Math.Min(total * Opcoes(p.ParameterType), long.MaxValue / 64));
            Assert.Equal(Math.Min(Combinacoes, possiveis), combinacoes.Count);
            foreach (var argumentos in combinacoes)
            {
                try
                {
                    metodo.Invoke(null, argumentos);
                }
                catch (TargetInvocationException e) when (e.InnerException is ArgumentException or OverflowException)
                {
                    // Rejeição validada, ou estouro real do decimal com argumentos extremos.
                }
                catch (TargetInvocationException e) when (e.InnerException is OutOfMemoryException && LacunasConhecidas.Contains(metodo.Name))
                {
                    // A-02, pendente de decisão: as tabelas não têm limite de parcelas e pré-alocam a lista.
                }
                catch (TargetInvocationException e)
                {
                    proibidas.Add($"{e.InnerException!.GetType().Name} com ({string.Join("; ", argumentos)})");
                }
            }
            Assert.True(proibidas.Count == 0, $"{nome}: {string.Join(" | ", proibidas.Distinct().Take(3))}");
        }
    }
}
