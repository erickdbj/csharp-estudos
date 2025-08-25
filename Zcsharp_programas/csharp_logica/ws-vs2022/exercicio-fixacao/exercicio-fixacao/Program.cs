using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string nome;
            int quartos;
            double preco_prod;

            Console.WriteLine("Entre com o seu nome completo: ");
            nome = Console.ReadLine();

            Console.WriteLine("Quantos quartos tem na sua casa: ");
            quartos = int.Parse(Console.ReadLine());

            Console.WriteLine("Entre com o preço do produto: ");
            preco_prod = double.Parse(Console.ReadLine());

            Console.WriteLine("Entre seu sobrenome, idade e altura (mesma linha): "); 
            string nia = Console.ReadLine();

            string[] vetor = nia.Split(' ');

            string sobrenome = vetor[0];
            int idade = int.Parse(vetor[1]);
            double altura = double.Parse(vetor[2]);

            Console.WriteLine();
            Console.WriteLine(nome);
            Console.WriteLine(quartos);
            Console.WriteLine(preco_prod);
            Console.WriteLine(sobrenome);
            Console.WriteLine(idade);
            Console.WriteLine(altura);
        }
    }
}