using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int senha;

            Console.Write("Digite a senha de acesso: ");
            senha = int.Parse(Console.ReadLine());

            while (senha != 2002)
            {
                Console.Write("Senha Invalida. Tente novamente: ");
                senha = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Acesso Permitido!");
        }
    }
}