using System;
using DevToolkit;
using NUnit.Framework;

namespace DevToolkit.Tests
{
    public class ObjectPoolTests
    {
        private sealed class Item
        {
            public int Id;
            public bool Active;
        }

        [Test]
        public void Constructor_ReportsCapacity()
        {
            var pool = new ObjectPool<Item>(8, () => new Item());
            Assert.That(pool.Capacity, Is.EqualTo(8));
            Assert.That(pool.CountAvailable, Is.EqualTo(0));
            Assert.That(pool.CountInUse, Is.EqualTo(0));
        }

        [Test]
        public void Constructor_RejectsInvalidArguments()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ObjectPool<Item>(-1, () => new Item()));
            Assert.Throws<ArgumentNullException>(() => new ObjectPool<Item>(4, null));
        }

        [Test]
        public void Get_WhenEmpty_UsesFactoryAndTracksInUse()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(4, () =>
            {
                created++;
                return new Item { Id = created };
            });

            Item first = pool.Get();
            Item second = pool.Get();

            Assert.That(first, Is.Not.Null);
            Assert.That(second, Is.Not.Null);
            Assert.That(first, Is.Not.SameAs(second));
            Assert.That(created, Is.EqualTo(2));
            Assert.That(pool.CountInUse, Is.EqualTo(2));
            Assert.That(pool.CountAvailable, Is.EqualTo(0));
        }

        [Test]
        public void Get_ReusesReleasedInstance()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(4, () =>
            {
                created++;
                return new Item();
            });

            Item item = pool.Get();
            pool.Release(item);
            Item again = pool.Get();

            Assert.That(again, Is.SameAs(item));
            Assert.That(created, Is.EqualTo(1));
            Assert.That(pool.CountInUse, Is.EqualTo(1));
            Assert.That(pool.CountAvailable, Is.EqualTo(0));
        }

        [Test]
        public void Get_And_Release_RoundTripKeepsCountsConsistent()
        {
            var pool = new ObjectPool<Item>(4, () => new Item());
            Item a = pool.Get();
            Item b = pool.Get();
            Assert.That(pool.CountInUse, Is.EqualTo(2));
            Assert.That(pool.CountAvailable, Is.EqualTo(0));

            pool.Release(a);
            Assert.That(pool.CountInUse, Is.EqualTo(1));
            Assert.That(pool.CountAvailable, Is.EqualTo(1));

            pool.Release(b);
            Assert.That(pool.CountInUse, Is.EqualTo(0));
            Assert.That(pool.CountAvailable, Is.EqualTo(2));
        }

        [Test]
        public void Release_Twice_Throws()
        {
            var pool = new ObjectPool<Item>(4, () => new Item());
            Item item = pool.Get();
            pool.Release(item);

            Assert.Throws<InvalidOperationException>(() => pool.Release(item));
            Assert.That(pool.CountAvailable, Is.EqualTo(1));
            Assert.That(pool.CountInUse, Is.EqualTo(0));
        }

        [Test]
        public void Release_ItemFromDifferentPool_Throws()
        {
            var poolA = new ObjectPool<Item>(4, () => new Item());
            var poolB = new ObjectPool<Item>(4, () => new Item());
            Item item = poolA.Get();

            Assert.Throws<InvalidOperationException>(() => poolB.Release(item));
            Assert.That(poolA.CountInUse, Is.EqualTo(1));
            Assert.That(poolB.CountInUse, Is.EqualTo(0));
            Assert.That(poolB.CountAvailable, Is.EqualTo(0));
        }

        [Test]
        public void Release_Null_Throws()
        {
            var pool = new ObjectPool<Item>(4, () => new Item());
            Assert.Throws<ArgumentNullException>(() => pool.Release(null));
        }

        [Test]
        public void Get_CallsOnGet_And_Release_CallsOnRelease()
        {
            int gets = 0;
            int releases = 0;
            var pool = new ObjectPool<Item>(
                4,
                () => new Item(),
                item => { gets++; item.Active = true; },
                item => { releases++; item.Active = false; });

            Item item = pool.Get();
            Assert.That(gets, Is.EqualTo(1));
            Assert.That(item.Active, Is.True);

            pool.Release(item);
            Assert.That(releases, Is.EqualTo(1));
            Assert.That(item.Active, Is.False);

            Item reused = pool.Get();
            Assert.That(gets, Is.EqualTo(2));
            Assert.That(reused.Active, Is.True);
        }

        [Test]
        public void Prewarm_FillsAvailableUpToCapacity()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(3, () =>
            {
                created++;
                return new Item();
            });

            pool.Prewarm(2);
            Assert.That(pool.CountAvailable, Is.EqualTo(2));
            Assert.That(pool.CountInUse, Is.EqualTo(0));
            Assert.That(created, Is.EqualTo(2));

            pool.Prewarm(10);
            Assert.That(pool.CountAvailable, Is.EqualTo(3));
            Assert.That(pool.Capacity, Is.EqualTo(3));
            Assert.That(created, Is.EqualTo(3));

            pool.Prewarm(1);
            Assert.That(pool.CountAvailable, Is.EqualTo(3));
            Assert.That(created, Is.EqualTo(3));
        }

        [Test]
        public void Prewarm_NegativeCount_Throws()
        {
            var pool = new ObjectPool<Item>(3, () => new Item());
            Assert.Throws<ArgumentOutOfRangeException>(() => pool.Prewarm(-1));
        }

        [Test]
        public void Clear_DropsAvailableOnly()
        {
            var pool = new ObjectPool<Item>(4, () => new Item());
            pool.Prewarm(2);
            Item inUse = pool.Get();
            Assert.That(pool.CountAvailable, Is.EqualTo(1));
            Assert.That(pool.CountInUse, Is.EqualTo(1));

            pool.Clear();
            Assert.That(pool.CountAvailable, Is.EqualTo(0));
            Assert.That(pool.CountInUse, Is.EqualTo(1));

            // The cleared instances were dropped, so the next Get creates fresh ones.
            Item fresh = pool.Get();
            Assert.That(fresh, Is.Not.SameAs(inUse));

            // An item checked out before Clear can still be released normally.
            pool.Release(inUse);
            Assert.That(pool.CountInUse, Is.EqualTo(1));
            Assert.That(pool.CountAvailable, Is.EqualTo(1));
        }

        [Test]
        public void Factory_ReturningNull_Throws()
        {
            var pool = new ObjectPool<Item>(4, () => null);
            Assert.Throws<InvalidOperationException>(() => pool.Get());
            Assert.That(pool.CountInUse, Is.EqualTo(0));
            Assert.That(pool.CountAvailable, Is.EqualTo(0));
        }
    }
}
