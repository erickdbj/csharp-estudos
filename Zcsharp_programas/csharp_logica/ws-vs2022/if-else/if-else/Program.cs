using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int x;

            x = int.Parse(Console.ReadLine());

            if (x % 2 == 0) 
            {
                Console.WriteLine("PAR");
            }
            else
            {
                Console.WriteLine("IMPAR");
            }

            int hora;

            Console.WriteLine("Qual a hora atual?");
            hora = int.Parse(Console.ReadLine());

            if (hora < 12)
            {
                Console.WriteLine("Bom dia!");
            }
            else if (hora < 18 )
            {
                Console.WriteLine("Boa tarde!");
            }
            else
            {
                Console.WriteLine("Boa noite!");
            }


        }
    }
}