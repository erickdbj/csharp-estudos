using System;
using pedido_pratica.Entities;
using pedido_pratica.Entities.Enums;

namespace pedido_pratica
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter cliente data: ");
            
            Console.Write("Name: ");
            string nome = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Birth date (MM/DD/YYYY): ");
            DateTime date = DateTime.Parse(Console.ReadLine());

            Client cliente = new Client(nome, email, date);

            Console.WriteLine("Enter order data: ");

            Console.Write("Status: ");
            OrderStatus status = Enum.Parse<OrderStatus>(Console.ReadLine());

            Console.Write("How many items to this order? ");
            int n = int.Parse(Console.ReadLine());

            //PRECISEI DE AJUDA, ESTAVA COLOCANDO DENTRO DO LOOP E RESETANDO
            Order order = new Order(DateTime.Now, status, cliente);

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Enter #{i} item data: ");

                Console.Write("Product name: ");
                string product = Console.ReadLine();

                Console.Write("Product price: ");
                double price = double.Parse(Console.ReadLine());

                Console.Write("Quantity: ");
                int quantity = int.Parse(Console.ReadLine());

                Product product1 = new Product(product, price);
                OrderItem item1 = new OrderItem(product1, quantity, price);

                order.AddItem(item1);
            }

            Console.WriteLine(order);

        }
    }
}