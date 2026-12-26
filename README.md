# com.refactor.pooling

[English](README.md) / [简体中文](README.zh-CN.md)

Fixed-capacity C# object pool for Unity 2021.3+ that serves burst rentals without resizing the backing array.

* Retains up to `capacity` LIFO slots in [`Pool`](Runtime/Core/Pool.cs) (`Pools.Create`), creating on empty and dropping overflow on return
* Uses struct `IPoolPolicy<T>` hooks (`Create`, `OnRent`, `OnReturn`), running `OnReturn` even when full and rejecting if it returns `false`
* Returns a `ref struct` `PooledScope` from `RentScoped()` for `using` cleanup alongside `Prewarm(count)`, `Clear()`, and `DEVELOPMENT_BUILD` `RejectedCount`
* Includes [`ListPool`, `DictionaryPool`, `HashSetPool`, `QueuePool`, `StackPool`](Runtime/Extra/Creational/Pools.cs) (64 cleared items per type)

## Getting Started

Unity 2021.3+ (C# 9) UPM git URL: `https://github.com/refactor-op/com.refactor.pooling.git`

```csharp
using System.Collections.Generic;
using Refactor.Pooling;
var pool = Pools.Create<List<int>, ListPoolPolicy<int>>(new ListPoolPolicy<int>(), 8);
using (var r = pool.RentScoped()) { r.Value.Add(42); }
using var scratch = ListPool<int>.RentScoped(); // 64-slot shared pool, cleared on return
```

EditMode tests (`"testables": ["com.refactor.pooling"]`): [`PoolingTests`](Tests/PoolingTests.cs). Sibling: [`com.refactor.gas`](https://github.com/refactor-op/com.refactor.gas). [MIT](LICENSE).
