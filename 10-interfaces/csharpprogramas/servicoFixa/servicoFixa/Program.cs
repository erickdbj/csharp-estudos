using System;
using System.Globalization;
using servicoFixa.Entities;
using servicoFixa.Services;

namespace servicoFixa
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter contract data: ");
            Console.Write("Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Date (MM/dd/yyyy): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            Console.Write("Contract value: ");
            double amount = double.Parse(Console.ReadLine());

            Console.Write("Enter number of installments: ");
            int months = int.Parse(Console.ReadLine());

            Contract contract = new Contract(number, date, amount);

            ContractService contractService = new ContractService(new PaypalService());

            contractService.ProcessContract(contract, months);
        }
    }
}