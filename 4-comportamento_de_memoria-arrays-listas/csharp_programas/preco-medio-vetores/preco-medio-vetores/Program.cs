using System;
using System.Net.Http.Headers;
using System.Runtime.Serialization;

namespace preco_medio_vetores
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            Product[] vet = new Product[n];

            for (int i = 0; i < n; i++)
            {
                string name = Console.ReadLine();
                double price = double.Parse(Console.ReadLine());
                vet[i] = new Product { Name = name, Price = price };
            }
            double soma = 0;

            for (int i = 0; i < n; i++)
            {
                soma += vet[i].Price;
            }

            double media = soma / 3;

            Console.WriteLine();

            Console.WriteLine(media.ToString("F2"));
        }
    }
}
