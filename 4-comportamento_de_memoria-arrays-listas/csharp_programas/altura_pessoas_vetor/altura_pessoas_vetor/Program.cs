using System;

namespace altura_pessoas_vetor
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n, i;

            Console.WriteLine("Digite o numero de pessoas: ");
            n = int.Parse(Console.ReadLine());

            double[] vet = new double[n];

            for (i = 0; i < n; i++)
            {
                vet[i] = double.Parse(Console.ReadLine());
            }

            double media = 0;

            for (i = 0; i < n; i++)
            {
                media = media + vet[i];
            }

            double avg = media / n;

            Console.WriteLine(avg.ToString("F2"));
        }
    }
}