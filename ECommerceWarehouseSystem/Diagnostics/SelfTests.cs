using System;
using ECommerceWarehouseSystem.DataStructures;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.Services;

namespace ECommerceWarehouseSystem.Diagnostics
{
    /// <summary>
    /// Built-in boundary tests (menu option 14). Each check prints PASS or FAIL.
    /// The same test IDs appear in the Debugging and Testing Log document.
    /// </summary>
    internal static class SelfTests
    {
        private static int _passed;
        private static int _failed;

        public static void Run()
        {
            _passed = 0;
            _failed = 0;
            Console.WriteLine();
            Console.WriteLine("Running built-in boundary tests...");
            Console.WriteLine("--------------------------------------------------------------");

            Check("S-01", "Stack: Pop() on a new empty stack", () =>
            {
                try { new CustomStack<int>().Pop(); return false; } catch (InvalidOperationException) { return true; }
            });

            Check("S-02", "Stack: TryPop() on a new empty stack", () =>
            {
                int v; return !new CustomStack<int>().TryPop(out v);
            });

            Check("S-03", "Stack: Peek() on a new empty stack", () =>
            {
                try { new CustomStack<int>().Peek(); return false; } catch (InvalidOperationException) { return true; }
            });

            Check("S-04", "Stack: Push 1, 2, 3 then Pop three times", () =>
            {
                CustomStack<int> s = new CustomStack<int>(); s.Push(1); s.Push(2); s.Push(3);
     return s.Pop() == 3 && s.Pop() == 2 && s.Pop() == 1 && s.IsEmpty;
            });

            Check("S-05", "Stack: Push 5 then Peek()", () =>
            {
                CustomStack<int> s = new CustomStack<int>(); s.Push(5); return s.Peek() == 5 && s.Count == 1;
            });

            Check("S-06", "Stack: Capacity 2: Push three items", () =>
            {
                CustomStack<int> s = new CustomStack<int>(2); bool a = s.Push(1); bool b = s.Push(2); bool c = s.Push(3);
     return a && b && !c && s.Count == 2;
            });

            Check("S-07", "Stack: Push 100 items then pop all", () =>
            {
                CustomStack<int> s = new CustomStack<int>(); for (int i = 1; i <= 100; i++) { s.Push(i); }
     for (int i = 100; i >= 1; i--) { if (s.Pop() != i) { return false; } } return s.IsEmpty;
            });

            Check("S-08", "Stack: Change the array returned by ToArray()", () =>
            {
                CustomStack<int> s = new CustomStack<int>(); s.Push(1); int[] copy = s.ToArray(); copy[0] = 99; return s.Peek() == 1;
            });

            Check("Q-01", "Queue: Dequeue() on a new empty queue", () =>
            {
                try { new CustomQueue<int>().Dequeue(); return false; } catch (InvalidOperationException) { return true; }
            });

            Check("Q-02", "Queue: TryDequeue() on a new empty queue", () =>
            {
                int v; return !new CustomQueue<int>().TryDequeue(out v);
            });

            Check("Q-03", "Queue: Enqueue 1, 2, 3 then Dequeue three times", () =>
            {
                CustomQueue<int> q = new CustomQueue<int>(); q.Enqueue(1); q.Enqueue(2); q.Enqueue(3);
     return q.Dequeue() == 1 && q.Dequeue() == 2 && q.Dequeue() == 3 && q.IsEmpty;
            });

            Check("Q-04", "Queue: Enqueue 20, Dequeue 10, Enqueue 20 more, then Dequeue all", () =>
            {
                CustomQueue<int> q = new CustomQueue<int>(); for (int i = 1; i <= 20; i++) { q.Enqueue(i); }
     for (int i = 1; i <= 10; i++) { q.Dequeue(); } for (int i = 21; i <= 40; i++) { q.Enqueue(i); }
     for (int i = 11; i <= 40; i++) { if (q.Dequeue() != i) { return false; } } return q.IsEmpty;
            });

            Check("Q-05", "Queue: Enqueue 7 then Peek()", () =>
            {
                CustomQueue<int> q = new CustomQueue<int>(); q.Enqueue(7); return q.Peek() == 7 && q.Count == 1;
            });

            Check("Q-06", "Queue: Change the array returned by ToArray()", () =>
            {
                CustomQueue<int> q = new CustomQueue<int>(); q.Enqueue(1); int[] copy = q.ToArray(); copy[0] = 99; return q.Peek() == 1;
            });

            Check("P-01", "Priority Queue: ExtractMin() on a new empty queue", () =>
            {
                try { new CustomPriorityQueue<int>().ExtractMin(); return false; } catch (InvalidOperationException) { return true; }
            });

            Check("P-02", "Priority Queue: TryExtractMin() on a new empty queue", () =>
            {
                int v; return !new CustomPriorityQueue<int>().TryExtractMin(out v);
            });

            Check("P-03", "Priority Queue: Insert (A, level 3), (B, level 1), (C, level 2) then extract all", () =>
            {
                CustomPriorityQueue<string> p = new CustomPriorityQueue<string>(); p.Insert("A", 3); p.Insert("B", 1); p.Insert("C", 2);
     return p.ExtractMin() == "B" && p.ExtractMin() == "C" && p.ExtractMin() == "A";
            });

            Check("P-04", "Priority Queue: Insert X, Y, Z all with level 1", () =>
            {
                CustomPriorityQueue<string> p = new CustomPriorityQueue<string>(); p.Insert("X", 1); p.Insert("Y", 1); p.Insert("Z", 1);
     return p.ExtractMin() == "X" && p.ExtractMin() == "Y" && p.ExtractMin() == "Z";
            });

            Check("P-05", "Priority Queue: Insert 1000 items with priorities 1000 down to 1, then extract all", () =>
            {
                CustomPriorityQueue<int> p = new CustomPriorityQueue<int>(); for (int i = 1000; i >= 1; i--) { p.Insert(i, i); }
     for (int i = 1; i <= 1000; i++) { if (p.ExtractMin() != i) { return false; } } return p.IsEmpty;
            });

            Check("P-06", "Priority Queue: Repeat P-03 and P-05 with UseRecursiveSift = true", () =>
            {
                CustomPriorityQueue<int> p = new CustomPriorityQueue<int>(); p.UseRecursiveSift = true;
     for (int i = 1000; i >= 1; i--) { p.Insert(i, i); }
     for (int i = 1; i <= 1000; i++) { if (p.ExtractMin() != i) { return false; } } return p.IsEmpty;
            });

            Check("P-07", "Priority Queue: Call GetItemsInPriorityOrder() on a queue with 3 items", () =>
            {
                CustomPriorityQueue<int> p = new CustomPriorityQueue<int>(); p.Insert(30, 3); p.Insert(10, 1); p.Insert(20, 2);
     int[] order = p.GetItemsInPriorityOrder(); return order.Length == 3 && order[0] == 10 && order[1] == 20 && order[2] == 30 && p.Count == 3;
            });

            Check("E-01", "Set: Add the same SKU twice", () =>
            {
                CustomSet<string> s = new CustomSet<string>(); bool a = s.Add("SKU-1"); bool b = s.Add("SKU-1"); return a && !b && s.Count == 1;
            });

            Check("E-02", "Set: Contains() on a SKU that was never added", () =>
            {
                return !new CustomSet<string>().Contains("SKU-9");
            });

            Check("E-03", "Set: Remove() on a SKU that was never added", () =>
            {
                CustomSet<string> s = new CustomSet<string>(); s.Add("A"); return !s.Remove("B") && s.Count == 1;
            });

            Check("E-04", "Set: Add A and B, remove A", () =>
            {
                CustomSet<string> s = new CustomSet<string>(); s.Add("A"); s.Add("B"); s.Remove("A");
     return !s.Contains("A") && s.Contains("B") && s.Count == 1;
            });

            Check("E-05", "Set: {A,B} Union {B,C}", () =>
            {
                CustomSet<string> x = new CustomSet<string>(); x.Add("A"); x.Add("B"); CustomSet<string> y = new CustomSet<string>(); y.Add("B"); y.Add("C");
     CustomSet<string> u = x.Union(y); return u.Count == 3 && u.Contains("A") && u.Contains("B") && u.Contains("C");
            });

            Check("E-06", "Set: {A,B} Intersection {B,C}", () =>
            {
                CustomSet<string> x = new CustomSet<string>(); x.Add("A"); x.Add("B"); CustomSet<string> y = new CustomSet<string>(); y.Add("B"); y.Add("C");
     CustomSet<string> r = x.Intersection(y); return r.Count == 1 && r.Contains("B");
            });

            Check("E-07", "Set: {A,B} Difference {B,C}", () =>
            {
                CustomSet<string> x = new CustomSet<string>(); x.Add("A"); x.Add("B"); CustomSet<string> y = new CustomSet<string>(); y.Add("B"); y.Add("C");
     CustomSet<string> r = x.Difference(y); return r.Count == 1 && r.Contains("A");
            });

            Check("E-08", "Set: Add(null)", () =>
            {
                try { new CustomSet<string>().Add(null); return false; } catch (ArgumentNullException) { return true; }
            });

            Check("E-09", "Set: {A} Union empty set, and {A} Intersection empty set", () =>
            {
                CustomSet<string> x = new CustomSet<string>(); x.Add("A"); CustomSet<string> empty = new CustomSet<string>();
     return x.Union(empty).Count == 1 && x.Intersection(empty).Count == 0;
            });

            Check("E-10", "Set: Contains and ContainsRecursive on 50 items", () =>
            {
                CustomSet<int> s = new CustomSet<int>(); for (int i = 0; i < 50; i++) { s.Add(i); }
     return s.Contains(49) == s.ContainsRecursive(49) && s.Contains(500) == s.ContainsRecursive(500) && s.ContainsRecursive(49) && !s.ContainsRecursive(500);
            });

            Check("M-01", "Map: TryGet() for a key that was never inserted", () =>
            {
                string v; return !new CustomMap<int, string>().TryGet(5, out v);
            });

            Check("M-02", "Map: Insert key 1 twice with different values", () =>
            {
                CustomMap<int, string> m = new CustomMap<int, string>(); bool a = m.Insert(1, "first"); bool b = m.Insert(1, "second");
     string v; m.TryGet(1, out v); return a && !b && v == "first" && m.Count == 1;
            });

            Check("M-03", "Map: Insert keys 1 and 17 (same bucket with 16 buckets)", () =>
            {
                CustomMap<int, string> m = new CustomMap<int, string>(); m.Insert(1, "a"); m.Insert(17, "b");
     string x; string y; bool f1 = m.TryGet(1, out x); bool f2 = m.TryGet(17, out y);
     return f1 && f2 && x == "a" && y == "b" && m.CollisionCount == 1;
            });

            Check("M-04", "Map: Insert keys 1, 17, 33 (one chain), remove 17", () =>
            {
                CustomMap<int, string> m = new CustomMap<int, string>(); m.Insert(1, "a"); m.Insert(17, "b"); m.Insert(33, "c");
     bool removed = m.Remove(17); string v; return removed && !m.ContainsKey(17) && m.TryGet(1, out v) && m.TryGet(33, out v) && m.Count == 2;
            });

            Check("M-05", "Map: Insert keys 1 to 200 then look up every key", () =>
            {
                CustomMap<int, int> m = new CustomMap<int, int>(); for (int i = 1; i <= 200; i++) { m.Insert(i, i * 10); }
     for (int i = 1; i <= 200; i++) { int v; if (!m.TryGet(i, out v) || v != i * 10) { return false; } } return m.Count == 200 && m.BucketCount > 16;
            });

            Check("M-06", "Map: Insert(null, value) with a string key", () =>
            {
                try { new CustomMap<string, int>().Insert(null, 1); return false; } catch (ArgumentNullException) { return true; }
            });

            Check("M-07", "Map: Update an existing key, then update a missing key", () =>
            {
                CustomMap<int, string> m = new CustomMap<int, string>(); m.Insert(1, "a"); bool u1 = m.Update(1, "z"); bool u2 = m.Update(2, "q");
     string v; m.TryGet(1, out v); return u1 && !u2 && v == "z";
            });

            Check("M-08", "Map: Remove a key that was never inserted", () =>
            {
                CustomMap<int, string> m = new CustomMap<int, string>(); m.Insert(1, "a"); return !m.Remove(99) && m.Count == 1;
            });

            Check("W-01", "Service: Register SKU-1001 again (already in the sample data)", () =>
            {
                WarehouseService w = new WarehouseService(); OperationResult r = w.RegisterProduct("sku-1001", "Copy", 1m, 1);
     return !r.Success && w.ProductCount == 5;
            });

            Check("W-02", "Service: Pack the next standard order when the line is empty", () =>
            {
                WarehouseService w = new WarehouseService(); int id; OperationResult r = w.PackNextStandard(out id); return !r.Success && id == 0;
            });

            Check("W-03", "Service: Queue orders 1001 and 1002, cancel 1001, then pack next", () =>
            {
                WarehouseService w = new WarehouseService(); w.EnqueueStandard(1001); w.EnqueueStandard(1002); w.CancelOrder(1001);
     int id; OperationResult r = w.PackNextStandard(out id); Order o; return r.Success && id == 1002 && w.TryFindOrder(1002, out o) && o.Status == Order.StatusPacked;
            });

            Check("W-04", "Service: Queue express orders 1005, 1003, 1006 and process three times", () =>
            {
                WarehouseService w = new WarehouseService(); w.EnqueueExpress(1005); w.EnqueueExpress(1003); w.EnqueueExpress(1006);
     int a; int b; int c; w.DispatchNextExpress(out a); w.DispatchNextExpress(out b); w.DispatchNextExpress(out c); return a == 1003 && b == 1006 && c == 1005;
            });

            Check("W-05", "Service: Unload from an empty truck", () =>
            {
                WarehouseService w = new WarehouseService(); int id; return !w.UnloadFromTruck(out id).Success;
            });

            Check("W-06", "Service: Load order 1001 that is only Registered, not Packed", () =>
            {
                WarehouseService w = new WarehouseService(); return !w.LoadOnTruck(1001).Success && w.TruckCount == 0;
            });

            Check("W-07", "Service: Truck capacity 1: load two packed orders", () =>
            {
                WarehouseService w = new WarehouseService(1); w.EnqueueStandard(1001); w.EnqueueStandard(1002); int id; w.PackNextStandard(out id); w.PackNextStandard(out id);
     bool a = w.LoadOnTruck(1001).Success; bool b = w.LoadOnTruck(1002).Success; return a && !b && w.TruckCount == 1;
            });

            Check("W-08", "Service: Load 1001 then 1002, then unload twice", () =>
            {
                WarehouseService w = new WarehouseService(); w.EnqueueStandard(1001); w.EnqueueStandard(1002); int id; w.PackNextStandard(out id); w.PackNextStandard(out id);
     w.LoadOnTruck(1001); w.LoadOnTruck(1002); int first; int second; w.UnloadFromTruck(out first); w.UnloadFromTruck(out second); return first == 1002 && second == 1001;
            });

            Check("W-09", "Service: Order 500 units of SKU-1002 (more than the stock)", () =>
            {
                WarehouseService w = new WarehouseService(); int id; int before = w.GetProducts()[1].Quantity; OperationResult r = w.PlaceOrder("Zed", "Addr", "0", "SKU-1002", 500, 3, out id);
     return !r.Success && id == 0 && w.GetProducts()[1].Quantity == before;
            });

            Check("W-10", "Service: Look up order ID 9999", () =>
            {
                WarehouseService w = new WarehouseService(); Order o; return !w.TryFindOrder(9999, out o);
            });

            Check("W-11", "Service: Cancel an order, then cancel it again", () =>
            {
                WarehouseService w = new WarehouseService(); return w.CancelOrder(1004).Success && !w.CancelOrder(1004).Success;
            });

            Check("W-12", "Service: Compare registry with supplier list SKU-1001, SKU-2001", () =>
            {
                WarehouseService w = new WarehouseService(); string[] inter = w.CompareWithSupplier("SKU-1001, SKU-2001", 2); string[] uni = w.CompareWithSupplier("SKU-1001, SKU-2001", 1);
     return inter.Length == 1 && inter[0] == "SKU-1001" && uni.Length == 6;
            });

            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine("Passed: " + _passed + "   Failed: " + _failed + "   Total: " + (_passed + _failed));
        }

        private static void Check(string id, string description, Func<bool> test)
        {
            bool ok;
            try
            {
                ok = test();
            }
            catch (Exception ex)
            {
                ok = false;
                Console.WriteLine("  (unexpected " + ex.GetType().Name + ": " + ex.Message + ")");
            }

            if (ok)
            {
                _passed++;
            }
            else
            {
                _failed++;
            }

            Console.WriteLine((ok ? "PASS " : "FAIL ") + id + "  " + description);
        }
    }
}
