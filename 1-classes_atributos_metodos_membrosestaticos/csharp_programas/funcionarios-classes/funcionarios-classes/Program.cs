using System;
using funcionarios_classes;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Funcionarios func1, func2, salario1, salario2;

            func1 = new Funcionarios();
            func2 = new Funcionarios();
            salario1 = new Funcionarios();
            salario2 = new Funcionarios();

            Console.WriteLine("Dados do primeiro funcionario: ");
            Console.Write("Nome: ");
            func1.nome1 = Console.ReadLine();
            Console.Write("Salario: ");
            salario1.salario1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Dados do segundo funcionario: ");
            Console.Write("Nome: ");
            func2.nome2 = Console.ReadLine();
            Console.Write("Salario: ");
            salario2.salario2 = double.Parse(Console.ReadLine());

            double salario_medio = (salario1.salario1 + salario2.salario2) / 2;

            Console.WriteLine($"Salario médio = {salario_medio:F2}");
        }
    }
}