using System;
using FormulasFinanceiras;
using Xunit;

namespace UnitTest_FinancialFormulas.Nucleos
{
    // Calendário ANBIMA 2025–2030. As datas móveis abaixo vêm do calendário da ANBIMA (2025–2029
    // conferidos em 30/09/2026; 2030 em 01/10/2026) e não do algoritmo da Páscoa, que é o que se testa.
    public class CalendarioAnbimaTests
    {
        [Theory]
        [InlineData(2025, 3, 3), InlineData(2025, 3, 4), InlineData(2025, 4, 18), InlineData(2025, 6, 19)]
        [InlineData(2026, 2, 16), InlineData(2026, 2, 17), InlineData(2026, 4, 3), InlineData(2026, 6, 4)]
        [InlineData(2027, 2, 8), InlineData(2027, 2, 9), InlineData(2027, 3, 26), InlineData(2027, 5, 27)]
        [InlineData(2028, 2, 28), InlineData(2028, 2, 29), InlineData(2028, 4, 14), InlineData(2028, 6, 15)]
        [InlineData(2029, 2, 12), InlineData(2029, 2, 13), InlineData(2029, 3, 30), InlineData(2029, 5, 31)]
        [InlineData(2030, 3, 4), InlineData(2030, 3, 5), InlineData(2030, 4, 19), InlineData(2030, 6, 20)]
        public void FeriadosMoveis(int ano, int mes, int dia) =>
            Assert.True(CalendarioAnbima.EhFeriado(new DateOnly(ano, mes, dia)));

        [Theory]
        [InlineData(1, 1), InlineData(4, 21), InlineData(5, 1), InlineData(9, 7), InlineData(10, 12),
         InlineData(11, 2), InlineData(11, 15), InlineData(11, 20), InlineData(12, 25)]
        public void FeriadosFixos(int mes, int dia)
        {
            for (var ano = CalendarioAnbima.PrimeiroAno; ano <= CalendarioAnbima.UltimoAno; ano++)
                Assert.True(CalendarioAnbima.EhFeriado(new DateOnly(ano, mes, dia)));
        }

        [Fact]
        public void DiaComumNaoEhFeriado()
        {
            Assert.False(CalendarioAnbima.EhFeriado(new DateOnly(2025, 3, 5)));
            Assert.False(CalendarioAnbima.EhFeriado(new DateOnly(2026, 6, 3)));
        }

        [Fact]
        public void FimDeSemanaNaoEhDiaUtil()
        {
            Assert.False(CalendarioAnbima.EhDiaUtil(new DateOnly(2025, 6, 14))); // sábado
            Assert.False(CalendarioAnbima.EhDiaUtil(new DateOnly(2025, 6, 15))); // domingo
            Assert.True(CalendarioAnbima.EhDiaUtil(new DateOnly(2025, 6, 16)));  // segunda
        }

        [Fact]
        public void FeriadoNoFimDeSemanaNaoDesloca()
        {
            // 7/9/2025 é domingo: a segunda 8/9 segue útil. 15/11/2025 é sábado.
            Assert.True(CalendarioAnbima.EhDiaUtil(new DateOnly(2025, 9, 8)));
            Assert.True(CalendarioAnbima.EhDiaUtil(new DateOnly(2025, 11, 17)));
        }

        [Fact]
        public void DiasUteisDeUmAno()
        {
            // 261 dias de semana em 2025 menos 9 feriados em dia de semana (1/1, 2 de Carnaval,
            // Sexta-feira Santa, 21/4, 1/5, Corpus Christi, 20/11 e 25/12).
            Assert.Equal(252, CalendarioAnbima.DiasUteis(new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1)));
        }

        [Fact]
        public void DiasUteisContaInicioInclusiveEFimExclusive()
        {
            // Segunda 7/7 a sexta 11/7/2025, semana sem feriado.
            Assert.Equal(5, CalendarioAnbima.DiasUteis(new DateOnly(2025, 7, 7), new DateOnly(2025, 7, 12)));
            Assert.Equal(4, CalendarioAnbima.DiasUteis(new DateOnly(2025, 7, 7), new DateOnly(2025, 7, 11)));
            Assert.Equal(0, CalendarioAnbima.DiasUteis(new DateOnly(2025, 7, 7), new DateOnly(2025, 7, 7)));
        }

        [Fact]
        public void DiasUteisDescontaFeriado()
        {
            // Semana do Corpus Christi (quinta 19/6/2025): segunda 16 a segunda 23 tem 4 dias úteis.
            Assert.Equal(4, CalendarioAnbima.DiasUteis(new DateOnly(2025, 6, 16), new DateOnly(2025, 6, 23)));
        }

        [Fact]
        public void DiasUteisRejeitaIntervaloInvertido() =>
            Assert.Throws<ArgumentException>(() => CalendarioAnbima.DiasUteis(new DateOnly(2025, 6, 20), new DateOnly(2025, 6, 16)));

        [Fact]
        public void ProximoDiaUtil()
        {
            Assert.Equal(new DateOnly(2025, 6, 16), CalendarioAnbima.ProximoDiaUtil(new DateOnly(2025, 6, 14)));
            Assert.Equal(new DateOnly(2025, 6, 18), CalendarioAnbima.ProximoDiaUtil(new DateOnly(2025, 6, 18)));
            Assert.Equal(new DateOnly(2025, 6, 20), CalendarioAnbima.ProximoDiaUtil(new DateOnly(2025, 6, 19)));
        }

        [Fact]
        public void AdicionarDiasUteis()
        {
            // 5 dias úteis depois de 16/6/2025 pulam o Corpus Christi (19/6) e o fim de semana.
            Assert.Equal(new DateOnly(2025, 6, 24), CalendarioAnbima.AdicionarDiasUteis(new DateOnly(2025, 6, 16), 5));
            Assert.Equal(new DateOnly(2025, 6, 16), CalendarioAnbima.AdicionarDiasUteis(new DateOnly(2025, 6, 24), -5));
            Assert.Equal(new DateOnly(2025, 6, 16), CalendarioAnbima.AdicionarDiasUteis(new DateOnly(2025, 6, 16), 0));
        }

        [Fact]
        public void AdicionarEContarSaoInversos()
        {
            var inicio = new DateOnly(2026, 1, 2);
            var fim = CalendarioAnbima.AdicionarDiasUteis(inicio, 100);
            Assert.Equal(100, CalendarioAnbima.DiasUteis(inicio, fim));
        }

        [Fact]
        public void AnosNaoConferidosLancam()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.EhFeriado(new DateOnly(2024, 12, 25)));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.EhDiaUtil(new DateOnly(2100, 3, 4)));
            Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioAnbima.DiasUteis(new DateOnly(2099, 12, 1), new DateOnly(2100, 1, 2)));
        }

        [Fact]
        public void DiasUteisAtravessaAVirada2029Para2030()
        {
            // Dezembro de 2029 e janeiro de 2030 estão no calendário; 1/1/2030 é terça e feriado.
            Assert.True(CalendarioAnbima.DiasUteis(new DateOnly(2029, 12, 1), new DateOnly(2030, 1, 2)) > 0);
            Assert.False(CalendarioAnbima.EhDiaUtil(new DateOnly(2030, 1, 1)));
        }

        [Fact]
        public void CarnavalDe2030CaiNaSegundaENaTerca()
        {
            // 3/3/2030 é domingo; um resumo anterior dava Carnaval em 3 e 5/03, e a ANBIMA diz 4 e 5/03.
            Assert.True(CalendarioAnbima.EhFeriado(new DateOnly(2030, 3, 4)));
            Assert.True(CalendarioAnbima.EhFeriado(new DateOnly(2030, 3, 5)));
            Assert.False(CalendarioAnbima.EhFeriado(new DateOnly(2030, 3, 6)));
        }

        [Fact]
        public void DiasUteisDe2030()
        {
            // 261 dias de semana em 2030 menos 9 feriados em dia de semana (1/1, 2 de Carnaval, 19/4, 1/5,
            // 20/6, 15/11, 20/11 e 25/12); 21/4, 7/9, 12/10 e 2/11 caem no fim de semana.
            Assert.Equal(252, CalendarioAnbima.DiasUteis(new DateOnly(2030, 1, 1), new DateOnly(2030, 12, 31)) +
                (CalendarioAnbima.EhDiaUtil(new DateOnly(2030, 12, 31)) ? 1 : 0));
        }
    }
}
