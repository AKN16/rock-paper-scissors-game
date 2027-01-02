using NUnit.Framework;
using Core;

public class FighterTests
{
    // ===== Khởi tạo =====

    [Test]
    public void New_StartsFullHpWith3Crystals()
    {
        var f = new Fighter(AnimalId.CaSau);
        Assert.AreEqual(500, f.Hp);                 // vào trận đầy máu
        Assert.AreEqual(3, f.Crystals.Current);     // 3 tinh thể ban đầu
        Assert.IsTrue(f.IsAlive);                   // còn sống
    }

    // ===== HP =====

    [Test]
    public void TakeDamage_ReducesHp()
    {
        var f = new Fighter(AnimalId.CaSau);
        f.TakeDamage(120);
        Assert.AreEqual(380, f.Hp);                 // 500 - 120
    }

    [Test]
    public void TakeDamage_Overkill_FloorsAtZeroAndDies()
    {
        var f = new Fighter(AnimalId.CaSau);
        f.TakeDamage(9999);
        Assert.AreEqual(0, f.Hp);                   // không âm
        Assert.IsFalse(f.IsAlive);                  // chết
    }

    [Test]
    public void Heal_CapsAtMaxHp()
    {
        var f = new Fighter(AnimalId.CaSau);
        f.TakeDamage(100);                          // còn 400
        f.Heal(500);                                // hồi quá tay
        Assert.AreEqual(500, f.Hp);                 // bị kẹp ở MaxHp
    }

    [Test]
    public void IsLowHp_BoundaryIsStrictlyBelow()
    {
        var f = new Fighter(AnimalId.CaSau);
        f.TakeDamage(350);                          // còn 150 = đúng 30%
        Assert.IsFalse(f.IsLowHp(0.3f));            // chưa tính là "dưới 30%"
        f.TakeDamage(1);                            // còn 149
        Assert.IsTrue(f.IsLowHp(0.3f));             // giờ mới tính
    }

    // ===== Chỉ số gốc =====

    [Test]
    public void FullHp_StatsAreBase()
    {
        var f = new Fighter(AnimalId.CaSau);
        Assert.AreEqual(100, f.GetArmor());         // giáp gốc
        Assert.AreEqual(20, f.GetDodgeForRoll());   // né gốc 0,2 -> 20
        Assert.AreEqual(50, f.GetCritRateForRoll());// bạo gốc 0,5 -> 50
    }

    // ===== Nội tại HP dưới 30% =====

    [Test]
    public void CaSau_LowHp_PassiveBoostsArmorAndDodge()
    {
        var f = new Fighter(AnimalId.CaSau);
        f.TakeDamage(351);                          // còn 149 < 30%
        Assert.AreEqual(150, f.GetArmor());         // giáp +50% theo gốc: 100 * 1,5
        Assert.AreEqual(30, f.GetDodgeForRoll());   // né 20 + 10
    }

    [Test]
    public void CaSau_HealAboveThreshold_PassiveDisappears()
    {
        var f = new Fighter(AnimalId.CaSau);
        f.TakeDamage(351);                          // còn 149: nội tại đang bật
        Assert.AreEqual(150, f.GetArmor());
        f.Heal(1);                                  // lên 150 = đúng 30%: không còn "dưới 30%"
        Assert.AreEqual(100, f.GetArmor());         // hiệu ứng mất ngay (kiểu Hồ Đào)
        Assert.AreEqual(20, f.GetDodgeForRoll());   // né cũng về gốc
    }

    [Test]
    public void BaoDom_LowHp_PanicLowersCritAndRaisesDodge()
    {
        var f = new Fighter(AnimalId.BaoDom);
        f.TakeDamage(351);                          // còn 149
        Assert.AreEqual(10, f.GetCritRateForRoll());// bạo 50 - 40
        Assert.AreEqual(70, f.GetDodgeForRoll());   // né 20 + 50
    }

    [Test]
    public void LowHp_PassiveAndSkillBuff_StackAdditively()
    {
        var f = new Fighter(AnimalId.CaSau);
        f.Buffs.AddOrRefresh("CaSau_Skill", Stat.Giap, 80, 2, theoGoc: true); // skill +80% giáp
        f.TakeDamage(351);                          // nội tại +50%
        Assert.AreEqual(230, f.GetArmor());         // 100 * (1 + 0,8 + 0,5) = 230, không nhân chồng
    }

    [Test]
    public void LowHp_DodgeIsCappedAt90WhenRolling()
    {
        var f = new Fighter(AnimalId.BaoDom);
        f.Buffs.AddOrRefresh("BaoDom_Skill", Stat.Ne, 50, 2); // skill +50% né
        f.TakeDamage(351);                          // nội tại +50% né
        Assert.AreEqual(90, f.GetDodgeForRoll());   // 20 + 50 + 50 = 120, kẹp về 90
    }

    [Test]
    public void Animal_WithoutHpPassive_LowHp_StatsStayBase()
    {
        var f = new Fighter(AnimalId.GauXam);
        f.TakeDamage(400);                          // còn 100, rất thấp
        Assert.AreEqual(100, f.GetArmor());         // Gấu nâu không có nội tại theo HP
        Assert.AreEqual(20, f.GetDodgeForRoll());
    }

    // ===== Quokka: túi con =====

    // người chơi là Quokka, bot là Cá sấu; cho sẵn đầy tinh thể
    private static CombatState NewQuokkaState()
    {
        var s = new CombatState(AnimalId.Quokka, AnimalId.CaSau);
        s.Player.Crystals.Gain(8);
        return s;
    }

    [Test]
    public void Pouch_CapsAtFive()
    {
        var s = NewQuokkaState();
        s.Player.ThemCon(4);
        s.Player.ThemCon(2);
        Assert.AreEqual(5, s.Player.ConTrongTui);
    }
}