using NUnit.Framework;

public class StatCalculatorTests
{
    // ===== Giáp =====

    [Test]
    public void GetArmor_NoBonus_ReturnsBase()
    {
        Assert.AreEqual(100, StatCalculator.GetArmor(100, 0));       // không buff thì giữ giáp gốc
    }

    [Test]
    public void GetArmor_Bonus80Percent_Returns180()
    {
        Assert.AreEqual(180, StatCalculator.GetArmor(100, 80));      // 100 * 1,8 = 180
    }

    [Test]
    public void GetArmor_BonusesSummedThenAppliedToBase()
    {
        // +80% +20% +50% = +150% cộng gộp rồi nhân giáp gốc: 100 * 2,5 = 250 (kiểu Genshin)
        // nếu nhân chồng sẽ ra 324, test này bắt lỗi đó
        Assert.AreEqual(250, StatCalculator.GetArmor(100, 80 + 20 + 50));
    }

    [Test]
    public void GetArmor_RoundsToNearest()
    {
        // 115 * 1,10 = 126,5 -> làm tròn lên 127
        Assert.AreEqual(127, StatCalculator.GetArmor(115, 10));
    }

    [Test]
    public void GetArmor_HeavyDebuff_NeverBelowZero()
    {
        // 100 * (1 - 1,5) = -50, phải bị chặn ở 0
        Assert.AreEqual(0, StatCalculator.GetArmor(100, -150));
    }

    // ===== Né =====

    [Test]
    public void GetDodgeForRoll_NoBonus_ReturnsBase()
    {
        Assert.AreEqual(20, StatCalculator.GetDodgeForRoll(20, 0));
    }

    [Test]
    public void GetDodgeForRoll_AddsBonus()
    {
        Assert.AreEqual(70, StatCalculator.GetDodgeForRoll(20, 50)); // 20 + 50 = 70
    }

    [Test]
    public void GetDodgeForRoll_CapsAt90()
    {
        Assert.AreEqual(90, StatCalculator.GetDodgeForRoll(20, 100)); // 120 bị kẹp về 90
    }

    [Test]
    public void GetDodgeForRoll_NegativeResult_FloorsAtZero()
    {
        Assert.AreEqual(0, StatCalculator.GetDodgeForRoll(20, -50));  // -30 bị kẹp về 0
    }

    // ===== Bạo =====

    [Test]
    public void GetCritRateForRoll_AddsBonus()
    {
        Assert.AreEqual(80, StatCalculator.GetCritRateForRoll(50, 30)); // 50 + 30 = 80
    }

    [Test]
    public void GetCritRateForRoll_CapsAt100()
    {
        Assert.AreEqual(100, StatCalculator.GetCritRateForRoll(50, 70)); // 120 bị kẹp về 100
    }

    [Test]
    public void GetCritRateForRoll_NegativeResult_FloorsAtZero()
    {
        Assert.AreEqual(0, StatCalculator.GetCritRateForRoll(50, -80));  // -30 bị kẹp về 0
    }
}