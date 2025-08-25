using System;

namespace conversosdemoeda
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Qual a cotação do dolar? ");
            double cotacao = double.Parse(Console.ReadLine());

            Console.Write("Quantos dólares voce vai comprar? ");
            double valor = double.Parse(Console.ReadLine());

            double convertido = ConversorDeMoeda.ConvertMoeda(cotacao, valor);

            Console.WriteLine("Valor a ser pago em reais = " + convertido.ToString("F2"));
        }
    }
}