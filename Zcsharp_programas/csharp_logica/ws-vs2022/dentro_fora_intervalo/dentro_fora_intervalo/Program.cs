using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n, i, dentro, fora;

            n = int.Parse(Console.ReadLine());

            double[] vet = new double[n];

            for (i = 0; i < n; i++)
            {
                vet[i] = double.Parse(Console.ReadLine());
            }

            dentro = 0;
            fora = 0;

            for (i = 0; i < n; ++i)
            {
                if (vet[i] >= 10 && vet[i] <= 20)
                {
                    dentro++;
                }
                else
                {
                    fora++;
                }
            }

            Console.WriteLine(dentro + " in");
            Console.WriteLine(fora + " out");
        }
    }
}