using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int codigo, qntd;
            double total;

            string[] vet = Console.ReadLine().Split(' ');

            codigo = int.Parse(vet[0]);
            qntd = int.Parse(vet[1]);

            total = 0;

            if (codigo == 1)
            {
                total = 4.00 * qntd;
            }
            else if (codigo == 2) 
            {
                total = 4.50 * qntd;
            }
            else if (codigo == 3) 
            {
                total = 5.00 * qntd;
            }
            else if (codigo == 4)
            {
                total = 2.00 * qntd;
            }
            else if (codigo == 5)
            {
                total = 1.50 * qntd;
            }
            else
            {
                Console.WriteLine("Codigo não encontrado.");
            }

            Console.WriteLine($"Total: R${total:F2}");
        }
    }
}