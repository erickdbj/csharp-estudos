using System;

namespace raio_circu
{
    internal class Program
    {
        public static void Main(string[] args)
        {

            Console.Write("Entre o valor do raio: ");
            double raio = double.Parse(Console.ReadLine());

            double circ = Calculadora.Circunferencia(raio);
            Console.WriteLine(circ);

            double vol = Calculadora.Volume(raio);
            Console.WriteLine(vol);

            Console.WriteLine(Calculadora.Pi);
        }
    }
}