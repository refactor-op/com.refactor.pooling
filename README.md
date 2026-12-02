# com.refactor.pooling

`com.refactor.pooling` is a Unity C# object-pooling package for deterministic fixed-capacity reuse of reference types through struct policies.

## Requirements

- Unity 2021.3 or newer
- A Unity scripting runtime with C# 9 support

## Install

Add this Git URL in Unity Package Manager:

```text
https://github.com/refactor-op/com.refactor.pooling.git
```

## API

| Type | Purpose |
| --- | --- |
| `Pool<T, TPolicy>` | Fixed-capacity pool using a struct `IPoolPolicy<T>` implementation |
| `Pools.Create` | Creates a typed pool with an explicit policy and capacity |
| `PooledScope<T, TPolicy>` | Returns a rented object when the scope is disposed |
| `ListPool<T>` | Shared pool for `List<T>` |
| `DictionaryPool<TKey, TValue>` | Shared pool for `Dictionary<TKey, TValue>` |
| `HashSetPool<T>` | Shared pool for `HashSet<T>` |
| `QueuePool<T>` | Shared pool for `Queue<T>` |
| `StackPool<T>` | Shared pool for `Stack<T>` |

## Policy contract

`IPoolPolicy<T>` has three operations: `Create` makes a new instance, `OnRent` prepares an instance for use, and `OnReturn` cleans an instance and decides whether the pool accepts it.

## Behavior

Pools do not resize their backing storage. Objects returned after capacity is reached are rejected. `Prewarm` populates available storage, `Clear` releases references, and `RentScoped` provides scoped return semantics. Development builds expose `RejectedCount` for capacity tuning.

## License

MIT
