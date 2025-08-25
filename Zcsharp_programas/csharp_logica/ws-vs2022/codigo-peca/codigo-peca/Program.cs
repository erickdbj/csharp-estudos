using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int codigo1, codigo2, qntd1, qntd2;
            double preco1, preco2, total;

            codigo1 = int.Parse(Console.ReadLine());
            qntd1 = int.Parse(Console.ReadLine());
            preco1 = double.Parse(Console.ReadLine());

            codigo2 = int.Parse(Console.ReadLine());
            qntd2 = int.Parse(Console.ReadLine());
            preco2 = double.Parse(Console.ReadLine());

            total = (preco1 * qntd1) + (preco2 * qntd2);

            Console.WriteLine($"VALOR A PAGAR: R${total:F2}");
        }
    }
}