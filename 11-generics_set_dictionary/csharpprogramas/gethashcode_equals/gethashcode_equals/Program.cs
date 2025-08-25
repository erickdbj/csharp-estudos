using System;
using System.Data;
using gethashcode_equals.Entities;

namespace gethashcode_equals {
    internal class Program
    {
        public static void Main(string[] args)
        {
            //string a = "Maria";
            //string b = "Alex";

            //Console.WriteLine(a.GetHashCode());
            //Console.WriteLine(b.GetHashCode());

            Client a = new Client { Name = "Maria", Email = "maria@gmail.com" };
            Client b = new Client { Name = "Alex", Email = "maria@gmail.com" };

            Console.WriteLine(a.Equals(b));
            Console.WriteLine(a == b);
            //Console.WriteLine(a.Equals(a));
            Console.WriteLine(a.GetHashCode());
            Console.WriteLine(b.GetHashCode());
        }
    }
}