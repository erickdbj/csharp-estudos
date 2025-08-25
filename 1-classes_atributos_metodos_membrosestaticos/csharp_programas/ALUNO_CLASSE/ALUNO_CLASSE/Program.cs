using System;
using ALUNO_CLASSE;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Aluno prova = new Aluno();

            Console.Write("Nome do aluno: ");
            prova.Nome = Console.ReadLine();

            Console.WriteLine("Digite as tres notas do aluno: ");
            prova.n1 = double.Parse(Console.ReadLine());
            prova.n2 = double.Parse(Console.ReadLine());
            prova.n3 = double.Parse(Console.ReadLine());

            Console.WriteLine("NOTA FINAL = " + prova.Nfinal());
            Console.WriteLine(prova.Resultado());
        }
    }
}