using System;
using ECommerceWarehouseSystem.Diagnostics;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.Services;

namespace ECommerceWarehouseSystem
{
    /// <summary>Console menu only: reads input, calls WarehouseService, prints results. No business rules here.</summary>
    internal static class Program
    {
        private static readonly WarehouseService Service = new WarehouseService();

        private static void Main()
        {
            bool running = true;
            while (running)
            {
                PrintMenu();
                string choice = Prompt("Choose an option: ");

                switch (choice)
                {
                    case "1": RegisterProductMenu(); break;
                    case "2": ViewProducts(); break;
                    case "3": PlaceOrderMenu(); break;
                    case "4": LookUpOrder(); break;
                    case "5": EnqueueStandardMenu(); break;
                    case "6": PackNextStandardMenu(); break;
                    case "7": EnqueueExpressMenu(); break;
                    case "8": DispatchExpressMenu(); break;
                    case "9": TruckMenu(); break;
                    case "10": ShowHistory(); break;
                    case "11": CancelOrderMenu(); break;
                    case "12": ListOrders(); break;
                    case "13": SkuRegistryMenu(); break;
                    case "14": SelfTests.Run(); break;
                    case "15": Profiler.Run(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Invalid option. Please enter a number from the menu."); break;
                }

                if (running)
                {
                    Prompt("\nPress Enter to continue...");
                }
            }

            Console.WriteLine("Goodbye!");
        }

        private static void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("==============================================================");
            Console.WriteLine("  E-COMMERCE ORDER FULFILLMENT & WAREHOUSE LOGISTICS SYSTEM");
            Console.WriteLine("==============================================================");
            Console.WriteLine("  Products: " + Service.ProductCount + "   Orders: " + Service.OrderCount
                              + "   Standard line: " + Service.StandardLineCount
                              + "   Express/VIP line: " + Service.ExpressLineCount
                              + "   Truck: " + Service.TruckCount + "/" + Service.TruckCapacity);
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine("   1. Register product (SKU Set)");
            Console.WriteLine("   2. View products");
            Console.WriteLine("   3. Place a new order (Map)");
            Console.WriteLine("   4. Look up an order by ID (Map)");
            Console.WriteLine("   5. Add order to standard packaging line (Queue)");
            Console.WriteLine("   6. Pack next standard order (Queue)");
            Console.WriteLine("   7. Add order to express/VIP line (Priority Queue)");
            Console.WriteLine("   8. Process next express/VIP order (Priority Queue)");
            Console.WriteLine("   9. Truck loading: load / unload / peek (Stack)");
            Console.WriteLine("  10. Order status history, newest first (Stack)");
            Console.WriteLine("  11. Cancel an order (Map)");
            Console.WriteLine("  12. List all orders (Map)");
            Console.WriteLine("  13. SKU registry and supplier comparison (Set)");
            Console.WriteLine("  14. Run built-in boundary tests");
            Console.WriteLine("  15. Run performance profiling");
            Console.WriteLine("   0. Exit");
            Console.WriteLine("--------------------------------------------------------------");
        }

        // ---------------- menu actions ----------------

        private static void RegisterProductMenu()
        {
            string sku = Prompt("SKU (e.g. SKU-1006): ");
            string name = Prompt("Product name: ");
            decimal price;
            if (!TryReadDecimal("Price: ", out price)) { return; }
            int quantity;
            if (!TryReadInt("Quantity in stock: ", out quantity)) { return; }

            Print(Service.RegisterProduct(sku, name, price, quantity));
        }

        private static void ViewProducts()
        {
            Product[] products = Service.GetProducts();
            if (products.Length == 0)
            {
                Console.WriteLine("No products registered.");
                return;
            }

            Console.WriteLine("SKU        | Name                 | Price   | Stock");
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine(products[i].Sku.PadRight(10) + " | " + products[i].Name.PadRight(20) + " | "
                                  + products[i].Price.ToString("0.00").PadLeft(7) + " | " + products[i].Quantity);
            }
        }

        private static void PlaceOrderMenu()
        {
            string name = Prompt("Customer name: ");
            string address = Prompt("Shipping address: ");
            string contact = Prompt("Contact number: ");
            string sku = Prompt("Product SKU: ");
            int quantity;
            if (!TryReadInt("Quantity: ", out quantity)) { return; }
            int priority;
            if (!TryReadInt("Priority (1 = VIP, 2 = Express, 3 = Standard): ", out priority)) { return; }

            int orderId;
            Print(Service.PlaceOrder(name, address, contact, sku, quantity, priority, out orderId));
        }

        private static void LookUpOrder()
        {
            int id;
            if (!TryReadInt("Order ID: ", out id)) { return; }

            Order order;
            if (!Service.TryFindOrder(id, out order))
            {
                Console.WriteLine("Order " + id + " was not found.");
                return;
            }

            PrintOrderDetails(order);
        }

        private static void EnqueueStandardMenu()
        {
            int id;
            if (!TryReadInt("Order ID to add to the standard line: ", out id)) { return; }
            Print(Service.EnqueueStandard(id));
            PrintLine("Standard line (front first)", Service.GetStandardLine());
        }

        private static void PackNextStandardMenu()
        {
            int id;
            Print(Service.PackNextStandard(out id));
        }

        private static void EnqueueExpressMenu()
        {
            int id;
            if (!TryReadInt("Order ID to add to the express/VIP line: ", out id)) { return; }
            Print(Service.EnqueueExpress(id));
            PrintLine("Express/VIP line (served first to last)", Service.GetExpressLine());
        }

        private static void DispatchExpressMenu()
        {
            int id;
            Print(Service.DispatchNextExpress(out id));
        }

        private static void TruckMenu()
        {
            Console.WriteLine("  a. Load a packed order onto the truck");
            Console.WriteLine("  b. Unload the top package");
            Console.WriteLine("  c. Peek at the top package");
            Console.WriteLine("  d. Show truck contents (top first)");
            string choice = Prompt("Choose a-d: ").ToLowerInvariant();
            int id;

            if (choice == "a")
            {
                if (!TryReadInt("Order ID to load: ", out id)) { return; }
                Print(Service.LoadOnTruck(id));
            }
            else if (choice == "b")
            {
                Print(Service.UnloadFromTruck(out id));
            }
            else if (choice == "c")
            {
                Print(Service.PeekTruck(out id));
            }
            else if (choice == "d")
            {
                PrintLine("Truck (top first)", Service.GetTruckContents());
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        private static void ShowHistory()
        {
            string[] events = Service.GetHistoryNewestFirst();
            if (events.Length == 0)
            {
                Console.WriteLine("No status events yet.");
                return;
            }

            Console.WriteLine("Status history (newest first):");
            for (int i = 0; i < events.Length; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + events[i]);
            }
        }

        private static void CancelOrderMenu()
        {
            int id;
            if (!TryReadInt("Order ID to cancel: ", out id)) { return; }
            Print(Service.CancelOrder(id));
        }

        private static void ListOrders()
        {
            Order[] orders = Service.GetAllOrders();
            if (orders.Length == 0)
            {
                Console.WriteLine("No orders.");
                return;
            }

            for (int i = 0; i < orders.Length; i++)
            {
                Console.WriteLine(orders[i].ToString());
            }
        }

        private static void SkuRegistryMenu()
        {
            Console.WriteLine("  a. Add a SKU to the registry");
            Console.WriteLine("  b. Remove a SKU from the registry");
            Console.WriteLine("  c. Check if a SKU exists");
            Console.WriteLine("  d. Show all SKUs");
            Console.WriteLine("  e. Compare with a supplier catalog (Union / Intersection / Difference)");
            string choice = Prompt("Choose a-e: ").ToLowerInvariant();

            if (choice == "a")
            {
                Print(Service.AddSkuToRegistry(Prompt("SKU: ")));
            }
            else if (choice == "b")
            {
                Print(Service.RemoveSkuFromRegistry(Prompt("SKU: ")));
            }
            else if (choice == "c")
            {
                string sku = Prompt("SKU: ");
                Console.WriteLine(Service.SkuExists(sku) ? "That SKU exists." : "That SKU does not exist.");
            }
            else if (choice == "d")
            {
                PrintLine("SKU registry", Service.GetSkuRegistry());
            }
            else if (choice == "e")
            {
                string csv = Prompt("Supplier SKUs (comma separated, e.g. SKU-1001,SKU-2001): ");
                PrintLine("Union (everything)", Service.CompareWithSupplier(csv, 1));
                PrintLine("Intersection (in both)", Service.CompareWithSupplier(csv, 2));
                PrintLine("Difference (ours, not supplier's)", Service.CompareWithSupplier(csv, 3));
                PrintLine("Difference (supplier's, not ours = missing products)", Service.CompareWithSupplier(csv, 4));
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        // ---------------- input and output helpers ----------------

        private static string Prompt(string text)
        {
            Console.Write(text);
            string line = Console.ReadLine();
            if (line == null)
            {
                return "0";         // input stream closed: behave like Exit
            }

            return line.Trim();
        }

        private static bool TryReadInt(string text, out int value)
        {
            string input = Prompt(text);
            if (int.TryParse(input, out value))
            {
                return true;
            }

            Console.WriteLine("Invalid number: \"" + input + "\". Please enter a whole number.");
            return false;
        }

        private static bool TryReadDecimal(string text, out decimal value)
        {
            string input = Prompt(text);
            if (decimal.TryParse(input, out value))
            {
                return true;
            }

            Console.WriteLine("Invalid amount: \"" + input + "\".");
            return false;
        }

        private static void Print(OperationResult result)
        {
            Console.WriteLine((result.Success ? "[OK] " : "[!] ") + result.Message);
        }

        private static void PrintLine(string title, int[] values)
        {
            string text = "";
            for (int i = 0; i < values.Length; i++)
            {
                text += (i == 0 ? "" : ", ") + values[i];
            }

            Console.WriteLine(title + ": " + (values.Length == 0 ? "(empty)" : text));
        }

        private static void PrintLine(string title, string[] values)
        {
            string text = "";
            for (int i = 0; i < values.Length; i++)
            {
                text += (i == 0 ? "" : ", ") + values[i];
            }

            Console.WriteLine(title + ": " + (values.Length == 0 ? "(none)" : text));
        }

        private static void PrintOrderDetails(Order order)
        {
            Console.WriteLine("Order ID   : " + order.OrderId);
            Console.WriteLine("Customer   : " + order.Customer.Name + " (" + order.Customer.CustomerId + ")");
            Console.WriteLine("Address    : " + order.Customer.ShippingAddress);
            Console.WriteLine("Contact    : " + order.Customer.ContactNumber);
            Console.WriteLine("Product    : " + order.ProductSku + " x" + order.Quantity);
            Console.WriteLine("Priority   : " + order.PriorityName);
            Console.WriteLine("Status     : " + order.Status);
        }
    }
}
