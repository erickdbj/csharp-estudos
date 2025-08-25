using System;

namespace testes
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            //int a = 10;
            //int result;

            //Calculator.Triple(a, out result);
            //Console.WriteLine(result);

            string[] vect = new string[] { "Maria", "Pedro", "Alex" };

            foreach (string v in vect)
            {
                Console.WriteLine(v);
            }

            for (int i = 0; i < vect.Length; i++)
            {
                Console.WriteLine(vect[i]);
            }
        }
    }
}
