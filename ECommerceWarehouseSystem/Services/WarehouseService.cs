using System;
using ECommerceWarehouseSystem.DataStructures;
using ECommerceWarehouseSystem.Models;

namespace ECommerceWarehouseSystem.Services
{
    /// <summary>
    /// Connects the five custom ADTs and holds the business logic.
    ///   Set            : unique SKU registry
    ///   Map            : SKU -> Product and Order ID -> Order
    ///   Queue          : standard packaging line (FIFO)
    ///   Priority Queue : express / VIP dispatch (min-heap)
    ///   Stack          : truck loading stack and status history log (LIFO)
    /// Program.cs only handles the menu; every rule lives here.
    /// </summary>
    public class WarehouseService
    {
        private readonly CustomSet<string> _skuRegistry = new CustomSet<string>();
        private readonly CustomMap<string, Product> _products = new CustomMap<string, Product>();
        private readonly CustomMap<int, Order> _orders = new CustomMap<int, Order>();
        private readonly CustomQueue<int> _standardLine = new CustomQueue<int>();
        private readonly CustomPriorityQueue<int> _expressLine = new CustomPriorityQueue<int>();
        private readonly CustomStack<int> _truck;
        private readonly CustomStack<string> _history = new CustomStack<string>();

        private int _nextOrderId = 1001;
        private int _nextCustomerNumber = 1;

        public WarehouseService() : this(20)
        {
        }

        public WarehouseService(int truckCapacity)
        {
            _truck = new CustomStack<int>(truckCapacity);
            SeedSampleData();
        }

        // ---------- read-only counters for the menu header ----------

        public int ProductCount { get { return _products.Count; } }
        public int OrderCount { get { return _orders.Count; } }
        public int StandardLineCount { get { return _standardLine.Count; } }
        public int ExpressLineCount { get { return _expressLine.Count; } }
        public int TruckCount { get { return _truck.Count; } }
        public int TruckCapacity { get { return _truck.MaxCapacity; } }

        // ---------- Set + Map: products (menu 1, 2, 13) ----------

        public OperationResult RegisterProduct(string sku, string name, decimal price, int quantity)
        {
            string key = NormalizeSku(sku);

            if (key.Length == 0)
            {
                return OperationResult.Fail("SKU cannot be empty.");
            }

            if (IsBlank(name))
            {
                return OperationResult.Fail("Product name cannot be empty.");
            }

            if (price <= 0)
            {
                return OperationResult.Fail("Price must be greater than zero.");
            }

            if (quantity < 0)
            {
                return OperationResult.Fail("Quantity cannot be negative.");
            }

            // The Set guards the catalog: a duplicate SKU is rejected before anything is stored.
            if (!_skuRegistry.Add(key))
            {
                return OperationResult.Fail("SKU " + key + " already exists. Duplicate SKUs are not allowed.");
            }

            _products.Insert(key, new Product(key, name.Trim(), price, quantity));
            LogEvent("Product " + key + " registered");
            return OperationResult.Ok("Product " + key + " registered.");
        }

        public Product[] GetProducts()
        {
            Product[] products = _products.GetValues();
            for (int i = 1; i < products.Length; i++)      // insertion sort by SKU
            {
                Product current = products[i];
                int j = i - 1;
                while (j >= 0 && string.CompareOrdinal(products[j].Sku, current.Sku) > 0)
                {
                    products[j + 1] = products[j];
                    j--;
                }

                products[j + 1] = current;
            }

            return products;
        }

        public bool SkuExists(string sku)
        {
            return _skuRegistry.Contains(NormalizeSku(sku));
        }

        /// <summary>Adds a catalog SKU code to the registry without creating a product (menu 13).</summary>
        public OperationResult AddSkuToRegistry(string sku)
        {
            string key = NormalizeSku(sku);
            if (key.Length == 0)
            {
                return OperationResult.Fail("SKU cannot be empty.");
            }

            if (!_skuRegistry.Add(key))
            {
                return OperationResult.Fail("SKU " + key + " is already in the registry.");
            }

            return OperationResult.Ok("SKU " + key + " added to the registry.");
        }

        /// <summary>Removes a SKU from the registry. A SKU that belongs to a product cannot be removed.</summary>
        public OperationResult RemoveSkuFromRegistry(string sku)
        {
            string key = NormalizeSku(sku);
            if (_products.ContainsKey(key))
            {
                return OperationResult.Fail("SKU " + key + " belongs to a registered product and cannot be removed.");
            }

            if (!_skuRegistry.Remove(key))
            {
                return OperationResult.Fail("SKU " + key + " is not in the registry.");
            }

            return OperationResult.Ok("SKU " + key + " removed from the registry.");
        }

        public string[] GetSkuRegistry()
        {
            return _skuRegistry.ToArray();
        }

        /// <summary>
        /// Compares the registry with a supplier catalog (comma separated SKUs).
        /// operation: 1 = Union, 2 = Intersection, 3 = Difference (registry minus supplier),
        ///            4 = Difference (supplier minus registry).
        /// </summary>
        public string[] CompareWithSupplier(string supplierCsv, int operation)
        {
            CustomSet<string> supplier = new CustomSet<string>();
            if (supplierCsv != null)
            {
                string[] tokens = supplierCsv.Split(',');
                for (int i = 0; i < tokens.Length; i++)
                {
                    string code = NormalizeSku(tokens[i]);
                    if (code.Length > 0)
                    {
                        supplier.Add(code);
                    }
                }
            }

            CustomSet<string> result;
            if (operation == 1)
            {
                result = _skuRegistry.Union(supplier);
            }
            else if (operation == 2)
            {
                result = _skuRegistry.Intersection(supplier);
            }
            else if (operation == 3)
            {
                result = _skuRegistry.Difference(supplier);
            }
            else
            {
                result = supplier.Difference(_skuRegistry);
            }

            return result.ToArray();
        }

        // ---------- Map: orders (menu 3, 4, 11, 12) ----------

        public OperationResult PlaceOrder(string customerName, string address, string contact,
                                          string sku, int quantity, int priorityLevel, out int orderId)
        {
            orderId = 0;

            if (IsBlank(customerName) || IsBlank(address))
            {
                return OperationResult.Fail("Customer name and shipping address are required.");
            }

            string key = NormalizeSku(sku);
            Product product;
            if (!_products.TryGet(key, out product))
            {
                return OperationResult.Fail("SKU " + key + " is not a registered product.");
            }

            if (quantity <= 0)
            {
                return OperationResult.Fail("Quantity must be greater than zero.");
            }

            if (priorityLevel < Order.Vip || priorityLevel > Order.Standard)
            {
                return OperationResult.Fail("Priority must be 1 (VIP), 2 (Express) or 3 (Standard).");
            }

            if (!product.RemoveStock(quantity))
            {
                return OperationResult.Fail("Not enough stock for " + key + ". Available: " + product.Quantity + ".");
            }

            Customer customer = new Customer("C-" + _nextCustomerNumber, customerName.Trim(), address.Trim(),
                                             contact == null ? "" : contact.Trim());
            _nextCustomerNumber++;

            Order order = new Order(_nextOrderId, customer, key, quantity, priorityLevel);
            _nextOrderId++;
            _orders.Insert(order.OrderId, order);

            orderId = order.OrderId;
            LogEvent("Order " + order.OrderId + " registered");
            return OperationResult.Ok("Order " + order.OrderId + " registered (" + order.PriorityName + ").");
        }

        public bool TryFindOrder(int orderId, out Order order)
        {
            return _orders.TryGet(orderId, out order);
        }

        public Order[] GetAllOrders()
        {
            Order[] orders = _orders.GetValues();
            for (int i = 1; i < orders.Length; i++)        // insertion sort by Order ID
            {
                Order current = orders[i];
                int j = i - 1;
                while (j >= 0 && orders[j].OrderId > current.OrderId)
                {
                    orders[j + 1] = orders[j];
                    j--;
                }

                orders[j + 1] = current;
            }

            return orders;
        }

        public OperationResult CancelOrder(int orderId)
        {
            Order order;
            if (!_orders.TryGet(orderId, out order))
            {
                return OperationResult.Fail("Order " + orderId + " was not found.");
            }

            if (order.Status == Order.StatusLoaded)
            {
                return OperationResult.Fail("Order " + orderId + " is already on the truck. Unload it first.");
            }

            order.SetStatus(Order.StatusCancelled);

            Product product;
            if (_products.TryGet(order.ProductSku, out product))
            {
                product.AddStock(order.Quantity);       // put the stock back
            }

            _orders.Remove(orderId);                    // a cancelled order still waiting in a line is skipped later
            LogEvent("Order " + orderId + " cancelled");
            return OperationResult.Ok("Order " + orderId + " cancelled and removed.");
        }

        // ---------- Queue: standard packaging line (menu 5, 6) ----------

        public OperationResult EnqueueStandard(int orderId)
        {
            Order order;
            if (!_orders.TryGet(orderId, out order))
            {
                return OperationResult.Fail("Order " + orderId + " was not found.");
            }

            if (order.PriorityLevel != Order.Standard)
            {
                return OperationResult.Fail("Order " + orderId + " is " + order.PriorityName + ". Use the express/VIP line (menu 7).");
            }

            if (order.Status != Order.StatusRegistered)
            {
                return OperationResult.Fail("Order " + orderId + " is already " + order.Status + ".");
            }

            _standardLine.Enqueue(orderId);
            order.SetStatus(Order.StatusQueued);
            LogEvent("Order " + orderId + " queued for packaging");
            return OperationResult.Ok("Order " + orderId + " added to the standard packaging line.");
        }

        public OperationResult PackNextStandard(out int orderId)
        {
            orderId = 0;
            int nextId;
            while (_standardLine.TryDequeue(out nextId))
            {
                Order order;
                if (!_orders.TryGet(nextId, out order))
                {
                    continue;                               // cancelled while waiting: skip it
                }

                order.SetStatus(Order.StatusPacked);
                orderId = nextId;
                LogEvent("Order " + nextId + " packed");
                return OperationResult.Ok("Order " + nextId + " packed.");
            }

            return OperationResult.Fail("The standard packaging line is empty.");
        }

        public int[] GetStandardLine()
        {
            return _standardLine.ToArray();
        }

        // ---------- Priority Queue: express / VIP dispatch (menu 7, 8) ----------

        public OperationResult EnqueueExpress(int orderId)
        {
            Order order;
            if (!_orders.TryGet(orderId, out order))
            {
                return OperationResult.Fail("Order " + orderId + " was not found.");
            }

            if (order.PriorityLevel == Order.Standard)
            {
                return OperationResult.Fail("Order " + orderId + " is Standard. Use the standard packaging line (menu 5).");
            }

            if (order.Status != Order.StatusRegistered)
            {
                return OperationResult.Fail("Order " + orderId + " is already " + order.Status + ".");
            }

            _expressLine.Insert(orderId, order.PriorityLevel);
            order.SetStatus(Order.StatusQueued);
            LogEvent("Order " + orderId + " queued for express dispatch");
            return OperationResult.Ok("Order " + orderId + " added to the express/VIP line (" + order.PriorityName + ").");
        }

        public OperationResult DispatchNextExpress(out int orderId)
        {
            orderId = 0;
            int nextId;
            while (_expressLine.TryExtractMin(out nextId))
            {
                Order order;
                if (!_orders.TryGet(nextId, out order))
                {
                    continue;                               // cancelled while waiting: skip it
                }

                order.SetStatus(Order.StatusPacked);
                orderId = nextId;
                LogEvent("Order " + nextId + " packed (express/VIP)");
                return OperationResult.Ok("Order " + nextId + " (" + order.PriorityName + ") processed and packed.");
            }

            return OperationResult.Fail("The express/VIP line is empty.");
        }

        public int[] GetExpressLine()
        {
            return _expressLine.GetItemsInPriorityOrder();
        }

        // ---------- Stack: truck loading (menu 9) and status history (menu 10) ----------

        public OperationResult LoadOnTruck(int orderId)
        {
            Order order;
            if (!_orders.TryGet(orderId, out order))
            {
                return OperationResult.Fail("Order " + orderId + " was not found.");
            }

            if (order.Status != Order.StatusPacked)
            {
                return OperationResult.Fail("Order " + orderId + " is " + order.Status + ". Only Packed orders can be loaded.");
            }

            if (!_truck.Push(orderId))
            {
                return OperationResult.Fail("The truck is full (" + _truck.MaxCapacity + " packages). Unload one first.");
            }

            order.SetStatus(Order.StatusLoaded);
            LogEvent("Order " + orderId + " loaded");
            return OperationResult.Ok("Order " + orderId + " loaded on the truck.");
        }

        public OperationResult UnloadFromTruck(out int orderId)
        {
            orderId = 0;
            int topId;
            if (!_truck.TryPop(out topId))
            {
                return OperationResult.Fail("The truck is empty. Nothing to unload.");
            }

            orderId = topId;
            Order order;
            if (_orders.TryGet(topId, out order))
            {
                order.SetStatus(Order.StatusPacked);
            }

            LogEvent("Order " + topId + " unloaded");
            return OperationResult.Ok("Order " + topId + " unloaded from the truck.");
        }

        public OperationResult PeekTruck(out int orderId)
        {
            orderId = 0;
            int topId;
            if (!_truck.TryPeek(out topId))
            {
                return OperationResult.Fail("The truck is empty.");
            }

            orderId = topId;
            return OperationResult.Ok("Top of the truck: Order " + topId + ".");
        }

        public int[] GetTruckContents()
        {
            return _truck.ToArray();
        }

        /// <summary>Status events, newest first (the order a stack gives them back).</summary>
        public string[] GetHistoryNewestFirst()
        {
            return _history.ToArray();
        }

        // ---------- helpers ----------

        private void LogEvent(string text)
        {
            _history.Push(text);
        }

        private static string NormalizeSku(string sku)
        {
            if (sku == null)
            {
                return "";
            }

            return sku.Trim().ToUpperInvariant();
        }

        private static bool IsBlank(string text)
        {
            return text == null || text.Trim().Length == 0;
        }

        private void SeedSampleData()
        {
            RegisterProduct("SKU-1001", "Wireless Mouse", 15.99m, 50);
            RegisterProduct("SKU-1002", "Mechanical Keyboard", 49.50m, 30);
            RegisterProduct("SKU-1003", "USB-C Cable", 5.25m, 200);
            RegisterProduct("SKU-1004", "Laptop Stand", 25.00m, 40);
            RegisterProduct("SKU-1005", "HD Webcam", 39.90m, 25);

            int id;
            PlaceOrder("Ana Reyes", "12 Rizal St, Kidapawan City", "09171234567", "SKU-1001", 2, Order.Standard, out id);
            PlaceOrder("Ben Cruz", "45 Quezon Ave, Kidapawan City", "09181234567", "SKU-1003", 10, Order.Standard, out id);
            PlaceOrder("Carla Dela Cruz", "8 Mabini St, Kidapawan City", "09191234567", "SKU-1002", 1, Order.Vip, out id);
            PlaceOrder("Dan Santos", "30 Bonifacio St, Kidapawan City", "09201234567", "SKU-1004", 3, Order.Standard, out id);
            PlaceOrder("Ella Garcia", "5 Luna St, Kidapawan City", "09211234567", "SKU-1005", 1, Order.Express, out id);
            PlaceOrder("Felix Tan", "77 Roxas Blvd, Kidapawan City", "09221234567", "SKU-1003", 5, Order.Vip, out id);
        }
    }
}
