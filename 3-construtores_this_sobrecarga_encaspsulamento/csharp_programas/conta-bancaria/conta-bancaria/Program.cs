using System;
using conta_bancaria;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int numeroConta;
            string nome;
            char dep;
            double deposito;

            ContaBancaria Ac;

            Console.Write("Entre o numero da conta: ");
            numeroConta = int.Parse(Console.ReadLine());

            Console.Write("Entre o titular da conta: ");
            nome = Console.ReadLine();

            Console.Write("Havera deposito inicial (s/n)? ");
            dep = char.Parse(Console.ReadLine());

            if (dep == 's' || dep == 'S')
            {
                Console.Write("Entre o valor do depósito inicial: ");
                deposito = double.Parse(Console.ReadLine());
                Ac = new ContaBancaria(numeroConta, nome, deposito);
            }
            else
            {
                Ac = new ContaBancaria(numeroConta, nome);
            }

            Console.WriteLine("Dados da conta: \n" + Ac);

            Console.WriteLine();

            Console.Write("Entre um valor para depósito: ");
            double newDeposito = double.Parse(Console.ReadLine());

            Ac.Deposito(newDeposito);

            Console.WriteLine("Dados da conta atualizados: \n" + Ac);

            Console.WriteLine();

            Console.Write("Entre um valor para saque: ");
            double saque = double.Parse(Console.ReadLine());

            Ac.Saque(saque);

            Console.WriteLine("Dados da conta atualizados: \n" + Ac);
        }
    }
} 