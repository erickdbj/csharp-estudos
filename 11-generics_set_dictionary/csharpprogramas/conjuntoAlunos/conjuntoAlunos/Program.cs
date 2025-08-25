using System;
using conjuntoAlunos.Entities;

namespace conjuntoAlunos
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            HashSet<User> set = new HashSet<User>();

            Console.Write("How many students for course A: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0;  i < n; i++)
            {
                int code = int.Parse(Console.ReadLine());
                set.Add(new User { Code = code });
            }

            Console.Write("How many students for course B: ");
            n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                int code = int.Parse(Console.ReadLine());
                set.Add(new User { Code = code });
            }

            Console.Write("How many students for course C: ");
            n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                int code = int.Parse(Console.ReadLine());
                set.Add(new User { Code = code });
            }

            Console.WriteLine("Total students: " + set.Count);
        }
    }
}