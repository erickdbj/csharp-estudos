using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int x, i;

            x = int.Parse(Console.ReadLine());

            Console.WriteLine();

            for (i = 0; i <= x; i++)
            {
                if (i % 2 == 1)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}