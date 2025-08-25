using System;
using System.Diagnostics.CodeAnalysis;
using contribuinte.Entities;

namespace contribuinte
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<TaxPayer> list = new List<TaxPayer>();

            Console.Write("Enter the number of tax prayers: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Tax payer #{i} data: ");
                Console.Write("Individual or company (i/c)? ");
                char ch = char.Parse(Console.ReadLine());

                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Anaual income: ");
                double anualIncome = double.Parse(Console.ReadLine());

                if (ch == 'i')
                {
                    Console.Write("Health expenditures: ");
                    double health = double.Parse(Console.ReadLine());

                    list.Add(new Individual(name, anualIncome, health));
                }

                if (ch == 'c')
                {
                    Console.Write("Number of employees: ");
                    int employees = int.Parse(Console.ReadLine());

                    list.Add(new Company(name, anualIncome, employees));
                }
            }

            Console.WriteLine("TAXES PAID: ");
            foreach (TaxPayer taxPayer in list)
            {
                Console.WriteLine(taxPayer.Name + 
                    ": $ " 
                    + taxPayer.Tax().ToString("F2"));
            }

            Console.WriteLine();

            double sum = 0;

            foreach (TaxPayer taxPayer in list)
            {
               sum = sum + taxPayer.Tax();
            }

            Console.WriteLine();
            Console.WriteLine("TOTAL TAXES: $ " + sum);
        }
    }
}