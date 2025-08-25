using System;

namespace nullable
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            double? x = null;

            double? y = 10.0;

            Console.WriteLine(x.GetValueOrDefault());

            Console.WriteLine(x.HasValue);

            Console.WriteLine(x.Value);

        }
    }
}