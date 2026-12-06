using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using ECommerceWarehouseSystem.DataStructures;

namespace ECommerceWarehouseSystem.Diagnostics
{
    /// <summary>
    /// Performance profiling (menu option 15). Measures each custom ADT with Stopwatch at growing input
    /// sizes and compares iterative vs recursive versions. Results are printed and saved to profiling_log.txt
    /// so they can be pasted into the Technical Report (Table 5 and Figures 4 to 6).
    /// </summary>
    internal static class Profiler
    {
        private const string LogFile = "profiling_log.txt";
        private const int Repeats = 3;          // each measurement is repeated and averaged

        public static void Run()
        {
            StringBuilder log = new StringBuilder();
            Write(log, "PROFILING LOG  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            Write(log, "Times are the average of " + Repeats + " runs, in milliseconds (ms).");
            Write(log, "");

            // ---- Part 1: ADT operations at growing sizes ----
            Write(log, "PART 1: ADT OPERATIONS");
            Write(log, "Operation".PadRight(34) + "n".PadLeft(8) + "ms".PadLeft(12));
            int[] sizes = { 1000, 10000, 100000 };
            for (int s = 0; s < sizes.Length; s++)
            {
                int n = sizes[s];
                Row(log, "Stack: Push n items", n, Measure(delegate () { StackPush(n); }));
                Row(log, "Stack: Push n then Pop n", n, Measure(delegate () { StackPushPop(n); }));
                Row(log, "Queue: Enqueue n then Dequeue n", n, Measure(delegate () { QueueRoundTrip(n); }));
                Row(log, "Priority Queue: Insert n", n, Measure(delegate () { PqInsert(n, false); }));
                Row(log, "Priority Queue: Insert n + Extract n", n, Measure(delegate () { PqInsertExtract(n, false); }));
                Row(log, "Map: Insert n", n, Measure(delegate () { MapInsert(n); }));
                Row(log, "Map: Insert n + Get n", n, Measure(delegate () { MapInsertGet(n); }));
            }

            Write(log, "");
            Write(log, "Set (linear array, O(n) per Add, so smaller sizes are used)");
            int[] setSizes = { 500, 1000, 2500, 5000 };
            for (int s = 0; s < setSizes.Length; s++)
            {
                int n = setSizes[s];
                Row(log, "Set: Add n unique items", n, Measure(delegate () { SetAdd(n); }));
            }

            // ---- Part 2: iterative vs recursive ----
            Write(log, "");
            Write(log, "PART 2: ITERATIVE VS RECURSIVE");
            Write(log, "Operation".PadRight(34) + "n".PadLeft(8) + "ms".PadLeft(12));
            int[] heapSizes = { 10000, 100000, 500000 };
            for (int s = 0; s < heapSizes.Length; s++)
            {
                int n = heapSizes[s];
                Row(log, "Heap sift: iterative", n, Measure(delegate () { PqInsertExtract(n, false); }));
                Row(log, "Heap sift: recursive", n, Measure(delegate () { PqInsertExtract(n, true); }));
            }

            Write(log, "");
            int[] searchSizes = { 500, 1000, 2500, 5000 };      // kept below 5000 to avoid a stack overflow
            for (int s = 0; s < searchSizes.Length; s++)
            {
                int n = searchSizes[s];
                CustomSet<int> set = new CustomSet<int>();
                for (int i = 0; i < n; i++) { set.Add(i); }
                int target = n - 1;                             // worst case: last element
                Row(log, "Set search x1000: iterative", n, Measure(delegate () { for (int k = 0; k < 1000; k++) { set.Contains(target); } }));
                Row(log, "Set search x1000: recursive", n, Measure(delegate () { for (int k = 0; k < 1000; k++) { set.ContainsRecursive(target); } }));
            }

            Write(log, "");
            Write(log, "End of profiling log.");

            try
            {
                File.WriteAllText(LogFile, log.ToString());
                Console.WriteLine();
                Console.WriteLine("Saved to " + Path.GetFullPath(LogFile));
            }
            catch (IOException ex)
            {
                Console.WriteLine("Could not save the log file: " + ex.Message);
            }
        }

        // ---------------- workloads ----------------

        private static void StackPush(int n)
        {
            CustomStack<int> s = new CustomStack<int>();
            for (int i = 0; i < n; i++) { s.Push(i); }
        }

        private static void StackPushPop(int n)
        {
            CustomStack<int> s = new CustomStack<int>();
            for (int i = 0; i < n; i++) { s.Push(i); }
            int v;
            while (s.TryPop(out v)) { }
        }

        private static void QueueRoundTrip(int n)
        {
            CustomQueue<int> q = new CustomQueue<int>();
            for (int i = 0; i < n; i++) { q.Enqueue(i); }
            int v;
            while (q.TryDequeue(out v)) { }
        }

        private static void PqInsert(int n, bool recursive)
        {
            CustomPriorityQueue<int> p = new CustomPriorityQueue<int>();
            p.UseRecursiveSift = recursive;
            for (int i = 0; i < n; i++) { p.Insert(i, PseudoRandom(i)); }
        }

        private static void PqInsertExtract(int n, bool recursive)
        {
            CustomPriorityQueue<int> p = new CustomPriorityQueue<int>();
            p.UseRecursiveSift = recursive;
            for (int i = 0; i < n; i++) { p.Insert(i, PseudoRandom(i)); }
            int v;
            while (p.TryExtractMin(out v)) { }
        }

        private static void MapInsert(int n)
        {
            CustomMap<int, int> m = new CustomMap<int, int>();
            for (int i = 0; i < n; i++) { m.Insert(i, i); }
        }

        private static void MapInsertGet(int n)
        {
            CustomMap<int, int> m = new CustomMap<int, int>();
            for (int i = 0; i < n; i++) { m.Insert(i, i); }
            int v;
            for (int i = 0; i < n; i++) { m.TryGet(i, out v); }
        }

        private static void SetAdd(int n)
        {
            CustomSet<int> s = new CustomSet<int>();
            for (int i = 0; i < n; i++) { s.Add(i); }
        }

        // ---------------- helpers ----------------

        private static int PseudoRandom(int i)
        {
            // Deterministic "random-looking" priorities so every run measures the same input.
            return (int)(((long)i * 2654435761L) % 100003L);
        }

        private static double Measure(Action work)
        {
            work();                                 // warm-up run (JIT compile) is not counted
            double total = 0;
            for (int r = 0; r < Repeats; r++)
            {
                long start = Stopwatch.GetTimestamp();
                work();
                long end = Stopwatch.GetTimestamp();
                total += (end - start) * 1000.0 / Stopwatch.Frequency;
            }

            return total / Repeats;
        }

        private static void Row(StringBuilder log, string name, int n, double ms)
        {
            Write(log, name.PadRight(34) + n.ToString().PadLeft(8) + ms.ToString("0.000").PadLeft(12));
        }

        private static void Write(StringBuilder log, string line)
        {
            Console.WriteLine(line);
            log.AppendLine(line);
        }
    }
}
