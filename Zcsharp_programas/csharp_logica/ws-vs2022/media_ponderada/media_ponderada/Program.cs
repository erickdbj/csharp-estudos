using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n, i, j;

            n = int.Parse(Console.ReadLine());

            double media = 0;

            for (i = 0; i < n; i++)
            {
                double[] vet = new double[n];

                for (j = 0; j < n; j++)
                {
                    vet[j] = double.Parse(Console.ReadLine());
                }

                media = (vet[0] * 2 + vet[1] * 3 + vet[2] * 5) / 10;

                Console.WriteLine();
                Console.WriteLine("Media Ponderada: " + media.ToString("F1"));
                Console.WriteLine();
            }
        }
    }
}