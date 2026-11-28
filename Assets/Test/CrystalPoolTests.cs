using NUnit.Framework; // thư viện test của Unity (Test Runner dùng cái này)

public class CrystalPoolTests // class chứa các test của CrystalPool
{
    // ===== Nhóm 1: khởi tạo =====

    [Test] // đánh dấu đây là 1 test, Test Runner sẽ tự chạy
    public void Start_HasThreeCrystals()
    {
        var pool = new CrystalPool();           // tạo kho tinh thể với giá trị mặc định
        Assert.AreEqual(3, pool.Current);       // kỳ vọng: bắt đầu trận có đúng 3 tinh thể
    }

    // ===== Nhóm 2: tiêu tinh thể =====

    [Test]
    public void TrySpend_Enough_DeductsAndReturnsTrue()
    {
        var pool = new CrystalPool();           // đang có 3
        Assert.IsTrue(pool.TrySpend(2));        // tiêu 2: phải thành công (trả về true)
        Assert.AreEqual(1, pool.Current);       // 3 - 2 = 1, kiểm tra trừ đúng số
    }

    [Test]
    public void TrySpend_ExactAmount_AllowsReachingZero()
    {
        var pool = new CrystalPool();           // đang có 3
        Assert.IsTrue(pool.TrySpend(3));        // tiêu đúng 3: vẫn phải được (kiểm tra biên >=, không phải >)
        Assert.AreEqual(0, pool.Current);       // còn 0
    }

    [Test]
    public void TrySpend_NotEnough_ReturnsFalseAndKeepsAmount()
    {
        var pool = new CrystalPool();           // đang có 3
        Assert.IsFalse(pool.TrySpend(4));       // tiêu 4: không đủ, phải bị từ chối (false)
        Assert.AreEqual(3, pool.Current);       // bị từ chối thì không được trừ gì
    }

    [Test]
    public void TrySpend_NegativeCost_IsRejected()
    {
        var pool = new CrystalPool();           // đang có 3
        Assert.IsFalse(pool.TrySpend(-1));      // cost âm là dữ liệu sai, phải từ chối
        Assert.AreEqual(3, pool.Current);       // nếu không chặn thì "trừ âm" sẽ thành cộng tinh thể (lỗi ngầm)
    }

    // ===== Nhóm 3: hồi tinh thể =====

    [Test]
    public void Gain_CapsAtMax()
    {
        var pool = new CrystalPool(6);          // bắt đầu với 6
        pool.Gain(5);                           // cộng 5 (như skill Gấu nâu) -> 11 nếu không cắt
        Assert.AreEqual(CrystalPool.MaxAmount, pool.Current); // phải bị cắt ở mức tối đa 8
    }

    [Test]
    public void AdvanceTurn_NoRegenBeforeRound5()
    {
        var pool = new CrystalPool();           // đang có 3
        for (int i = 0; i < 4; i++) pool.AdvanceTurn(); // qua round 1, 2, 3, 4
        Assert.AreEqual(3, pool.Current);       // chưa tới round 5 nên chưa hồi
    }

    [Test]
    public void AdvanceTurn_Round5_Gains2()
    {
        var pool = new CrystalPool();           // đang có 3
        for (int i = 0; i < 5; i++) pool.AdvanceTurn(); // qua tới round 5
        Assert.AreEqual(5, pool.Current);       // round 5 hồi +2: 3 + 2 = 5
    }

    [Test]
    public void AdvanceTurn_Round10_GainsAgain()
    {
        var pool = new CrystalPool();           // đang có 3
        for (int i = 0; i < 10; i++) pool.AdvanceTurn(); // qua tới round 10
        Assert.AreEqual(7, pool.Current);       // hồi 2 lần (round 5 và 10): 3 + 2 + 2 = 7
    }

    [Test]
    public void AdvanceTurn_Regen_CapsAtMax()
    {
        var pool = new CrystalPool(7);          // đang có 7
        for (int i = 0; i < 5; i++) pool.AdvanceTurn(); // tới round 5, hồi +2 -> 9 nếu không cắt
        Assert.AreEqual(CrystalPool.MaxAmount, pool.Current); // bị cắt ở 8
    }
}