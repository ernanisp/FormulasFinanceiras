using System;
using System.Numerics;

namespace UnitTest_FinancialFormulas.Referencia
{
    // Número racional exato (numerador/denominador em BigInteger) para calcular valores de
    // referência sem arredondamento nenhum. Serve de oráculo independente: não usa decimal nem
    // double em nenhuma etapa, só soma, subtração, multiplicação, divisão e potência inteira.
    public readonly struct Racional
    {
        public BigInteger Numerador { get; }
        public BigInteger Denominador { get; }

        public Racional(BigInteger numerador, BigInteger denominador)
        {
            if (denominador.IsZero)
                throw new DivideByZeroException("Denominador zero na referência racional.");
            if (denominador.Sign < 0)
            {
                numerador = -numerador;
                denominador = -denominador;
            }
            var mdc = BigInteger.GreatestCommonDivisor(numerador, denominador);
            if (!mdc.IsOne && !mdc.IsZero)
            {
                numerador /= mdc;
                denominador /= mdc;
            }
            Numerador = numerador;
            Denominador = denominador;
        }

        public static implicit operator Racional(decimal valor)
        {
            var bits = decimal.GetBits(valor);
            var mantissa = new BigInteger((uint)bits[0])
                           | (new BigInteger((uint)bits[1]) << 32)
                           | (new BigInteger((uint)bits[2]) << 64);
            var escala = (bits[3] >> 16) & 0xFF;
            if (bits[3] < 0)
                mantissa = -mantissa;
            return new Racional(mantissa, BigInteger.Pow(10, escala));
        }

        public static implicit operator Racional(int valor) => new Racional(valor, BigInteger.One);

        public static Racional operator +(Racional a, Racional b) =>
            new Racional(a.Numerador * b.Denominador + b.Numerador * a.Denominador, a.Denominador * b.Denominador);

        public static Racional operator -(Racional a, Racional b) =>
            new Racional(a.Numerador * b.Denominador - b.Numerador * a.Denominador, a.Denominador * b.Denominador);

        public static Racional operator -(Racional a) => new Racional(-a.Numerador, a.Denominador);

        public static Racional operator *(Racional a, Racional b) =>
            new Racional(a.Numerador * b.Numerador, a.Denominador * b.Denominador);

        public static Racional operator /(Racional a, Racional b) =>
            new Racional(a.Numerador * b.Denominador, a.Denominador * b.Numerador);

        public Racional Potencia(int expoente)
        {
            if (expoente >= 0)
                return new Racional(BigInteger.Pow(Numerador, expoente), BigInteger.Pow(Denominador, expoente));
            return new Racional(BigInteger.Pow(Denominador, -expoente), BigInteger.Pow(Numerador, -expoente));
        }

        // Verdadeiro quando |obtido − this| ≤ 10^−digitos · |this| (ou ≤ 10^−digitos, se this = 0).
        public bool Aproxima(decimal obtido, int digitos)
        {
            var diferenca = (Racional)obtido - this;
            var escala = BigInteger.Pow(10, digitos);
            if (Numerador.IsZero)
                return BigInteger.Abs(diferenca.Numerador) * escala <= diferenca.Denominador;
            return BigInteger.Abs(diferenca.Numerador) * escala * Denominador
                   <= BigInteger.Abs(Numerador) * diferenca.Denominador;
        }

        // Expansão decimal truncada em 30 casas, só para mensagens de erro.
        public override string ToString()
        {
            const int casas = 30;
            var escalado = BigInteger.Abs(Numerador) * BigInteger.Pow(10, casas) / Denominador;
            var digitos = escalado.ToString().PadLeft(casas + 1, '0');
            var texto = (digitos[..^casas] + "." + digitos[^casas..]).TrimEnd('0').TrimEnd('.');
            return Numerador.Sign < 0 ? "-" + texto : texto;
        }
    }
}
