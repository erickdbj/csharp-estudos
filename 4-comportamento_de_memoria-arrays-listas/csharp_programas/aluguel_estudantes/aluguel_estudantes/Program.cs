using System;

namespace aluguel_estudantes
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Infos[] quartos = new Infos[10];

            Console.Write("Quantos estudantes vão alugar quartos? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nCadastro do {i + 1}º estudante:");

                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                int numQuarto;
                while (true)
                {
                    Console.Write("Informe o quarto desejado (0 a 9): ");
                    numQuarto = int.Parse(Console.ReadLine());

                    if (numQuarto < 0 || numQuarto > 9)
                    {
                        Console.WriteLine("Número inválido! Escolha um quarto entre 0 e 9.");
                    }
                    else if (quartos[numQuarto] != null)
                    {
                        Console.WriteLine("Quarto já ocupado! Escolha outro.");
                    }
                    else
                    {
                        break;
                    }
                }

                quartos[numQuarto] = new Infos(nome, email); //Recebe as infos no numero do quarto
            }//Ex: 4: a, a, 7: b, b 2:c, c

            Console.WriteLine("\nRelatório de quartos ocupados:");
            for (int i = 0; i < 10; i++)
            {
                if (quartos[i] != null) // 2, 4 e 7
                {
                    Console.WriteLine($"{i}: {quartos[i].Name}, {quartos[i].Email}");
                }
            }
        }
    }
}
