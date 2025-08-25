using System;
using System.Numerics;

namespace dictionaryExercicio
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Dictionary<string, int> candidato = new Dictionary<string, int>();

            Console.Write("Enter file full path: ");
            string path = Console.ReadLine();

            try
            {
                using (StreamReader sr = File.OpenText(path))
                {
                    while (!sr.EndOfStream)
                    {
                        string[] line = sr.ReadLine().Split(",");
                        string name = line[0];
                        int value = int.Parse(line[1]);

                        if (candidato.ContainsKey(name))
                        {
                            candidato[name] += value;
                        }
                        else
                        {
                            candidato[name] = value;
                        }
                    }

                    foreach (KeyValuePair<string, int> item in candidato)
                    {
                        Console.WriteLine(item.Key + ": " + item.Value);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}