using System;
using funcTest.Entities;
using System.Linq;

namespace funcTest
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<Product> list = new List<Product>();

            list.Add(new Product("Tv", 900.00));
            list.Add(new Product("Mouse", 50.00));
            list.Add(new Product("Tablet", 350.50));
            list.Add(new Product("HD Case", 80.90));
            
            List<string> result = list.Select(p => p.Name.ToUpper()).ToList();
            
            foreach (string item in result)
            {
                Console.WriteLine(item);
            }
        }

        static string NameUpper(Product p)
        {
            return p.Name.ToUpper();
        }
    }
}