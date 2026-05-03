using DZ2;
using System.Diagnostics.Tracing;
using System.Numerics;

namespace TestProject1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("ЗАВДАННЯ 1");
            InfoMessage.ShowMessage("Привіт!");
            InfoMessage.ShowCurrentDateTime();

            Console.WriteLine("\nЗАВДАННЯ 2");
            Console.WriteLine("Введіть число:");
            string input = Console.ReadLine();
            int number;
            bool chek = int.TryParse(input, out number);
            if (chek)
            {
                Console.WriteLine($"Число: {number}");
                Console.WriteLine($"Факторіал: {MathFunctions.Factorial(number)}");
                Console.WriteLine($"Просте: {MathFunctions.IsPrime(number)}");
                Console.WriteLine($"Парне: {MathFunctions.IsEven(number)}");
                Console.WriteLine($"Непарне: {MathFunctions.IsOdd(number)}");
            }
            else
            {
                Console.WriteLine("Помилка: введене значення не є цілим числом!");
            }

            Console.WriteLine("\nЗАВДАННЯ 3");
            try
            {
                Fraction f1 = new Fraction(1, 2);
                Fraction f2 = new Fraction(2, 3);

                Console.WriteLine($"f1 = {f1}");
                Console.WriteLine($"f2 = {f2}");
                Console.WriteLine($"f1 + f2 = {f1.Add(f2)}");
                Console.WriteLine($"f1 - f2 = {f1.Subtract(f2)}");
                Console.WriteLine($"f1 * f2 = {f1.Multiply(f2)}");
                Console.WriteLine($"f1 / f2 = {f1.Divide(f2)}");
                Console.WriteLine($"f1 як десятковий = {f1.ToDecimal():F4}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}