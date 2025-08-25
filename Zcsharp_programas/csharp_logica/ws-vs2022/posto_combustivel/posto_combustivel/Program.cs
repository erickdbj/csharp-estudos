using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int codigo, gasolina, alcool, diesel;

            Console.WriteLine("Qual a sua preferencia?");
            Console.WriteLine("1. Alcool 2.Gasolina 3.Diesel");
            codigo = int.Parse(Console.ReadLine());

            gasolina = 0; alcool = 0; diesel = 0;

            while (codigo != 4)
            {
                if (codigo == 1)
                {
                    alcool++;
                }
                else if (codigo == 2) 
                {
                    gasolina++;
                }
                else if (codigo == 3)
                {
                    diesel++;
                }

                codigo = int.Parse(Console.ReadLine());
            }


            Console.WriteLine("MUITO OBRIGADO");
            Console.WriteLine($"Alcool: {alcool}");
            Console.WriteLine($"Gasolina: {gasolina}");
            Console.WriteLine($"Diesel: {diesel}");
        }
    }
}