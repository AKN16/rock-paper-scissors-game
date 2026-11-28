using NUnit.Framework; // thư viện test của Unity

public class DamageCalculatorTests // class chứa các test của DamageCalculator
{
    // ===== Nhóm 1: đòn thường (không bạo) =====

    [Test]
    public void Calculate_NoCrit_ArmorReduces40Percent()
    {
        // đòn 80, giáp 100 -> giáp giảm 40% * 100 = 40 -> 80 - 40 = 40
        int result = DamageCalculator.Calculate(80, false, 100, 100);
        Assert.AreEqual(40, result);
    }

    [Test]
    public void Calculate_NoArmor_TakesFullDamage()
    {
        // giáp 0 thì không giảm gì, nhận đủ 80
        int result = DamageCalculator.Calculate(80, false, 100, 0);
        Assert.AreEqual(80, result);
    }

    // ===== Nhóm 2: bạo kích =====

    [Test]
    public void Calculate_Crit_MultipliesBeforeArmor()
    {
        // bạo +100% nên 80 -> 160, SAU ĐÓ mới trừ giáp 40 -> 120
        // nếu trừ giáp trước rồi nhân bạo thì sẽ ra (80-40)*2 = 80, test này bắt lỗi sai thứ tự đó
        int result = DamageCalculator.Calculate(80, true, 100, 100);
        Assert.AreEqual(120, result);
    }

    [Test]
    public void Calculate_Crit_CustomCritDamagePercent()
    {
        // sát thương bạo +50% -> 80 * 150% = 120, trừ giáp 40 -> 80
        int result = DamageCalculator.Calculate(80, true, 50, 100);
        Assert.AreEqual(80, result);
    }

    // ===== Nhóm 3: sàn 0 =====

    [Test]
    public void Calculate_DamageBelowArmorReduction_ReturnsZero()
    {
        // đòn 30 nhưng giáp giảm 40 -> 30 - 40 = -10, phải bị chặn ở 0
        int result = DamageCalculator.Calculate(30, false, 100, 100);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Calculate_ZeroDamage_ReturnsZero()
    {
        // sát thương gốc 0 thì kết quả 0, không bị âm dù giáp bao nhiêu
        int result = DamageCalculator.Calculate(0, false, 100, 100);
        Assert.AreEqual(0, result);
    }

    // ===== Nhóm 4: làm tròn =====

    [Test]
    public void ApplyPercent_FractionHalf_RoundsUp()
    {
        // 50% của 25 = 12,5 -> phần thập phân = 0,5 thì +1 -> 13
        Assert.AreEqual(13, DamageCalculator.ApplyPercent(25, 50));
    }

    [Test]
    public void ApplyPercent_FractionBelowHalf_RoundsDown()
    {
        // 44% của 10 = 4,4 -> phần thập phân < 0,5 thì bỏ -> 4
        Assert.AreEqual(4, DamageCalculator.ApplyPercent(10, 44));
    }

    [Test]
    public void ApplyPercent_FractionAboveHalf_RoundsUp()
    {
        // 45% của 10 = 4,5 -> làm tròn lên -> 5 
        Assert.AreEqual(5, DamageCalculator.ApplyPercent(10, 45));
    }

    [Test]
    public void Calculate_ArmorReductionIsRounded()
    {
        // giáp 114 -> 40% = 45,6 -> làm tròn thành 46 -> đòn 100 - 46 = 54
        int result = DamageCalculator.Calculate(100, false, 100, 114);
        Assert.AreEqual(54, result);
    }
}