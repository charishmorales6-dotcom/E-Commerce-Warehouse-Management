using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    /// <summary>
    /// Stack ADT (LIFO) built on a plain array. No built-in collection classes are used.
    /// The array is private; outside code can only use the public methods below.
    /// </summary>
    public class CustomStack<T>
    {
        private const int DefaultCapacity = 8;

        private T[] _items;              // private storage (never exposed)
        private int _count;              // number of items currently stored
        private readonly int _maxCapacity;

        public CustomStack() : this(int.MaxValue)
        {
        }

        public CustomStack(int maxCapacity)
        {
            if (maxCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxCapacity), "Maximum capacity must be greater than zero.");
            }

            _maxCapacity = maxCapacity;
            _items = new T[Math.Min(DefaultCapacity, maxCapacity)];
            _count = 0;
        }

        public int Count
        {
            get { return _count; }
        }

        public int MaxCapacity
        {
            get { return _maxCapacity; }
        }

        public bool IsEmpty
        {
            get { return _count == 0; }
        }

        public bool IsFull
        {
            get { return _count >= _maxCapacity; }
        }

        /// <summary>Adds an item on top. Returns false if the stack is full (overflow). O(1) amortized.</summary>
        public bool Push(T item)
        {
            if (IsFull)
            {
                return false;
            }

            if (_count == _items.Length)
            {
                Grow();
            }

            _items[_count] = item;
            _count++;
            return true;
        }

        /// <summary>Removes and returns the top item. Throws if the stack is empty (underflow). O(1).</summary>
        public T Pop()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Stack underflow: cannot Pop from an empty stack.");
            }

            _count--;
            T item = _items[_count];
            _items[_count] = default(T);   // release the reference so it can be garbage collected
            return item;
        }

        /// <summary>Safe version of Pop. Returns false instead of throwing when empty.</summary>
        public bool TryPop(out T item)
        {
            if (_count == 0)
            {
                item = default(T);
                return false;
            }

            item = Pop();
            return true;
        }

        /// <summary>Returns the top item without removing it. Throws if empty. O(1).</summary>
        public T Peek()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Stack is empty: nothing to Peek.");
            }

            return _items[_count - 1];
        }

        /// <summary>Safe version of Peek. Returns false instead of throwing when empty.</summary>
        public bool TryPeek(out T item)
        {
            if (_count == 0)
            {
                item = default(T);
                return false;
            }

            item = _items[_count - 1];
            return true;
        }

        public void Clear()
        {
            for (int i = 0; i < _count; i++)
            {
                _items[i] = default(T);
            }

            _count = 0;
        }

        /// <summary>Returns a COPY of the contents, top item first. Changing the copy cannot corrupt the stack. O(n).</summary>
        public T[] ToArray()
        {
            T[] copy = new T[_count];
            for (int i = 0; i < _count; i++)
            {
                copy[i] = _items[_count - 1 - i];
            }

            return copy;
        }

        private void Grow()
        {
            int newSize = _items.Length * 2;
            if (newSize > _maxCapacity || newSize < 0)
            {
                newSize = _maxCapacity;
            }

            T[] bigger = new T[newSize];
            for (int i = 0; i < _count; i++)
            {
                bigger[i] = _items[i];
            }

            _items = bigger;
        }
    }
}
