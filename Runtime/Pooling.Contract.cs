namespace Refactor.Pooling
{

    public interface IPoolPolicy<T> where T : class
    {

        T Create();

        void OnRent(T obj);

        bool OnReturn(T obj);
    }

    public ref struct PooledScope<T, TPolicy>
        where T : class
        where TPolicy : struct, IPoolPolicy<T>
    {
        private Pool<T, TPolicy> _pool;
        private T _value;

        internal PooledScope(Pool<T, TPolicy> pool, T value)
        {
            _pool  = pool;
            _value = value;
        }

        public T Value => _value;

        public void Dispose()
        {
            if (_value != null && _pool != null)
            {
                _pool.Return(_value);
                _value = null;
            }
        }
    }
}
