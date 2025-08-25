

using System.Text;
using servicoFixa.Services;

namespace servicoFixa.Entities
{
    internal class Contract
    {
        public int Number { get; set; }
        public DateTime Date { get; set; }
        public double TotalValue { get; set; }
        public Installment Installment { get; set; }
        public List<Installment> installmentList { get; set; } = new List<Installment>();

        public Contract (int number, DateTime date, double totalValue)
        {
            Number = number;
            Date = date;
            TotalValue = totalValue;
        }

        public void AddInstallments(Installment installment)
        {
            installmentList.Add(installment);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Installments: ");
            foreach (Installment installment in installmentList)
            {
                sb.Append(installment.DueDate.ToString() + " - ");
                sb.AppendLine(installment.Amount.ToString("F2"));
            }

            return sb.ToString();
        }
    }
}
