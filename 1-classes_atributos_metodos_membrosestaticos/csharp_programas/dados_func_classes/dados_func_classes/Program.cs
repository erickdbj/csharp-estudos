using System;
using dados_func_classes;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Funcionario func = new Funcionario();

            Console.Write("Nome: ");
            func.Nome = Console.ReadLine();

            Console.Write("Salário bruto: ");
            func.SalarioBruto = double.Parse(Console.ReadLine());

            Console.Write("Imposto: ");
            func.Imposto = double.Parse(Console.ReadLine());

            Console.WriteLine();

            Console.WriteLine($"Funcionario: {func}");

            Console.WriteLine();

            Console.Write("Digite a porcentagem para aumentar o salário: ");
            double aumento = double.Parse(Console.ReadLine());
            func.AumentarSalario(aumento);

            Console.WriteLine("Dados atualizados: " + func);
        }
    }
}