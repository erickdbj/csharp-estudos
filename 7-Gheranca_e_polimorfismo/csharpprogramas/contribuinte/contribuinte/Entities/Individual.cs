
namespace contribuinte.Entities
{
    internal class Individual : TaxPayer
    {
        public double HealthExpenditures { get; set; }

        public Individual(string? name, double anualIncome, double healthExpenditures)
            : base (name, anualIncome)
        {
            HealthExpenditures = healthExpenditures;
        }

        public override double Tax()
        {
            double sum, med = 0;

            if (AnualIncome < 20000)
            {
                sum = AnualIncome * 0.15;
            }
            else
            {
                sum = AnualIncome * 0.25;
            }

            if (HealthExpenditures > 0)
            {
                med = HealthExpenditures * 0.50;
            }
            else
            {
                med = 0;
            }

            return sum - med;
        }
    }
}
