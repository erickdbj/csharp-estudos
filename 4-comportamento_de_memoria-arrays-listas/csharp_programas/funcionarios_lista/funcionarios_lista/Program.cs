using System;
using System.Collections.Generic;

namespace funcionarios_lista
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            Console.WriteLine("Quantos funcionarios serao registrados? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Funcionario: #" + (i+1));

                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("Salario: ");
                double salario = double.Parse(Console.ReadLine());

                employees.Add(new Employee(id, nome, salario));
            }

            Console.Write("Digite o id do funcionario que ira ganhar aumento: ");
            int searchId = int.Parse(Console.ReadLine());

            Employee emp = employees.Find(x => x.Id == searchId);

            if (emp != null)
            {
                Console.WriteLine("Digite o valor de porcentagem que o funcionario ira receber de aumento: ");
                double percente = double.Parse(Console.ReadLine());
                emp.increaseSalary(percente);
            }
            else
            {
                Console.WriteLine("Id não existe!");
            }

            Console.WriteLine("Lista atualizada: ");
            foreach (Employee obj in employees)
            {
                Console.WriteLine(obj);
            }
        }
    }
}