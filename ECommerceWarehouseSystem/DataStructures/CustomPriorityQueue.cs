using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    /// <summary>
    /// Priority Queue ADT implemented as a binary MIN-heap stored in an array.
    /// A smaller priority number is served first. Items with the same priority are served
    /// in arrival order, using an arrival counter as a tie-breaker.
    /// </summary>
    public class CustomPriorityQueue<T>
    {
        private const int DefaultCapacity = 16;

        // The node class is private: outside code can never touch the heap's internal nodes.
        private class HeapNode
        {
            public T Item;
            public int Priority;
            public long Sequence;   // arrival number (tie-breaker)
        }

        private HeapNode[] _heap;
        private int _count;
        private long _nextSequence;

        /// <summary>
        /// When true the heap uses the recursive sift methods instead of the iterative ones.
        /// Both give identical results; this switch exists so the report can profile iterative vs recursive.
        /// </summary>
        public bool UseRecursiveSift { get; set; }

        public CustomPriorityQueue()
        {
            _heap = new HeapNode[DefaultCapacity];
            _count = 0;
            _nextSequence = 0;
            UseRecursiveSift = false;
        }

        public int Count
        {
            get { return _count; }
        }

        public bool IsEmpty
        {
            get { return _count == 0; }
        }

        /// <summary>Adds an item with a priority (smaller = more urgent). O(log n).</summary>
        public void Insert(T item, int priority)
        {
            if (_count == _heap.Length)
            {
                Grow();
            }

            HeapNode node = new HeapNode();
            node.Item = item;
            node.Priority = priority;
            node.Sequence = _nextSequence;
            _nextSequence++;

            int index = _count;
            _heap[index] = node;
            _count++;

            if (UseRecursiveSift)
            {
                SiftUpRecursive(index);
            }
            else
            {
                SiftUp(index);
            }
        }

        /// <summary>Removes and returns the most urgent item. Throws if empty. O(log n).</summary>
        public T ExtractMin()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Priority queue is empty: cannot ExtractMin.");
            }

            HeapNode root = _heap[0];
            _count--;
            _heap[0] = _heap[_count];
            _heap[_count] = null;               // release the reference

            if (_count > 0)
            {
                if (UseRecursiveSift)
                {
                    SiftDownRecursive(0);
                }
                else
                {
                    SiftDown(0);
                }
            }

            return root.Item;
        }

        /// <summary>Safe version of ExtractMin. Returns false instead of throwing when empty.</summary>
        public bool TryExtractMin(out T item)
        {
            if (_count == 0)
            {
                item = default(T);
                return false;
            }

            item = ExtractMin();
            return true;
        }

        /// <summary>Returns the most urgent item without removing it. Throws if empty. O(1).</summary>
        public T PeekMin()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Priority queue is empty: nothing to Peek.");
            }

            return _heap[0].Item;
        }

        /// <summary>
        /// Returns a COPY of all items in serving order (most urgent first) without changing this queue.
        /// It copies the heap, then extracts from the copy. O(n log n).
        /// </summary>
        public T[] GetItemsInPriorityOrder()
        {
            CustomPriorityQueue<T> clone = new CustomPriorityQueue<T>();
            clone._heap = new HeapNode[_heap.Length];
            for (int i = 0; i < _count; i++)
            {
                clone._heap[i] = _heap[i];      // nodes are never modified after creation, so sharing them is safe
            }

            clone._count = _count;
            clone._nextSequence = _nextSequence;

            T[] result = new T[_count];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = clone.ExtractMin();
            }

            return result;
        }

        // ---------------- iterative heap maintenance ----------------

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (!IsHigher(_heap[index], _heap[parent]))
                {
                    return;
                }

                Swap(index, parent);
                index = parent;
            }
        }

        private void SiftDown(int index)
        {
            while (true)
            {
                int left = 2 * index + 1;
                int right = left + 1;
                int best = index;

                if (left < _count && IsHigher(_heap[left], _heap[best]))
                {
                    best = left;
                }

                if (right < _count && IsHigher(_heap[right], _heap[best]))
                {
                    best = right;
                }

                if (best == index)
                {
                    return;
                }

                Swap(index, best);
                index = best;
            }
        }

        // ---------------- recursive heap maintenance (same logic, uses the call stack) ----------------

        private void SiftUpRecursive(int index)
        {
            if (index == 0)
            {
                return;
            }

            int parent = (index - 1) / 2;
            if (IsHigher(_heap[index], _heap[parent]))
            {
                Swap(index, parent);
                SiftUpRecursive(parent);
            }
        }

        private void SiftDownRecursive(int index)
        {
            int left = 2 * index + 1;
            int right = left + 1;
            int best = index;

            if (left < _count && IsHigher(_heap[left], _heap[best]))
            {
                best = left;
            }

            if (right < _count && IsHigher(_heap[right], _heap[best]))
            {
                best = right;
            }

            if (best != index)
            {
                Swap(index, best);
                SiftDownRecursive(best);
            }
        }

        // ---------------- helpers ----------------

        private static bool IsHigher(HeapNode a, HeapNode b)
        {
            if (a.Priority != b.Priority)
            {
                return a.Priority < b.Priority;
            }

            return a.Sequence < b.Sequence;     // same priority: earlier arrival wins
        }

        private void Swap(int i, int j)
        {
            HeapNode temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }

        private void Grow()
        {
            HeapNode[] bigger = new HeapNode[_heap.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                bigger[i] = _heap[i];
            }

            _heap = bigger;
        }
    }
}
