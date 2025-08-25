using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int x = int.Parse(Console.ReadLine());

            if (x % 2 == 0)
            {
                Console.WriteLine("PAR");
            }
            else
            {
                Console.WriteLine("NEGATIVO");
            }
        }
    }
}