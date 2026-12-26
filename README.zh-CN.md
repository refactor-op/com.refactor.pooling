# com.refactor.pooling

[English](README.md) / [简体中文](README.zh-CN.md)

固定容量的 Unity / C# 引用类型对象池，池空按需创建，突发并发借出时不扩容底层数组。

* [`Pool`](Runtime/Core/Pool.cs)（`Pools.Create`）按 LIFO 保留固定数量槽位，池满归还丢弃多余实例
* 值类型约束 `IPoolPolicy<T>` 定义 `Create`、`OnRent` 与 `OnReturn`，池满仍执行 `OnReturn`，返回 `false` 即拒收
* `RentScoped()` 返回 `ref struct` `PooledScope` 配合 `using` 自动归还，并带 `Prewarm`、`Clear` 与 `RejectedCount`
* 内置 [`ListPool`、`DictionaryPool`、`HashSetPool`、`QueuePool`、`StackPool`](Runtime/Extra/Creational/Pools.cs)（每泛型保留 64 个已清空集合）

## 快速开始

Unity 2021.3+（C# 9）UPM git URL：`https://github.com/refactor-op/com.refactor.pooling.git`

```csharp
using System.Collections.Generic;
using Refactor.Pooling;
var pool = Pools.Create<List<int>, ListPoolPolicy<int>>(new ListPoolPolicy<int>(), 8);
using (var r = pool.RentScoped()) { r.Value.Add(42); }
using var scratch = ListPool<int>.RentScoped(); // 共享 64 槽位集合池，自动清空归还
```

EditMode 测试（`"testables": ["com.refactor.pooling"]`）：[`PoolingTests`](Tests/PoolingTests.cs)。同系：[`com.refactor.gas`](https://github.com/refactor-op/com.refactor.gas)。[MIT](LICENSE)。
