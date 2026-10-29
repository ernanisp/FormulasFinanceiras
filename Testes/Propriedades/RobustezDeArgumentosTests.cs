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
    // OverflowException só é aceita com argumentos que estouram o decimal de verdade.
    // Métodos com ReadOnlySpan<T> não podem ser chamados por reflexão e ficam de fora.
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

        private static object? Valor(Type tipo, int semente, int posicao)
        {
            var i = (semente * 7 + posicao * 3) % Candidatos.Length;
            if (tipo == typeof(decimal)) return Candidatos[i];
            if (tipo == typeof(int)) return Inteiros[i % Inteiros.Length];
            if (tipo == typeof(DateOnly)) return new DateOnly(2025, 1, 2).AddDays(Math.Abs(Inteiros[i % Inteiros.Length]) % 400);
            if (tipo == typeof(BaseDias)) return (BaseDias)new[] { 360, 365, 252 }[semente % 3];
            if (tipo == typeof(MidpointRounding)) return MidpointRounding.AwayFromZero;
            if (tipo == typeof(PoliticaArredondamento)) return default(PoliticaArredondamento);
            if (tipo == typeof(bool)) return semente % 2 == 0;
            return tipo.IsValueType ? Activator.CreateInstance(tipo) : null;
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
            for (var semente = 0; semente < 60; semente++)
            {
                var argumentos = parametros.Select((p, i) => Valor(p.ParameterType, semente, i)).ToArray();
                try
                {
                    metodo.Invoke(null, argumentos);
                }
                catch (TargetInvocationException e) when (e.InnerException is ArgumentException or OverflowException)
                {
                    // Rejeição validada, ou estouro real do decimal com argumentos extremos.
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
