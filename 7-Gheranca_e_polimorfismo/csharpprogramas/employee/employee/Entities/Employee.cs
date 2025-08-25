namespace employee.Entities
{
    internal class Employee
    {
        public string? Name { get; set; }
        public int Hours { get; set; }
        public double ValuePerHour { get; set; }

        public Employee()
        {

        }

        public Employee(string? name, int hours, double valuePerHour)
        {
            Name = name;
            Hours = hours;
            ValuePerHour = valuePerHour;
        }

        //Virtual = Libera a operaçao de pagamento para que ela possa ser sobrescrita.
        public virtual double Payment()
        {
            return ValuePerHour * Hours;
        }
    }
}
