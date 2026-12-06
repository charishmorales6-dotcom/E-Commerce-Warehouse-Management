using System;

namespace ECommerceWarehouseSystem.DataStructures
{
    /// <summary>
    /// Map / Dictionary ADT: a hash table with SEPARATE CHAINING for collision handling.
    /// An array of buckets; each bucket holds a linked chain of nodes. Two keys that land in the
    /// same bucket (a collision) simply share the chain, so nothing is overwritten.
    /// The table doubles in size when the load factor (items / buckets) passes 0.75.
    /// </summary>
    public class CustomMap<TKey, TValue>
    {
        private const int InitialBuckets = 16;
        private const double MaxLoadFactor = 0.75;

        // Private node type: the chain links can never be reached or modified from outside.
        private class Node
        {
            public TKey Key;
            public TValue Value;
            public Node Next;
        }

        private Node[] _buckets;
        private int _count;

        public CustomMap()
        {
            _buckets = new Node[InitialBuckets];
            _count = 0;
        }

        public int Count
        {
            get { return _count; }
        }

        public int BucketCount
        {
            get { return _buckets.Length; }
        }

        /// <summary>Number of items that share a bucket with an earlier item (i.e. collisions). O(m + n).</summary>
        public int CollisionCount
        {
            get
            {
                int usedBuckets = 0;
                for (int i = 0; i < _buckets.Length; i++)
                {
                    if (_buckets[i] != null)
                    {
                        usedBuckets++;
                    }
                }

                return _count - usedBuckets;
            }
        }

        /// <summary>Length of the longest chain. O(m + n).</summary>
        public int LongestChainLength
        {
            get
            {
                int longest = 0;
                for (int i = 0; i < _buckets.Length; i++)
                {
                    int length = 0;
                    Node current = _buckets[i];
                    while (current != null)
                    {
                        length++;
                        current = current.Next;
                    }

                    if (length > longest)
                    {
                        longest = length;
                    }
                }

                return longest;
            }
        }

        /// <summary>Adds a new key-value pair. Returns false if the key already exists (nothing is overwritten). O(1) average.</summary>
        public bool Insert(TKey key, TValue value)
        {
            ThrowIfNull(key);

            if (FindNode(key) != null)
            {
                return false;
            }

            if (_count + 1 > _buckets.Length * MaxLoadFactor)
            {
                Resize();
            }

            int index = IndexFor(key, _buckets.Length);
            Node node = new Node();
            node.Key = key;
            node.Value = value;
            node.Next = _buckets[index];      // new node goes to the front of the chain
            _buckets[index] = node;
            _count++;
            return true;
        }

        /// <summary>Looks up a key. Returns false if it is missing. O(1) average, O(n) worst case.</summary>
        public bool TryGet(TKey key, out TValue value)
        {
            ThrowIfNull(key);

            Node node = FindNode(key);
            if (node == null)
            {
                value = default(TValue);
                return false;
            }

            value = node.Value;
            return true;
        }

        public bool ContainsKey(TKey key)
        {
            ThrowIfNull(key);
            return FindNode(key) != null;
        }

        /// <summary>Replaces the value of an existing key. Returns false if the key does not exist.</summary>
        public bool Update(TKey key, TValue value)
        {
            ThrowIfNull(key);

            Node node = FindNode(key);
            if (node == null)
            {
                return false;
            }

            node.Value = value;
            return true;
        }

        /// <summary>Removes a key. Returns false if it was not found. O(1) average, O(n) worst case.</summary>
        public bool Remove(TKey key)
        {
            ThrowIfNull(key);

            int index = IndexFor(key, _buckets.Length);
            Node previous = null;
            Node current = _buckets[index];

            while (current != null)
            {
                if (object.Equals(current.Key, key))
                {
                    if (previous == null)
                    {
                        _buckets[index] = current.Next;     // removing the head of the chain
                    }
                    else
                    {
                        previous.Next = current.Next;       // unlink from the middle or end
                    }

                    _count--;
                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;
        }

        /// <summary>Returns a COPY of all keys. O(m + n).</summary>
        public TKey[] GetKeys()
        {
            TKey[] keys = new TKey[_count];
            int position = 0;
            for (int i = 0; i < _buckets.Length; i++)
            {
                Node current = _buckets[i];
                while (current != null)
                {
                    keys[position] = current.Key;
                    position++;
                    current = current.Next;
                }
            }

            return keys;
        }

        /// <summary>Returns a COPY of all values. O(m + n).</summary>
        public TValue[] GetValues()
        {
            TValue[] values = new TValue[_count];
            int position = 0;
            for (int i = 0; i < _buckets.Length; i++)
            {
                Node current = _buckets[i];
                while (current != null)
                {
                    values[position] = current.Value;
                    position++;
                    current = current.Next;
                }
            }

            return values;
        }

        private Node FindNode(TKey key)
        {
            int index = IndexFor(key, _buckets.Length);
            Node current = _buckets[index];
            while (current != null)
            {
                if (object.Equals(current.Key, key))
                {
                    return current;
                }

                current = current.Next;
            }

            return null;
        }

        private static int IndexFor(TKey key, int bucketCount)
        {
            // Clear the sign bit so the hash is never negative, then fold it into the bucket range.
            return (key.GetHashCode() & 0x7FFFFFFF) % bucketCount;
        }

        private void Resize()
        {
            Node[] old = _buckets;
            Node[] bigger = new Node[old.Length * 2];

            for (int i = 0; i < old.Length; i++)
            {
                Node current = old[i];
                while (current != null)
                {
                    Node next = current.Next;                         // remember the rest of the old chain
                    int index = IndexFor(current.Key, bigger.Length);
                    current.Next = bigger[index];                     // re-link into the new table
                    bigger[index] = current;
                    current = next;
                }
            }

            _buckets = bigger;
        }

        private static void ThrowIfNull(TKey key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key), "A Map key cannot be null.");
            }
        }
    }
}
