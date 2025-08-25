using System;
using System.Runtime.CompilerServices;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            double x, y;

            string[] vet = Console.ReadLine().Split(' ');

            x = double.Parse(vet[0]);
            y = double.Parse(vet[1]);

            if (x > 0 && y > 0)
            {
                Console.WriteLine("Q1");
            }
            else if (x < 0 && y > 0)
            {
                Console.WriteLine("Q2");
            }
            else if (x < 0 && y < 0)
            {
                Console.WriteLine("Q3");
            }
            else if (x > 0 && y < 0)
            {
                Console.WriteLine("Q4");
            }
            else
            {
                Console.WriteLine("Origem");
            }

        }
    }
}