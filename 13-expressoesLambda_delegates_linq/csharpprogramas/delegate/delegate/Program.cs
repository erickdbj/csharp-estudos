using System;
using Course.Services;

namespace delegate1
{
    delegate void BinaryNumericOperation(double n1, double n2);
    internal class Program
    {
        private static void Main(string[] args)
        {
            double a = 10;
            double b = 12;

            BinaryNumericOperation op = CalculationService.ShowSum;
            op += CalculationService.ShowMax;

            //double result = CalculationService.Sum(a, b);
            op.Invoke(a, b);
        }
    }
}