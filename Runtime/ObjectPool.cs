using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DevToolkit
{
    /// <summary>
    /// A simple, dependency-free object pool. Instances are tracked by reference
    /// so that releasing an item that belongs to another pool, or releasing the
    /// same item twice, throws instead of silently corrupting pool state.
    /// </summary>
    /// <typeparam name="T">Reference type being pooled.</typeparam>
    public sealed class ObjectPool<T> where T : class
    {
        private readonly int _capacity;
        private readonly Func<T> _factory;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;
        private readonly Stack<T> _available;
        private readonly HashSet<T> _inUse;

        /// <summary>
        /// Creates a new pool.
        /// </summary>
        /// <param name="capacity">Maximum number of idle instances retained by the pool.</param>
        /// <param name="factory">Creates a new instance when the pool has none available.</param>
        /// <param name="onGet">Optional callback invoked whenever an instance is handed out.</param>
        /// <param name="onRelease">Optional callback invoked whenever an in-use instance is returned.</param>
        public ObjectPool(int capacity, Func<T> factory, Action<T> onGet = null, Action<T> onRelease = null)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity cannot be negative.");
            }

            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            _capacity = capacity;
            _factory = factory;
            _onGet = onGet;
            _onRelease = onRelease;
            _available = new Stack<T>(capacity);
            _inUse = new HashSet<T>(ReferenceComparer.Instance);
        }

        /// <summary>Maximum number of idle instances retained by the pool.</summary>
        public int Capacity
        {
            get { return _capacity; }
        }

        /// <summary>Number of instances currently sitting in the pool.</summary>
        public int CountAvailable
        {
            get { return _available.Count; }
        }

        /// <summary>Number of instances currently checked out via <see cref="Get"/>.</summary>
        public int CountInUse
        {
            get { return _inUse.Count; }
        }

        /// <summary>
        /// Returns a pooled instance, or creates a new one through the factory
        /// when no instance is available.
        /// </summary>
        public T Get()
        {
            T item;
            if (_available.Count > 0)
            {
                item = _available.Pop();
            }
            else
            {
                item = _factory();
                if (item == null)
                {
                    throw new InvalidOperationException("Object pool factory returned null.");
                }
            }

            _inUse.Add(item);
            if (_onGet != null)
            {
                try
                {
                    _onGet(item);
                }
                catch
                {
                    _inUse.Remove(item);
                    throw;
                }
            }

            return item;
        }

        /// <summary>
        /// Returns an instance to the pool. Throws if the instance was not
        /// checked out from this pool or has already been released.
        /// </summary>
        public void Release(T item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (!_inUse.Remove(item))
            {
                throw new InvalidOperationException("Item does not belong to this pool or has already been released.");
            }

            if (_onRelease != null)
            {
                _onRelease(item);
            }

            if (_available.Count < _capacity)
            {
                _available.Push(item);
            }
        }

        /// <summary>
        /// Creates idle instances until the pool holds <paramref name="count"/>
        /// available instances, never exceeding <see cref="Capacity"/>.
        /// </summary>
        public void Prewarm(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Count cannot be negative.");
            }

            int target = count < _capacity ? count : _capacity;
            while (_available.Count < target)
            {
                T item = _factory();
                if (item == null)
                {
                    throw new InvalidOperationException("Object pool factory returned null.");
                }

                _available.Push(item);
            }
        }

        /// <summary>Drops all idle instances from the pool.</summary>
        public void Clear()
        {
            _available.Clear();
        }

        private sealed class ReferenceComparer : IEqualityComparer<T>
        {
            public static readonly ReferenceComparer Instance = new ReferenceComparer();

            public bool Equals(T x, T y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(T obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
