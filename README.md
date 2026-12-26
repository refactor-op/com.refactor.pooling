# com.refactor.pooling

[English](README.md) / [简体中文](README.zh-CN.md)

Reuse reference types with a fixed number of idle slots. An empty pool creates another object on demand. Capacity limits how many returned objects stay in memory, so a burst of requests can exceed capacity without resizing the backing array.

## Install

Use Unity 2021.3 or later with C# 9. In **Package Manager → Add package from git URL**, enter the following URL.

```text
https://github.com/refactor-op/com.refactor.pooling.git
```

## Rent a scratch list

The first rental appends an ID. Leaving the `using` block clears and returns the list. The next rental gets the same empty instance, so `CheckReuse()` returns `true`.

```csharp
using System.Collections.Generic;
using Refactor.Pooling;

public static class ScratchLists
{
    public static bool CheckReuse()
    {
        var pool = Pools.Create<List<int>, ListPoolPolicy<int>>(
            new ListPoolPolicy<int>(), 1);

        List<int> first;
        using (var rental = pool.RentScoped())
        {
            first = rental.Value;
            first.Add(42);
        }

        using var next = pool.RentScoped();
        return ReferenceEquals(first, next.Value) && next.Value.Count == 0;
    }
}
```

Keep each [PooledScope](Runtime/Pooling.Contract.cs) local. It is a `ref struct`. Copying the scope or returning its value manually can return the same object twice. For a manual rental, pair `Rent()` with `Return(obj)` in a `finally` block. Synchronize access externally if callers share a pool across threads.

## Control reuse

- [Pools.Create](Runtime/Creational/Pools.cs) takes a positive capacity and a struct implementing [`IPoolPolicy<T>`](Runtime/Pooling.Contract.cs). `Create` constructs an instance and `OnRent` prepares it. `OnReturn` runs even when the pool is full and can reject the object by returning `false`.
- [Pool](Runtime/Core/Pool.cs) reuses the most recently returned object first. `Prewarm(count)` attempts to stock empty slots. `Clear()` drops idle references. With `DEVELOPMENT_BUILD`, `RejectedCount` counts returns rejected by policy or capacity.
- [Shared collection pools](Runtime/Extra/Creational/Pools.cs) include `ListPool`, `DictionaryPool`, `HashSetPool`, `QueuePool` and `StackPool`. Each closed generic type retains up to 64 collections. The [policies](Runtime/Extra/Core/PoolPolicy.cs) clear their contents on return.

## Verify

In a Unity test project with the Unity Test Framework, add `"testables": ["com.refactor.pooling"]` at the top level of `Packages/manifest.json` or append the package name to the existing list. Open **Window → General → Test Runner**, select **EditMode** and run [PoolingTests](Tests/PoolingTests.cs). The six tests cover reuse, capacity, cleanup, scope disposal and prewarming.

[MIT license](LICENSE)
