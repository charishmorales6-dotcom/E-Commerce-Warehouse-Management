using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    /// <summary>
    /// Queue ADT (FIFO) built on a circular array. No built-in collection classes are used.
    /// </summary>
    public class CustomQueue<T>
    {
        private const int DefaultCapacity = 8;

        private T[] _items;     // circular buffer (private)
        private int _head;      // index of the front item
        private int _count;     // number of items stored

        public CustomQueue()
        {
            _items = new T[DefaultCapacity];
            _head = 0;
            _count = 0;
        }

        public int Count
        {
            get { return _count; }
        }

        public bool IsEmpty
        {
            get { return _count == 0; }
        }

        /// <summary>Adds an item at the back. O(1) amortized (O(n) only when the array grows).</summary>
        public void Enqueue(T item)
        {
            if (_count == _items.Length)
            {
                Grow();
            }

            int tail = (_head + _count) % _items.Length;
            _items[tail] = item;
            _count++;
        }

        /// <summary>Removes and returns the front item. Throws if the queue is empty. O(1).</summary>
        public T Dequeue()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Queue is empty: cannot Dequeue.");
            }

            T item = _items[_head];
            _items[_head] = default(T);          // release the reference
            _head = (_head + 1) % _items.Length;
            _count--;
            return item;
        }

        /// <summary>Safe version of Dequeue. Returns false instead of throwing when empty.</summary>
        public bool TryDequeue(out T item)
        {
            if (_count == 0)
            {
                item = default(T);
                return false;
            }

            item = Dequeue();
            return true;
        }

        /// <summary>Returns the front item without removing it. Throws if empty. O(1).</summary>
        public T Peek()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Queue is empty: nothing to Peek.");
            }

            return _items[_head];
        }

        public void Clear()
        {
            for (int i = 0; i < _count; i++)
            {
                _items[(_head + i) % _items.Length] = default(T);
            }

            _head = 0;
            _count = 0;
        }

        /// <summary>Returns a COPY of the contents, front item first. O(n).</summary>
        public T[] ToArray()
        {
            T[] copy = new T[_count];
            for (int i = 0; i < _count; i++)
            {
                copy[i] = _items[(_head + i) % _items.Length];
            }

            return copy;
        }

        private void Grow()
        {
            T[] bigger = new T[_items.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                bigger[i] = _items[(_head + i) % _items.Length];   // unwrap the circular buffer
            }

            _items = bigger;
            _head = 0;
        }
    }
}
