using System;
using System.Collections.Generic;

namespace listas_testes
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<string> list = new List<string>();

            list.Add("Erick");
            list.Add("Alex");
            list.Add("Alexudo");
            list.Add("Teste");
            list.Insert(1, "Simone");

            foreach (string obj in list)
            {
                Console.WriteLine(obj);
            }

            Console.WriteLine("Total de nomes na lista: " + list.Count);

            string s1 = list.Find(x => x[0] == 'A');
            Console.WriteLine(s1);

            string s2 = list.FindLast(x => x[0] == 'A');
            Console.WriteLine(s2);

            int pos1 = list.FindIndex(x => x[0] == 'A');
            Console.WriteLine(pos1);

            int pos2 = list.FindLastIndex(x => x[0] == 'A');
            Console.WriteLine(pos2);

            Console.WriteLine("========================");

            List<string> list2 = list.FindAll(x => x.Length == 5 ||  x.Length == 6);

            foreach (string obj in list2)
            {
                Console.WriteLine(obj);
            }

            Console.WriteLine("======================");

            //list.Remove("Alexudo");
            //list.RemoveAt(1);
            //list.RemoveAll(x => x[0] == 'A');
            list.RemoveRange(3, 2);

            foreach (string obj in list)
            {
                Console.WriteLine(obj);
            }

        }
    }
}
