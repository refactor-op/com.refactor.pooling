# com.refactor.pooling

[English](README.md) / [简体中文](README.zh-CN.md)

为引用类型对象保留固定数量的空闲位置。池空时按需创建新对象，容量只限制归还后能留在池里的数量。即使同时借出的对象超过容量，池的底层数组也无需扩容。

## 安装

使用支持 C# 9 的 Unity 2021.3 或更高版本。在 **Package Manager → Add package from git URL** 中输入以下地址。

```text
https://github.com/refactor-op/com.refactor.pooling.git
```

## 借用临时列表

首次借出后写入一个 ID，离开 `using` 代码块时列表被清空并归还。第二次借到同一个空列表，`CheckReuse()` 返回 `true`。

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

[PooledScope](Runtime/Pooling.Contract.cs) 是 `ref struct`，应在当前作用域内使用。复制它或手动归还其中的对象可能导致重复归还。手动调用 `Rent()` 时，用 `finally` 调用 `Return(obj)`。多个线程共用同一个池时，调用方需要自行同步。

## 控制复用策略

- [Pools.Create](Runtime/Creational/Pools.cs) 接受正整数容量和实现 [`IPoolPolicy<T>`](Runtime/Pooling.Contract.cs) 的结构体。`Create` 创建实例，`OnRent` 在借出时初始化实例。即使池已满，归还时仍会执行 `OnReturn`，返回 `false` 即拒绝保留该对象。
- [Pool](Runtime/Core/Pool.cs) 优先借出最近归还的对象。`Prewarm(count)` 尝试预先填充空位，`Clear()` 释放对闲置对象的引用。定义 `DEVELOPMENT_BUILD` 后，可用 `RejectedCount` 查看因策略或容量限制而被拒收的归还次数。
- [共享集合池](Runtime/Extra/Creational/Pools.cs) 包括 `ListPool`、`DictionaryPool`、`HashSetPool`、`QueuePool` 和 `StackPool`。每种具体泛型类型最多保留 64 个集合，[归还策略](Runtime/Extra/Core/PoolPolicy.cs)负责清空集合内容。

## 验证

在已安装 Unity Test Framework 的测试项目中，将 `"testables": ["com.refactor.pooling"]` 加入 `Packages/manifest.json` 顶层。已有列表时追加包名。打开 **Window → General → Test Runner**，选择 **EditMode** 并运行 [PoolingTests](Tests/PoolingTests.cs)。六项测试覆盖对象复用、容量限制、归还清理、作用域释放和预热。

[MIT 许可证](LICENSE)
