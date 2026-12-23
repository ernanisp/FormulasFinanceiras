using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // C-07 da auditoria: o calendário vai de 2025 a 2099, o horizonte da planilha oficial da ANBIMA
    // ("Feriados nacionais", https://www.anbima.com.br/feriados/arqs/feriados_nacionais.xls, baixada em
    // 29/10/2026, SHA-256 e3070152...aa17). O arquivo Calendario/feriados-anbima-2025-2099.csv guarda só
    // as datas e os nomes da planilha (975 feriados), sem o algoritmo da Páscoa: o teste confere, dia a
    // dia, que a biblioteca marca exatamente esses feriados e nenhum outro.
    public class CalendarioAnbimaPorAnoTests
    {
        private static readonly string Arquivo = Path.Combine(AppContext.BaseDirectory, "Calendario", "feriados-anbima-2025-2099.csv");

        private static IReadOnlyList<(DateOnly Data, string Nome)> Planilha() =>
            File.ReadAllLines(Arquivo).Skip(1).Where(l => l.Length > 0)
                .Select(l => l.Split(';'))
                .Select(p => (DateOnly.ParseExact(p[0], "yyyy-MM-dd"), p[1]))
                .ToList();

        public static TheoryData<int> Anos()
        {
            var dados = new TheoryData<int>();
            for (var ano = 2025; ano <= 2099; ano++)
                dados.Add(ano);
            return dados;
        }

        [Fact]
        public void OHorizonteDaBibliotecaEOdaPlanilha()
        {
            Assert.Equal(2025, CalendarioAnbima.PrimeiroAno);
            Assert.Equal(2099, CalendarioAnbima.UltimoAno);
            var planilha = Planilha();
            Assert.Equal(975, planilha.Count);
            Assert.Equal(new DateOnly(2025, 1, 1), planilha[0].Data);
            Assert.Equal(new DateOnly(2099, 12, 25), planilha[^1].Data);
        }

        [Theory]
        [MemberData(nameof(Anos))]
        public void OsFeriadosDoAnoSaoOsDaPlanilha(int ano)
        {
            var esperados = Planilha().Where(f => f.Data.Year == ano).Select(f => f.Data).ToHashSet();
            // A planilha lista 13 feriados por ano: 1/1, 2 de Carnaval, Sexta-feira Santa, 21/4, 1/5,
            // Corpus Christi, 7/9, 12/10, 2/11, 15/11, 20/11 e 25/12. Em 2079 a Sexta-feira Santa cai em
            // 21/4 e coincide com Tiradentes: são 13 linhas, mas 12 datas distintas.
            Assert.Equal(13, Planilha().Count(f => f.Data.Year == ano));
            Assert.Equal(ano == 2079 ? 12 : 13, esperados.Count);
            var obtidos = new HashSet<DateOnly>();
            for (var dia = new DateOnly(ano, 1, 1); dia.Year == ano; dia = dia.AddDays(1))
            {
                if (CalendarioAnbima.EhFeriado(dia))
                    obtidos.Add(dia);
            }
            Assert.Equal(esperados.OrderBy(d => d), obtidos.OrderBy(d => d));
        }

        [Theory]
        [InlineData(2031, 2, 24, "Carnaval")]
        [InlineData(2031, 2, 25, "Carnaval")]
        [InlineData(2031, 4, 11, "Paixão de Cristo")]
        [InlineData(2031, 6, 12, "Corpus Christi")]
        [InlineData(2060, 3, 1, "Carnaval")]
        [InlineData(2060, 4, 16, "Paixão de Cristo")]
        [InlineData(2078, 4, 1, "Paixão de Cristo")]
        [InlineData(2099, 2, 23, "Carnaval")]
        [InlineData(2099, 4, 10, "Paixão de Cristo")]
        [InlineData(2099, 6, 11, "Corpus Christi")]
        public void DatasMoveisDeAnosNovosConstamNaPlanilha(int ano, int mes, int dia, string nome)
        {
            var data = new DateOnly(ano, mes, dia);
            Assert.Contains(Planilha(), f => f.Data == data && f.Nome == nome);
            Assert.True(CalendarioAnbima.EhFeriado(data));
        }

        [Fact]
        public void DiasUteisAteOVencimentoDaNtnbMaisLongaFunciona()
        {
            // NTN-B 2060 (vencimento em 15/08/2060), liquidada em 29/10/2026.
            var du = CalendarioAnbima.DiasUteis(new DateOnly(2026, 10, 29), new DateOnly(2060, 8, 15));
            // 33,8 anos de dias de semana (cerca de 252 por ano): confere a ordem de grandeza.
            Assert.InRange(du, 8400, 8600);
            Assert.Equal(du, CalendarioAnbima.DiasUteis(new DateOnly(2026, 10, 29), new DateOnly(2040, 1, 2))
                             + CalendarioAnbima.DiasUteis(new DateOnly(2040, 1, 2), new DateOnly(2060, 8, 15)));
        }

        [Fact]
        public void AnosForaDoIntervaloLancam()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.EhFeriado(new DateOnly(2024, 12, 25)));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.EhDiaUtil(new DateOnly(2100, 3, 4)));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.DiasUteis(new DateOnly(2099, 12, 1), new DateOnly(2100, 1, 2)));
        }
    }
}
