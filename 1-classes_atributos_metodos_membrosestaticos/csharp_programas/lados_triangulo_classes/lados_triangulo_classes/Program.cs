using System;
using lados_triangulo_classes;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Triangulo x, y;

            x = new Triangulo(); // Aqui criamos uma instância de Triangulo e atribuímos a x
            y = new Triangulo(); // Criamos outra instância e atribuímos a y

            Console.WriteLine("Entre com as medidas do triangulo X: ");

            x.A = double.Parse(Console.ReadLine());
            x.B = double.Parse(Console.ReadLine());
            x.C = double.Parse(Console.ReadLine());

            Console.WriteLine("Entre com as medidas do triangulo Y: ");

            y.A = double.Parse(Console.ReadLine());
            y.B = double.Parse(Console.ReadLine());
            y.C = double.Parse(Console.ReadLine());

            double areaX = x.Area();

            double areaY = y.Area();

            Console.WriteLine("Area de x = " + areaX.ToString("F4"));
            Console.WriteLine("Area de y = " + areaY.ToString("F4"));

            if (areaX > areaY)
            {
                Console.WriteLine("Maior area: X");
            }
            else
            {
                Console.WriteLine("Maior area: Y");
            }
        }
    }
}