using System.Collections.Generic;
using NUnit.Framework;
using Refactor.Pooling;

namespace Refactor.Pooling.Tests
{
    public class PoolingTests
    {
        public class MyObject
        {
            public int Value;
            public bool IsReset;
        }

        [Test]
        public void Pool_Return_Calls_OnReturn_WhenFull()
        {
            var pool = Pools.Create<MyObject, MyObjectPolicy>(new MyObjectPolicy(), 1);
            var obj1 = pool.Rent();
            var obj2 = pool.Rent();
            Assert.IsFalse(obj2.IsReset);
            pool.Return(obj1);
            pool.Return(obj2);
            Assert.IsTrue(obj2.IsReset);
#if DEVELOPMENT_BUILD
            Assert.AreEqual(1, pool.RejectedCount);
#endif
        }

        public struct MyObjectPolicy : IPoolPolicy<MyObject>
        {
            public MyObject Create() => new MyObject();

            public void OnRent(MyObject obj)
            {
                obj.IsReset = false;
            }

            public bool OnReturn(MyObject obj)
            {
                obj.Value = 0;
                obj.IsReset = true;
                return true;
            }
        }

        [Test]
        public void Pool_BasicLifecycle_WorksCorrectly()
        {

            var pool = Pools.Create<MyObject, MyObjectPolicy>(new MyObjectPolicy(), 10);

            var obj1 = pool.Rent();
            obj1.Value = 42;

            Assert.IsNotNull(obj1);
            Assert.AreEqual(42, obj1.Value);

            pool.Return(obj1);

            var obj2 = pool.Rent();

            Assert.AreSame(obj1, obj2, "Should be reused");
            Assert.AreEqual(0, obj2.Value, "Should be reset");
            Assert.IsFalse(obj2.IsReset, "OnRent sets IsReset = false");
        }

        [Test]
        public void Pool_CapacityLimit_Works()
        {

            var pool = Pools.Create<MyObject, MyObjectPolicy>(new MyObjectPolicy(), 1);

            var obj1 = pool.Rent();
            var obj2 = pool.Rent();

            pool.Return(obj1);
            pool.Return(obj2);

#if DEVELOPMENT_BUILD
            Assert.AreEqual(1, pool.RejectedCount);
#endif
        }

        [Test]
        public void ListPool_SharedInstance_Works()
        {

            var list = ListPool<int>.Rent();
            list.Add(1);
            list.Add(2);

            Assert.AreEqual(2, list.Count);

            ListPool<int>.Return(list);

            var list2 = ListPool<int>.Rent();
            Assert.AreEqual(0, list2.Count, "List should be cleared on return");
            Assert.AreSame(list, list2, "Should reuse list");
            ListPool<int>.Return(list2);
        }

        [Test]
        public void Scoped_Rent_AutoReturns()
        {

            var pool = Pools.Create<MyObject, MyObjectPolicy>(new MyObjectPolicy(), 10);
            MyObject capturedObj = null;

            using (var scope = pool.RentScoped())
            {
                capturedObj = scope.Value;
                Assert.IsNotNull(capturedObj);
            }

            var nextObj = pool.Rent();
            Assert.AreSame(capturedObj, nextObj);
        }

        [Test]
        public void Prewarm_PopulatesPool()
        {

            var pool = Pools.Create<MyObject, MyObjectPolicy>(new MyObjectPolicy(), 10);

            pool.Prewarm(5);

            var objs = new List<MyObject>();
            for(int i=0; i<5; i++)
            {
                objs.Add(pool.Rent());
            }

            foreach(var obj in objs)
            {
                Assert.IsNotNull(obj);
            }
        }
    }
}
