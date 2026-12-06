namespace ECommerceWarehouseSystem.Models
{
    /// <summary>A product sold by the shop. Fields can only be changed through the methods below.</summary>
    public class Product
    {
        public string Sku { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public Product(string sku, string name, decimal price, int quantity)
        {
            Sku = sku;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        /// <summary>Takes stock out. Returns false (and changes nothing) if there is not enough stock.</summary>
        public bool RemoveStock(int amount)
        {
            if (amount <= 0 || amount > Quantity)
            {
                return false;
            }

            Quantity -= amount;
            return true;
        }

        public void AddStock(int amount)
        {
            if (amount > 0)
            {
                Quantity += amount;
            }
        }

        public override string ToString()
        {
            return Sku + " | " + Name + " | " + Price.ToString("0.00") + " | stock: " + Quantity;
        }
    }
}
