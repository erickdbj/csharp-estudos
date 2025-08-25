using System;

namespace tryCatch
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                int n1 = int.Parse(Console.ReadLine());
                int n2 = int.Parse(Console.ReadLine());

                int result = n1 / n2;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException) //Estava Exception
            {
                Console.WriteLine("Divison by zero is not allowed");
            }
            catch (FormatException e)
            {
                Console.WriteLine("Format Error! " + e.Message);
            }

            
        }
    }
}