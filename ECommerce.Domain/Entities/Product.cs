namespace ECommerce.Domain.Entities
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!;
        public decimal Price { get; private set; }
        public int Stock { get; private set; }

        // Constructor cho EF Core
        protected Product() { }

        public Product(string name, decimal price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
        }

        // Business logic
        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Quantity must be greater than zero");

            if (Stock < quantity)
                throw new Exception("Not enough stock");

            Stock -= quantity;
        }
    }
}
