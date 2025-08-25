using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int numero_func, horas_trab;
            float salario, valor_hora;

            numero_func = int.Parse(Console.ReadLine());
            horas_trab = int.Parse(Console.ReadLine());
            valor_hora = float.Parse(Console.ReadLine());

            salario = valor_hora * horas_trab;

            Console.WriteLine($"NUMBER = {numero_func}");
            Console.WriteLine($"SALARY = {salario:F2}");



        }
    }
}
