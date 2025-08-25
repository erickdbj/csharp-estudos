namespace pedido_pratica.Entities
{
    internal class OrderItem
    {

        public int Quantity { get; set; }

        public double Price { get; set; }

        public Product? Product { get; set; }   

        public OrderItem()
        {

        }

        public OrderItem(Product product, int quantity, double price)
        {
            Product = product; //PRECISEI DE AJUDA (NAO LEMBRAVA)
            Quantity = quantity;
            Price = price;
        }

        public double SubTotal() //ESTAVA COLOCANDO ARGUMENTO
        {
            return Quantity * Price;
        }
    }
}
