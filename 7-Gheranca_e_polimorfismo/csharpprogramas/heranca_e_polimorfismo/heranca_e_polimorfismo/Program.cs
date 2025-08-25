using System;
using heranca_e_polimorfismo.Entities;

namespace heranca_e_polimorfismo
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<Account> list = new List<Account>();

            list.Add(new SavingsAccount(1001, "Alex", 500, 0.01));
            list.Add(new BussinesAccount(1002, "Maria", 500, 400));
            list.Add(new SavingsAccount(1003, "Bob", 500, 0.01));
            list.Add(new BussinesAccount(1004, "Ana", 500, 500));

            double sum = 0;

            foreach (Account acc in list)
            {
                sum += acc.Balance;
            }

            Console.WriteLine("Total balance: " + sum.ToString("F2"));

            foreach (Account acc in list)
            {
                acc.WithDraw(10);
            }

            foreach (Account acc in list)
            {
                Console.WriteLine("Upated balance for account: " 
                    + acc.Number + ": "
                    + acc.Balance.ToString("F2"));
            }
        }
    }
}