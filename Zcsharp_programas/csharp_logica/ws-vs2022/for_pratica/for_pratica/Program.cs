using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int i, n, soma;

            Console.WriteLine("Quantos numeros inteiros voce vai digitar?");
            n = int.Parse(Console.ReadLine());

            soma = 0;

            for (i = 0; i < n; i++)
            {
                Console.WriteLine("Valor: #{0}: ", i);
                int valor = int.Parse(Console.ReadLine());

                soma += valor;
            }

            Console.WriteLine("Soma = {0}", soma);
        }
    }
}