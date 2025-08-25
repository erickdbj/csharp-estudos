using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double raio, area;

            raio = double.Parse(Console.ReadLine());

            area = Math.PI * Math.Pow(raio, 2);

            Console.WriteLine(area.ToString("F4"));
        }
    }
}