using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Xunit;

namespace UnitTest_FinancialFormulas.Caracterizacao
{
    // Replay do golden master: cada caso gravado a partir do pacote original 1.3.1 precisa dar o
    // mesmo resultado (ou a mesma exceção) na biblioteca atual, ou ser explicado por uma
    // divergência aprovada (Divergencias.cs).
    //
    // Comparação: exata para métodos só em decimal; tolerância relativa de 1e-12 para os que passam
    // por double, porque Math.Pow/Exp/Log podem diferir em 1 ulp entre sistemas operacionais
    // (ANALISE.md, A3). O cast (decimal)double guarda 15 dígitos, então 1e-12 não esconde erro real.
    //
    // Para regravar: dotnet run dentro de ferramentas/GeradorCaracterizacao. Nunca regravar para
    // "fazer passar" — uma divergência aqui é mudança de resultado e precisa de teste e fonte.
    public class GoldenMasterTests
    {
        private const decimal ToleranciaRelativaDouble = 1e-12m;

        private static readonly string Pasta = Path.Combine(AppContext.BaseDirectory, "Caracterizacao");
        private static readonly Assembly Biblioteca = typeof(FormulasFinanceiras.Compatibilidade.BankingFormulas).Assembly;
        private static readonly ConcurrentDictionary<string, ArquivoCaracterizacao> Cache =
            new ConcurrentDictionary<string, ArquivoCaracterizacao>();

        // O golden master foi gravado com o namespace do pacote 1.3.1; a biblioteca atual o expõe em
        // FormulasFinanceiras.Compatibilidade (Fase 5).
        private const string NamespaceOriginal = "srbrettle.FinancialFormulas.";
        private const string NamespaceCompatibilidade = "FormulasFinanceiras.Compatibilidade.";

        private static string NaBiblioteca(string classeOriginal) =>
            classeOriginal.Replace(NamespaceOriginal, NamespaceCompatibilidade, StringComparison.Ordinal);

        private enum Desfecho { Igual, Divergencia, Falha }

        private static ArquivoCaracterizacao Carregar(string arquivo) =>
            Cache.GetOrAdd(arquivo, a => JsonSerializer.Deserialize<ArquivoCaracterizacao>(
                File.ReadAllText(Path.Combine(Pasta, a))));

        private static string[] Arquivos() =>
            Directory.GetFiles(Pasta, "*.json").Select(Path.GetFileName).OrderBy(c => c, StringComparer.Ordinal).ToArray();

        public static TheoryData<string, int, int, string> Casos()
        {
            var dados = new TheoryData<string, int, int, string>();
            foreach (var nome in Arquivos())
            {
                var arquivo = Carregar(nome);
                for (int m = 0; m < arquivo.Metodos.Count; m++)
                {
                    var metodo = arquivo.Metodos[m];
                    for (int c = 0; c < metodo.Casos.Count; c++)
                        dados.Add(nome, m, c, $"{metodo.Nome}({Argumentos.Descrever(metodo.Casos[c].Argumentos)})");
                }
            }
            return dados;
        }

        [Fact]
        public void Caracterizacao_CobreTodosOsMetodosPublicos()
        {
            var gravados = Arquivos()
                .Select(Carregar)
                .SelectMany(a => a.Metodos.Select(m => $"{NaBiblioteca(a.Classe)}.{m.Nome}({string.Join(",", m.Parametros)})"))
                .ToHashSet();

            var existentes = Biblioteca.GetExportedTypes()
                .Where(t => t.Namespace == "FormulasFinanceiras.Compatibilidade")
                .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                    .Where(m => m.ReturnType == typeof(decimal))
                    .Select(m => $"{t.FullName}.{m.Name}({string.Join(",", m.GetParameters().Select(p => Argumentos.NomeDoTipo(p.ParameterType)))})"))
                .ToHashSet();

            Assert.Empty(existentes.Except(gravados));
            Assert.Empty(gravados.Except(existentes));
        }

        [Theory]
        [MemberData(nameof(Casos))]
        public void Caracterizacao_ResultadoIgualAoOriginal(string arquivo, int indiceMetodo, int indiceCaso, string descricao)
        {
            var (desfecho, detalhe) = Reproduzir(arquivo, indiceMetodo, indiceCaso);
            Assert.True(desfecho != Desfecho.Falha, $"{descricao}: {detalhe}");
        }

        // Cada divergência aprovada precisa explicar pelo menos um caso; regra sem uso é regra
        // velha e sai. A saída do teste lista os casos por regra (usada no relatório da fase).
        [Fact]
        public void Divergencias_CadaRegraExplicaAoMenosUmCaso()
        {
            var saida = TestContext.Current.TestOutputHelper;
            var usos = Divergencias.Aprovadas.ToDictionary(d => d.Id, _ => 0);
            foreach (var nome in Arquivos())
            {
                var arquivo = Carregar(nome);
                for (int m = 0; m < arquivo.Metodos.Count; m++)
                {
                    for (int c = 0; c < arquivo.Metodos[m].Casos.Count; c++)
                    {
                        var (desfecho, detalhe) = Reproduzir(nome, m, c);
                        if (desfecho != Desfecho.Divergencia)
                            continue;
                        usos[detalhe]++;
                        saida?.WriteLine($"{detalhe}\t{arquivo.Metodos[m].Nome}({Argumentos.Descrever(arquivo.Metodos[m].Casos[c].Argumentos)})");
                    }
                }
            }

            foreach (var (id, total) in usos)
                saida?.WriteLine($"TOTAL {id}: {total}");
            Assert.All(usos, u => Assert.True(u.Value > 0, $"A divergência '{u.Key}' não explica nenhum caso."));
        }

        [Fact]
        public void Divergencias_ContagemDeCasosPorRegraNaoMuda()
        {
            var usos = Divergencias.Aprovadas.ToDictionary(d => d.Id, _ => 0);
            foreach (var nome in Arquivos())
            {
                var arquivo = Carregar(nome);
                for (int m = 0; m < arquivo.Metodos.Count; m++)
                    for (int c = 0; c < arquivo.Metodos[m].Casos.Count; c++)
                    {
                        var (desfecho, detalhe) = Reproduzir(nome, m, c);
                        if (desfecho == Desfecho.Divergencia)
                            usos[detalhe]++;
                    }
            }
            Assert.Equal(Divergencias.CasosEsperadosPorRegra.OrderBy(p => p.Key), usos.OrderBy(p => p.Key));
        }

        private static (Desfecho, string) Reproduzir(string arquivo, int indiceMetodo, int indiceCaso)
        {
            var dados = Carregar(arquivo);
            var registro = dados.Metodos[indiceMetodo];
            var caso = registro.Casos[indiceCaso];

            var tipo = Biblioteca.GetType(NaBiblioteca(dados.Classe), throwOnError: true);
            var metodo = tipo.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Single(m => m.Name == registro.Nome &&
                             m.GetParameters().Select(p => Argumentos.NomeDoTipo(p.ParameterType)).SequenceEqual(registro.Parametros));
            var argumentos = caso.Argumentos.Select((no, i) => Argumentos.Materializar(registro.Parametros[i], no)).ToArray();

            decimal? obtido = null;
            Exception excecao = null;
            try
            {
                obtido = (decimal)metodo.Invoke(null, argumentos);
            }
            catch (TargetInvocationException e)
            {
                excecao = e.InnerException;
            }

            var esperado = caso.Resultado != null ? Argumentos.Decimal(caso.Resultado) : (decimal?)null;
            if (Iguais(registro.ViaDouble, esperado, caso.Excecao, obtido, excecao))
                return (Desfecho.Igual, "");

            var reproduzido = new CasoReproduzido
            {
                Metodo = registro.Nome,
                Argumentos = metodo.GetParameters().Zip(argumentos).ToDictionary(p => p.First.Name, p => p.Second),
                ViaDouble = registro.ViaDouble,
                ResultadoOriginal = esperado,
                ExcecaoOriginal = caso.Excecao,
                ResultadoAtual = obtido,
                ExcecaoAtual = excecao,
                Reavaliar = (parametro, valor) =>
                {
                    var trocados = metodo.GetParameters()
                        .Select((p, i) => p.Name == parametro ? valor : argumentos[i])
                        .ToArray();
                    try
                    {
                        return (decimal)metodo.Invoke(null, trocados);
                    }
                    catch (TargetInvocationException)
                    {
                        return null;
                    }
                },
            };
            var divergencia = Divergencias.Aprovadas.FirstOrDefault(d => d.Aceita(reproduzido));
            if (divergencia != null)
                return (Desfecho.Divergencia, divergencia.Id);

            var original = esperado?.ToString() ?? caso.Excecao;
            var atual = obtido?.ToString() ?? excecao.GetType().FullName + ": " + excecao.Message;
            return (Desfecho.Falha, $"esperado {original}, obtido {atual}, sem divergência aprovada que explique");
        }

        private static bool Iguais(bool viaDouble, decimal? esperado, string excecaoEsperada, decimal? obtido, Exception excecao)
        {
            if (excecao != null || excecaoEsperada != null)
                return excecao != null && excecao.GetType().FullName == excecaoEsperada;
            if (!viaDouble)
                return esperado == obtido;
            var escala = Math.Max(Math.Abs(esperado.Value), Math.Abs(obtido.Value));
            return Math.Abs(esperado.Value - obtido.Value) <= ToleranciaRelativaDouble * escala;
        }
    }
}
