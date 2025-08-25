using System.Reflection.Metadata;

namespace funcionarios_lista
{
    internal class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Salary { get; set; }

        public Employee(int id, string nome, double salario) { 
            Id = id;
            Name = nome;
            Salary = salario;
        }

        public void increaseSalary(double percentage)
        {
            Salary += Salary * (percentage / 100);
        }

        public override string ToString()
        {
            return $"{Id}, {Name}, {Salary.ToString("F2")}";
        }
    }
}
