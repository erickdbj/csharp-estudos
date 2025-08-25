using System;
using motivador.Entities;

namespace motivador
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            string path = @"c:\temp\test.txt";

            try
            {
                using (StreamReader sr = File.OpenText(path))
                {
                    List<Employee> list = new List<Employee>();
                    while (!sr.EndOfStream)
                    {
                        list.Add(new Employee(sr.ReadLine()));
                    }
                    list.Sort();//Sort ordena pra gente a listao objeto da minha lista tem que implementar a interface comparable.
                    foreach (Employee s in list)
                    {
                        Console.WriteLine(s);
                    }
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("An error occurred");
                Console.WriteLine(e.Message);
            }
        }
    }
}