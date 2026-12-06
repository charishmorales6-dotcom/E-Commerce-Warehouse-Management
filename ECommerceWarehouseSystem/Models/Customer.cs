namespace ECommerceWarehouseSystem.Models
{
    /// <summary>Customer and shipping details attached to an order.</summary>
    public class Customer
    {
        public string CustomerId { get; private set; }
        public string Name { get; private set; }
        public string ShippingAddress { get; private set; }
        public string ContactNumber { get; private set; }

        public Customer(string customerId, string name, string shippingAddress, string contactNumber)
        {
            CustomerId = customerId;
            Name = name;
            ShippingAddress = shippingAddress;
            ContactNumber = contactNumber;
        }
    }
}
