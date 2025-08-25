using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int a, b;

            a= int.Parse(Console.ReadLine());
            b= int.Parse(Console.ReadLine());

            if (a % b == 0)
            {
                Console.WriteLine("SAO MULTIPLOS!");
            }
            else
            {
                Console.WriteLine("NAO SAO MULTIPLOS!");
            }
        }
    }
}