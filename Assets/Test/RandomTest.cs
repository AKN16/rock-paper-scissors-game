using System.Collections.Generic;
using NUnit.Framework;
using Core;

// Bộ tung xúc xắc GIẢ: cho ra đúng những số mình đưa vào, theo thứ tự. Dùng để test có kết quả cố định
public class FakeRandom : IRandom
{
    private readonly Queue<int> values; // hàng đợi các số sẽ trả về lần lượt

    public FakeRandom(params int[] values)
    {
        this.values = new Queue<int>(values);
    }

    public int Range(int minInclusive, int maxExclusive)
    {
        return values.Dequeue(); // mỗi lần gọi lấy 1 số ra khỏi hàng đợi
    }
}

public class RandomTests
{
    // ===== Roll =====

    [Test]
    public void Roll_ValueBelowPercent_ReturnsTrue()
    {
        var rng = new FakeRandom(49);
        Assert.IsTrue(rng.Roll(50));    // 49 < 50 nên trúng
    }

    [Test]
    public void Roll_ValueEqualsPercent_ReturnsFalse()
    {
        var rng = new FakeRandom(50);
        Assert.IsFalse(rng.Roll(50));   // 50 không nhỏ hơn 50 nên trượt (50% = các số 0..49)
    }

    [Test]
    public void Roll_ZeroPercent_NeverHits()
    {
        var rng = new FakeRandom(0);
        Assert.IsFalse(rng.Roll(0));    // dù ra số nhỏ nhất (0) cũng trượt
    }

    [Test]
    public void Roll_HundredPercent_AlwaysHits()
    {
        var rng = new FakeRandom(99);
        Assert.IsTrue(rng.Roll(100));   // dù ra số lớn nhất (99) vẫn trúng
    }

    [Test]
    public void Roll_NegativePercent_NeverHits()
    {
        var rng = new FakeRandom(0);
        Assert.IsFalse(rng.Roll(-10));  // xác suất âm thì không bao giờ trúng
    }

    // ===== SystemRandom =====

    [Test]
    public void SystemRandom_Range_StaysInBounds()
    {
        var rng = new SystemRandom(123);
        for (int i = 0; i < 1000; i++)
        {
            int v = rng.Range(0, 100);
            Assert.GreaterOrEqual(v, 0);   // không nhỏ hơn 0
            Assert.Less(v, 100);           // luôn nhỏ hơn 100
        }
    }

    [Test]
    public void SystemRandom_SameSeed_SameSequence()
    {
        var a = new SystemRandom(42);
        var b = new SystemRandom(42);
        for (int i = 0; i < 20; i++)
            Assert.AreEqual(a.Range(0, 100), b.Range(0, 100)); // cùng seed thì ra cùng dãy số
    }
}