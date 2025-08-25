using System.Data;
using System.Text;
using pedido_pratica.Entities.Enums;

namespace pedido_pratica.Entities
{
    internal class Order
    {

        public DateTime Moment { get; set; }

        public OrderStatus Status { get; set; }

        public Client? Client { get; set; }

        public Product? Product { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public Order() 
        { 
        }

        public Order(DateTime moment, OrderStatus status, Client client)
        {
            Moment = moment;
            Status = status;
            Client = client;
        }

        public void AddItem(OrderItem item)
        {
            Items.Add(item);
        }

        public void RemoveItem(OrderItem item)
        {
            Items.Remove(item);
        }

        public double Total() //Estava colocando argumento
        {
            double sum = 0;

            foreach (OrderItem item2 in Items)
            {
                sum += item2.SubTotal();
            }

            return sum;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("ORDER SUMMARY");
            sb.Append("Order moment: ");
            sb.AppendLine(Moment.ToString()); //.ToString()
            sb.Append("Order Status: ");
            sb.AppendLine(Status.ToString()); //ToString, pois é int
            sb.Append("Client: ");
            sb.Append(Client.Name);
            sb.Append(' ');
            sb.Append(Client.BirthDate.ToString("yyyy/MM/dd - "));
            sb.AppendLine(Client.Email);
            sb.AppendLine("Order items: ");

            Console.WriteLine(Items.Count);

            foreach (OrderItem item in Items)
            {
                sb.Append(item.Product.Name + ", ");
                sb.Append(item.Quantity.ToString() + ", Subntotal: ");
                sb.AppendLine("$" + item.SubTotal().ToString());
            }

            sb.Append("Total price: $");
            sb.AppendLine(Total().ToString());

            return sb.ToString();
        }
    }
}
