using System;
using System.Linq;

namespace linq
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // Specify the data source
            int[] numbers = new int[] { 2, 3, 4, 5 };

            // Define the query expression
            var result = numbers
                .Where(x => x % 2 == 0) //Filtra os numeros da array
                .Select(x => x * 10); // Projeta/transforma os elementos filtrados

            List<int> result1 = numbers
                .Where(x => x % 2 == 0)
                .Select(x => x * 10).ToList();

            IEnumerable<int> result2 = numbers
                .Where(x => x % 2 == 0)
                .Select(x => x * 10);

            // Execute the query
            foreach (int x in result)
            {
                Console.WriteLine(x);
            }
        }
    }
}