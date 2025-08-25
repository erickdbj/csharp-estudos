

namespace emailCsv.Entities
{
    internal class Infos
    {
        public string? Name { get; set; }
        public string? Email { get; set; }  
        public double SalaryP { get; set; }
        public Infos(string? name, string? email, double salaryP)
        {
            Name = name;
            Email = email;
            SalaryP = salaryP;
        }
    }
}
