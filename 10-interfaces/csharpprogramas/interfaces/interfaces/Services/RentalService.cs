using interfaces.Entities;

namespace interfaces.Services
{
    internal class RentalService
    {
        public double PricePerHour { get; private set; }
        public double PricePerDay { get; private set; }

        //private BrazilTaxService _brazil = new BrazilTaxService();
        private ITaxService _TaxService;

        public RentalService(double pricePerHour, double pricePerDay, ITaxService taxService)
        {
            PricePerHour = pricePerHour;
            PricePerDay = pricePerDay;
            _TaxService = taxService;
        }

        public void ProcessInvoice(CarRental carRental)
        {

            TimeSpan duration = carRental.Finish.Subtract(carRental.Start);//Subtrai

            double basicPayment = 0;

            if (duration.TotalHours <= 12) //Pegamos a duraçao no total de horas (ignorando os dias e etc...)
            {
                basicPayment = PricePerHour * Math.Ceiling(duration.TotalHours);//Arredonda pra cima
            }
            else
            {
                basicPayment = PricePerDay * Math.Ceiling(duration.TotalDays);//Pegamos o total de dias e apenas dias.
            }

            double tax = _TaxService.Tax(basicPayment);//calculando imposto baseado no pagamento basico que acabamos de gerar

            carRental.Invoice = new Invoice(basicPayment, tax);

            Console.WriteLine("INVOICE: ");
            Console.WriteLine(carRental.Invoice);
        }
    }
}
