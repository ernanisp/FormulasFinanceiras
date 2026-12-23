using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;

namespace UnitTest_FinancialFormulas.Caracterizacao
{
    // Conversão entre os argumentos gravados no JSON e os objetos passados aos métodos.
    public static class Argumentos
    {
        public const string TipoDecimal = "System.Decimal";
        public const string TipoColecao = "System.Collections.ICollection";
        public const string TipoPares =
            "System.Collections.Generic.ICollection`1[System.Collections.Generic.KeyValuePair`2[System.Decimal,System.Decimal]]";

        public static string NomeDoTipo(Type t) =>
            t == typeof(ICollection<KeyValuePair<decimal, decimal>>) ? TipoPares : t.FullName;

        public static string Texto(decimal d) => d.ToString(CultureInfo.InvariantCulture);

        public static decimal Decimal(string s) => decimal.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);

        public static object Materializar(string tipo, JsonNode no)
        {
            switch (tipo)
            {
                case TipoDecimal:
                    return Decimal(no.GetValue<string>());
                case TipoColecao:
                    return no.AsArray().Select(x => Decimal(x.GetValue<string>())).ToArray();
                case TipoPares:
                    return no.AsArray()
                        .Select(par => new KeyValuePair<decimal, decimal>(
                            Decimal(par[0].GetValue<string>()), Decimal(par[1].GetValue<string>())))
                        .ToList();
                default:
                    throw new NotSupportedException($"Tipo de parâmetro não suportado: {tipo}");
            }
        }

        public static string Descrever(IEnumerable<JsonNode> argumentos) =>
            string.Join("; ", argumentos.Select(a => a.ToJsonString()));
    }
}
