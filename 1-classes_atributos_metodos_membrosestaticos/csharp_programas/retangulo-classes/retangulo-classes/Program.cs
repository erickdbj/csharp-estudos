using System;
using retangulo_classes;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            //Instanciação para que eu possa acessar os atributos e métodos da minha classe.
            Retangulo ret = new Retangulo(); 

            Console.WriteLine("Entre a largura e altura do retangulo: ");
            ret.largura = double.Parse(Console.ReadLine());
            ret.altura = double.Parse(Console.ReadLine());

            Console.WriteLine(ret);
        }
    }
}