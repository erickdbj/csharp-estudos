using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int i, n;

            n = int.Parse(Console.ReadLine());

            double fatorial = 1;

            for (i = 1; i <= n; i++)
            {
                fatorial = fatorial * i;
            }

            Console.WriteLine(fatorial);

        }
    }
}