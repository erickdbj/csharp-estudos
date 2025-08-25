using System;
using emailCsv.Entities;

namespace emailCsv
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.Write("Enter full file path: ");
            string path = Console.ReadLine();

            Console.Write("Enter salary: ");
            double salary = double.Parse(Console.ReadLine());

            List<Infos> list = new List<Infos>();

            using (StreamReader sr = File.OpenText(path))
            {
                while (!sr.EndOfStream)
                {
                    string[] line = sr.ReadLine().Split(',');
                    string name = line[0];
                    string email = line[1];
                    double salaryP = double.Parse(line[2]);

                    list.Add(new Infos(name, email, salaryP));
                }
            }

            var mail = list.Where(p => p.SalaryP > salary).Select(p => p.Email);
            Console.WriteLine("Email of people whose salary is more than " + salary + ": ");
            foreach (string email in mail)
            {
                Console.WriteLine(email);
            }

            var startsM = list.Where(p => p.Name[0] == 'M').Sum(p => p.SalaryP);
            Console.WriteLine("Sum of salary of people whose name starts with 'M': " + startsM);
        }
    }
}