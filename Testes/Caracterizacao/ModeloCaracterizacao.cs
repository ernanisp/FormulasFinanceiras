using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace UnitTest_FinancialFormulas.Caracterizacao
{
    // Formato dos arquivos Caracterizacao/*.json (golden master).
    // Compartilhado entre o gerador (ferramentas/GeradorCaracterizacao) e o teste de replay.

    public sealed class ArquivoCaracterizacao
    {
        public string Origem { get; set; }
        public string Classe { get; set; }
        public List<MetodoCaracterizado> Metodos { get; set; } = new List<MetodoCaracterizado>();
    }

    public sealed class MetodoCaracterizado
    {
        public string Nome { get; set; }

        // Nomes completos dos tipos dos parâmetros; identificam o overload.
        public List<string> Parametros { get; set; } = new List<string>();

        // true quando o método (ou algo que ele chama) passa por double;
        // nesse caso o replay compara com tolerância relativa (ver ANALISE.md, A3).
        public bool ViaDouble { get; set; }

        public List<CasoCaracterizado> Casos { get; set; } = new List<CasoCaracterizado>();
    }

    public sealed class CasoCaracterizado
    {
        // decimal: string invariante ("0.04"); coleção: array de strings;
        // lista de pares: array de arrays [chave, valor].
        public List<JsonNode> Argumentos { get; set; } = new List<JsonNode>();

        // Exatamente um dos dois é preenchido.
        public string Resultado { get; set; }
        public string Excecao { get; set; }
    }
}
