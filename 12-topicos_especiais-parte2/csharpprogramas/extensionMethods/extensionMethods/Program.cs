using System;
using extensionMethods.Extensions;

namespace extensionMethods
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            DateTime dt = new DateTime(2018, 11, 16, 8, 10, 45);
            Console.WriteLine(dt.ElapsedTime());
        }
    }
}