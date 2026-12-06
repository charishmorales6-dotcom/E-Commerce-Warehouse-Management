using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    /// <summary>
    /// Set ADT: stores each element at most once. Built on a manually grown array.
    /// Supports Add, Contains, Remove and the set operations Union, Intersection and Difference.
    /// </summary>
    public class CustomSet<T>
    {
        private const int DefaultCapacity = 8;

        private T[] _items;
        private int _count;

        public CustomSet()
        {
            _items = new T[DefaultCapacity];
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

        /// <summary>Adds the item if it is not already present. Returns false for a duplicate. O(n).</summary>
        public bool Add(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item), "A Set cannot store null.");
            }

            if (IndexOf(item) >= 0)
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

        /// <summary>True if the item is in the set. O(n) (iterative search).</summary>
        public bool Contains(T item)
        {
            if (item == null)
            {
                return false;
            }

            return IndexOf(item) >= 0;
        }

        /// <summary>Same answer as Contains but searches recursively. Used only for the report's profiling comparison.</summary>
        public bool ContainsRecursive(T item)
        {
            if (item == null)
            {
                return false;
            }

            return IndexOfRecursive(item, 0) >= 0;
        }

        /// <summary>Removes the item. Returns false if it was not present. O(n).</summary>
        public bool Remove(T item)
        {
            if (item == null)
            {
                return false;
            }

            int index = IndexOf(item);
            if (index < 0)
            {
                return false;
            }

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];      // close the gap
            }

            _count--;
            _items[_count] = default(T);
            return true;
        }

        /// <summary>All elements that are in this set OR the other set. Returns a NEW set. O(n * m).</summary>
        public CustomSet<T> Union(CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();
            for (int i = 0; i < _count; i++)
            {
                result.Add(_items[i]);
            }

            if (other != null)
            {
                for (int i = 0; i < other._count; i++)
                {
                    result.Add(other._items[i]);
                }
            }

            return result;
        }

        /// <summary>Elements found in BOTH sets. Returns a NEW set. O(n * m).</summary>
        public CustomSet<T> Intersection(CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();
            if (other == null)
            {
                return result;
            }

            for (int i = 0; i < _count; i++)
            {
                if (other.Contains(_items[i]))
                {
                    result.Add(_items[i]);
                }
            }

            return result;
        }

        /// <summary>Elements in this set that are NOT in the other set. Returns a NEW set. O(n * m).</summary>
        public CustomSet<T> Difference(CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();
            for (int i = 0; i < _count; i++)
            {
                if (other == null || !other.Contains(_items[i]))
                {
                    result.Add(_items[i]);
                }
            }

            return result;
        }

        /// <summary>Returns a COPY of the elements. O(n).</summary>
        public T[] ToArray()
        {
            T[] copy = new T[_count];
            for (int i = 0; i < _count; i++)
            {
                copy[i] = _items[i];
            }

            return copy;
        }

        private int IndexOf(T item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (object.Equals(_items[i], item))
                {
                    return i;
                }
            }

            return -1;
        }

        private int IndexOfRecursive(T item, int index)
        {
            if (index >= _count)
            {
                return -1;
            }

            if (object.Equals(_items[index], item))
            {
                return index;
            }

            return IndexOfRecursive(item, index + 1);
        }

        private void Grow()
        {
            T[] bigger = new T[_items.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                bigger[i] = _items[i];
            }

            _items = bigger;
        }
    }
}
