namespace ECommerceWarehouseSystem.Models
{
    /// <summary>One customer order. The status can only be changed through SetStatus.</summary>
    public class Order
    {
        // Priority levels (smaller number = served first). Standard orders use the FIFO queue instead.
        public const int Vip = 1;
        public const int Express = 2;
        public const int Standard = 3;

        // Order status values.
        public const string StatusRegistered = "Registered";
        public const string StatusQueued = "Queued";
        public const string StatusPacked = "Packed";
        public const string StatusLoaded = "Loaded";
        public const string StatusCancelled = "Cancelled";

        public int OrderId { get; private set; }
        public Customer Customer { get; private set; }
        public string ProductSku { get; private set; }
        public int Quantity { get; private set; }
        public int PriorityLevel { get; private set; }
        public string Status { get; private set; }

        public Order(int orderId, Customer customer, string productSku, int quantity, int priorityLevel)
        {
            OrderId = orderId;
            Customer = customer;
            ProductSku = productSku;
            Quantity = quantity;
            PriorityLevel = priorityLevel;
            Status = StatusRegistered;
        }

        public void SetStatus(string newStatus)
        {
            Status = newStatus;
        }

        public string PriorityName
        {
            get
            {
                if (PriorityLevel == Vip)
                {
                    return "VIP";
                }

                if (PriorityLevel == Express)
                {
                    return "Express";
                }

                return "Standard";
            }
        }

        public override string ToString()
        {
            return "Order " + OrderId + " | " + Customer.Name + " | " + ProductSku + " x" + Quantity
                   + " | " + PriorityName + " | " + Status;
        }
    }
}
