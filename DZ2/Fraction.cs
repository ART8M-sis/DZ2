using System;
using System.Collections.Generic;
using System.Text;

namespace DZ2
{
    public class Fraction
    {
        public int Numerator { get; private set; }
        public int Denominator { get; private set; }

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменник не може бути нулем!");

            Numerator = numerator;
            Denominator = denominator;
            Simplify();
        }

        private void Simplify()
        {
            int gcd = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
            Numerator /= gcd;
            Denominator /= gcd;

            if (Denominator < 0)
            {
                Numerator = -Numerator;
                Denominator = -Denominator;
            }
        }

        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public Fraction Add(Fraction other)
        {
            int num = Numerator * other.Denominator + other.Numerator * Denominator;
            int den = Denominator * other.Denominator;
            return new Fraction(num, den);
        }

        public Fraction Subtract(Fraction other)
        {
            int num = Numerator * other.Denominator - other.Numerator * Denominator;
            int den = Denominator * other.Denominator;
            return new Fraction(num, den);
        }

        public Fraction Multiply(Fraction other)
        {
            int num = Numerator * other.Numerator;
            int den = Denominator * other.Denominator;
            return new Fraction(num, den);
        }

        public Fraction Divide(Fraction other)
        {
            int num = Numerator * other.Denominator;
            int den = Denominator * other.Numerator;
            return new Fraction(num, den);
        }

        public double ToDecimal()
        {
            return (double)Numerator / Denominator;
        }

        public override string ToString()
        {
            if (Denominator == 1)
                return Numerator.ToString();
            return $"{Numerator}/{Denominator}";
        }
    }
}
