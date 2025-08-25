using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int i, j, n;

            n = int.Parse(Console.ReadLine());

            double[] vet = new double[n];

            double media = 0;

            for (i = 0; i < n; i++)
            {
                for (j = 0; j < 3; j++)
                {
                    vet[j] = double.Parse(Console.ReadLine());
                }

                media = (vet[0] * 2 + vet[1] * 3 + vet[2] * 5) / 10;
                Console.WriteLine("Media ponderada: " + media.ToString("F1"));
            }
        }
    }
}