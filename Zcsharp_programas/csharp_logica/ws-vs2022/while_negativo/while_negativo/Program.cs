using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            double x, raizQ;

            x = 0.0;

            while (x >= 0)
            {
                Console.Write("Digite um numero: ");
                x = double.Parse(Console.ReadLine());

                if (x >= 0)
                {
                    raizQ = Math.Sqrt(x);
                    Console.WriteLine(raizQ.ToString("F3"));
                }
            }

            if (x < 0)
            {
                Console.WriteLine("Numero negativo!");
            }
        }
    }
}