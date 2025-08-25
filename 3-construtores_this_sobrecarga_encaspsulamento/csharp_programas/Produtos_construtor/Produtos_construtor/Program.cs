using System;
using System.Globalization;
namespace Course
{
    class Program
    {
        static void Main(string[] args)
        {
            Produto p = new Produto("TV", 500.00, 10);

            Console.WriteLine("Deseja alterar o nome do produto? ");
            char yOrN = char.Parse(Console.ReadLine());

            if (yOrN == 's' || yOrN == 'S')
            {
                string newProduct = Console.ReadLine();
                p.Nome = newProduct; //Podemos agora atribuir diretamente.
                Console.WriteLine();
            }

            p.Nome = "TV 2K";

            Console.WriteLine(p.Nome); //Apenas chamamos dessa maneira.
            Console.WriteLine(p.Preco);
            Console.WriteLine(p.Quantidade);
        }
    }
}