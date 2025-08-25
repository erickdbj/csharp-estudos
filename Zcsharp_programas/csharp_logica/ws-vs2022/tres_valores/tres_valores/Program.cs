using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            double a, b, c;
            double triangulo, circulo, trapezio, quadrado, retangulo;

            a = double.Parse(Console.ReadLine());
            b = double.Parse(Console.ReadLine());
            c = double.Parse(Console.ReadLine());

            triangulo = a * c / 2;

            circulo = Math.PI * Math.Pow(c, 2);

            trapezio = (a + b) * c / 2;

            quadrado = Math.Pow(b, 2);

            retangulo = a * b;

            Console.WriteLine($"TRIANGULO: {triangulo:F3}");
            Console.WriteLine($"CIRCULO: {circulo:F3}");
            Console.WriteLine($"TRAPEZIO: {trapezio:F3}");
            Console.WriteLine($"QUADRADO: {quadrado:F3}");
            Console.WriteLine($"RETANGULO: {retangulo:F3}");
        }
    }
}
