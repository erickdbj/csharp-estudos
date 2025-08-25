using System;

namespace generics
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            PrintService<int> printService = new PrintService<int>();

            Console.WriteLine("How many values? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                string x = Console.ReadLine();

                printService.AddValue(x);
            }

            int a = printService.First();
            int b = a + 2;

            Console.WriteLine(b);

            printService.Print();
            Console.WriteLine("First: " + printService.First());
        }
    }
}