using System;
using System.Runtime.CompilerServices;

namespace Refactor.Pooling
{
    public sealed class Pool<T, TPolicy>
        where T : class
        where TPolicy : struct, IPoolPolicy<T>
    {
        private readonly T[] _storage;
        private readonly TPolicy _policy;
        private int _ptr;

#if DEVELOPMENT_BUILD
        private int _rejectedCount;

        public int RejectedCount => _rejectedCount;
#endif

        public Pool(TPolicy policy, int capacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));

            _storage = new T[capacity];
            _policy = policy;
            _ptr = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T Rent()
        {
            if (_ptr > 0)
            {
                var obj = _storage[--_ptr];
                _storage[_ptr] = null;
                _policy.OnRent(obj);
                return obj;
            }

            var newObj = _policy.Create();
            _policy.OnRent(newObj);
            return newObj;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Return(T obj)
        {
            if (obj == null) return;
            var accepted = _policy.OnReturn(obj);
            if (_ptr < _storage.Length && accepted)
            {
                _storage[_ptr++] = obj;
            }
#if DEVELOPMENT_BUILD
            else
            {
                _rejectedCount++;
            }
#endif
        }

        public PooledScope<T, TPolicy> RentScoped()
        {
            return new PooledScope<T, TPolicy>(this, Rent());
        }

        public void Prewarm(int count)
        {
            for (var i = 0; i < count && _ptr < _storage.Length; i++)
            {
                var obj = _policy.Create();
                if (_policy.OnReturn(obj))
                {
                    _storage[_ptr++] = obj;
                }
            }
        }

        public void Clear()
        {
            for (var i = 0; i < _ptr; i++)
            {
                _storage[i] = null;
            }
            _ptr = 0;
        }
    }
}
