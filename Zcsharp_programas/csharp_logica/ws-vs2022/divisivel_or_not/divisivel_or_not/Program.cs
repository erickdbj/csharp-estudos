using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n, i;

            n = int.Parse(Console.ReadLine());

            for (i = 0; i < n; i++)
            {
                string[] vet = Console.ReadLine().Split(' ');

                double a = double.Parse(vet[0]);
                double b = double.Parse(vet[1]);

                if (b == 0)
                {
                    Console.WriteLine();                 
                    Console.WriteLine("divisão impossivel");
                    Console.WriteLine();
                }
                else
                {
                    double divisao = a / b;
                    Console.WriteLine();
                    Console.WriteLine(divisao);
                    Console.WriteLine();
                }
            }
        }
    }
}