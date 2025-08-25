using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n, i;

            n = int.Parse(Console.ReadLine());

            for (i = 1; i <= n; i++)
            {
                double quadrado = Math.Pow(i, 2);
                double cubo = Math.Pow(i, 3);

                Console.WriteLine(i + " " + quadrado + " " + cubo);
            }
        }
    }
}