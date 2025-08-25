using System;
using System.Collections.Generic;
using System.Linq;
using produtosCsv.Entities;

namespace produtosCsv
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter full file path: ");
            string path = Console.ReadLine();

            List<Product> list = new List<Product>();

            using (StreamReader sr = File.OpenText(path))
            {
                while (!sr.EndOfStream)//Equanto nao chegar ao final do arquivo
                {
                    string[] vect = sr.ReadLine().Split(',');
                    string name = vect[0];
                    double price = double.Parse(vect[1]);
                    list.Add(new Product(name, price));
                }
            }

            var avg = list.Select(p => p.Price).DefaultIfEmpty(0.0).Average();
            Console.WriteLine("Average price = " + avg.ToString("F2"));

            var names = list.Where(p => p.Price < avg).OrderByDescending(p => p.Name).Select(p => p.Name);
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }


    }
}