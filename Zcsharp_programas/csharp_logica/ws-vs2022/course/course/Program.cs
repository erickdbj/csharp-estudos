using System;
using System.Globalization;

namespace course
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string produto1 = "Computador";
            string produto2 = "Mesa de Escrotório";

            CultureInfo CI = CultureInfo.InvariantCulture;

            byte idade = 20;
            int codigo = 7032;
            char genero = 'M';

            double preco1 = 2100.0;
            double preco2 = 650.50;
            double medida = 53.234567;

            Console.WriteLine($"Produtos: \n {produto1}, cujo preço é $ {preco1:F2} \n {produto2}, cujo preço é $ {preco2}");
            Console.WriteLine($" Registro: {idade} anos de idade, código {codigo} e genero: {genero} \n");
            Console.WriteLine($" Medida com oito casas decimais: {medida:F8}");
            Console.WriteLine($"Arredondado (tres casasa decimais): {medida:F3}");
            Console.WriteLine($"Separador decimal invariant culture: " + medida.ToString("F2", CI));

        }
    }
}
