using System;

namespace MyApp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            string[] vet = Console.ReadLine().Split(' ');

            int hora_i = int.Parse(vet[0]);
            int hora_f = int.Parse(vet[1]);

            int hora_g = 0;

            if (hora_i < hora_f)
            {
                hora_g = hora_f - hora_i;
            }
            else
            {
                hora_g = 24 - hora_i + hora_f; //Ex: 24 - 16 + 2 = 10;
             }

            Console.WriteLine(hora_g);
        }
    }
}