using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int a, b, c, d, diff;

            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            c = int.Parse(Console.ReadLine());
            d = int.Parse(Console.ReadLine());

            diff = (a * b - c * d);

            Console.WriteLine($"DIFERENCA = {diff}");
        }
    }
}