using System;
using double_pessoas;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Pessoas nome1, nome2, idade1, idade2;

            nome1 = new Pessoas();
            nome2 = new Pessoas();
            idade1 = new Pessoas();
            idade2 = new Pessoas();

            Console.WriteLine("Dados da primeira pessoa: ");
            Console.Write("Nome: ");
            nome1.nome1 = Console.ReadLine();
            Console.Write("Idade: ");
            idade1.idade1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Dados da segunda pessoa: ");
            Console.Write("Nome: ");
            nome2.nome2 = Console.ReadLine();
            Console.Write("Idade: ");
            idade2.idade2 = int.Parse(Console.ReadLine());

            if (idade1.idade1 > idade2.idade2)
            {
                Console.WriteLine("Pessoa mais velha: " + nome1.nome1);
            }
            else
            {
                Console.WriteLine("Pessoa mais velha: " + nome2.nome2);
            }
        }
    }
}