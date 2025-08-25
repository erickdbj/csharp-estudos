using System;
using servicoFixa.Entities;

namespace servicoFixa.Services
{
    internal class ContractService
    {

        private OnlinePaymentService _PaypalService;

        public ContractService(OnlinePaymentService paypalService)
        {
            _PaypalService = paypalService;
        }

        public void ProcessContract(Contract contract, int months)
        {
            for (int i = 1; i <= months; i++)
            {
                DateTime totalInstallment = contract.Date.AddMonths(i);

                double value = contract.TotalValue / months;

                double interestValue = value + _PaypalService.Interest(value, i);

                double totalValue = interestValue + _PaypalService.PaymentFee(interestValue);

                contract.Installment = new Installment(totalInstallment, totalValue);

                contract.installmentList.Add(contract.Installment);
            }

            Console.WriteLine(contract);
        }
    }
}
