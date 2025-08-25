using System;
using structo;

namespace MyApp {
    internal class Program
    {
        public static void Main(string[] args)
        {
            Point p;

            p.x = 10;
            p.y = 20;

            Console.WriteLine(p);

            p = new Point();
            Console.WriteLine(p);
        }
    }
} 