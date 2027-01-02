using NUnit.Framework;
using Core;

public class AttackResolverTests
{
    // Người đánh: Cá sấu (sát thương 80, bạo 50). Người bị đánh: Gấu nâu (HP 500, né 20, giáp 100)
    private static Fighter NewAttacker() { return new Fighter(AnimalId.CaSau); }
    private static Fighter NewDefender() { return new Fighter(AnimalId.GauXam); }

    // Tạo nhanh hiệu ứng gây sát thương
    private static EffectDef DamageEffect(int hits = 1, float multiplier = 1f, float extraHitChance = 0f)
    {
        return new EffectDef
        {
            Kind = EffectKind.Damage,
            Hits = hits,
            Multiplier = multiplier,
            ExtraHitChance = extraHitChance
        };
    }

    // ===== ResolveHit =====

    [Test]
    public void ResolveHit_Dodged_NoDamageAndNoCritRoll()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(10);                 // 10 < 20 -> né (chỉ có 1 số: nếu tung bạo sẽ báo lỗi)
        var r = AttackResolver.ResolveHit(a, d, 100, false, rng);
        Assert.IsTrue(r.Dodged);
        Assert.AreEqual(0, r.Damage);
        Assert.AreEqual(500, d.Hp);                   // không mất máu
    }

    [Test]
    public void ResolveHit_NormalHit_ArmorReduces()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(50, 60);             // không né, không bạo
        var r = AttackResolver.ResolveHit(a, d, 100, false, rng);
        Assert.IsFalse(r.Dodged);
        Assert.IsFalse(r.Crit);
        Assert.AreEqual(40, r.Damage);                // 80 - 40 (giáp giảm 40%)
        Assert.AreEqual(460, d.Hp);
    }

    [Test]
    public void ResolveHit_Crit_DoublesBeforeArmor()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(50, 10);             // không né, bạo (10 < 50)
        var r = AttackResolver.ResolveHit(a, d, 100, false, rng);
        Assert.IsTrue(r.Crit);
        Assert.AreEqual(120, r.Damage);               // 80 * 2 = 160, trừ giáp 40 = 120
        Assert.AreEqual(380, d.Hp);
    }

    [Test]
    public void ResolveHit_ForceCrit_SkipsCritRoll()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(50);                 // chỉ 1 số cho né; bạo chắc chắn nên không tung bạo
        var r = AttackResolver.ResolveHit(a, d, 100, true, rng);
        Assert.IsTrue(r.Crit);
        Assert.AreEqual(120, r.Damage);
    }

    [Test]
    public void ResolveHit_ForceCrit_CanStillBeDodged()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(10);                 // né
        var r = AttackResolver.ResolveHit(a, d, 100, true, rng);
        Assert.IsTrue(r.Dodged);                      // bạo chắc chắn vẫn bị né được (đúng ý bạn)
        Assert.AreEqual(500, d.Hp);
    }

    [Test]
    public void ResolveHit_MultiplierScalesBaseDamage()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(50, 60);
        var r = AttackResolver.ResolveHit(a, d, 150, false, rng);
        Assert.AreEqual(80, r.Damage);                // 80 * 150% = 120, trừ giáp 40 = 80
    }

    [Test]
    public void ResolveHit_ArmorAbsorbsWeakHit_ZeroDamageButNotDodged()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(50, 60);
        var r = AttackResolver.ResolveHit(a, d, 20, false, rng);
        Assert.IsFalse(r.Dodged);                     // vẫn là "trúng"
        Assert.AreEqual(0, r.Damage);                 // 80 * 20% = 16, giáp giảm 40 -> sàn 0
        Assert.AreEqual(500, d.Hp);
    }

    [Test]
    public void ResolveHit_CritDamageBuff_IncreasesCritDamage()
    {
        var a = NewAttacker(); var d = NewDefender();
        a.Buffs.AddOrRefresh("Buff_SatThuongBao", Stat.SatThuongBao, 50, 3); // +50% sát thương bạo
        var rng = new FakeRandom(50, 10);             // không né, bạo
        var r = AttackResolver.ResolveHit(a, d, 100, false, rng);
        Assert.AreEqual(160, r.Damage);               // 80 * (100 + 150)% = 200, trừ giáp 40 = 160
    }

    // ===== ResolveDamageEffect =====

    [Test]
    public void ResolveDamageEffect_ThreeHits_EachRollsSeparately()
    {
        var a = NewAttacker(); var d = NewDefender();
        // đòn 1: trúng thường, đòn 2: trúng bạo, đòn 3: bị né
        var rng = new FakeRandom(50, 60, 50, 10, 10);
        var results = AttackResolver.ResolveDamageEffect(a, d, DamageEffect(hits: 3), rng);
        Assert.AreEqual(3, results.Count);
        Assert.AreEqual(40, results[0].Damage);       // thường
        Assert.AreEqual(120, results[1].Damage);      // bạo
        Assert.IsTrue(results[2].Dodged);             // né
        Assert.AreEqual(340, d.Hp);                   // 500 - 40 - 120
    }

    [Test]
    public void ResolveDamageEffect_StopsWhenDefenderDies()
    {
        var a = NewAttacker(); var d = NewDefender();
        d.TakeDamage(490);                            // còn 10 HP
        var rng = new FakeRandom(50, 60);             // chỉ đủ số cho 1 đòn (nếu đánh tiếp sẽ báo lỗi)
        var results = AttackResolver.ResolveDamageEffect(a, d, DamageEffect(hits: 3), rng);
        Assert.AreEqual(1, results.Count);            // chết sau đòn 1 thì dừng
        Assert.IsFalse(d.IsAlive);
    }

    [Test]
    public void ResolveDamageEffect_ExtraHit_TriggersBelowChance()
    {
        var a = NewAttacker(); var d = NewDefender();
        // đòn chính (50, 60), tung đòn thêm 10 < 40 -> có, đòn thêm (50, 60)
        var rng = new FakeRandom(50, 60, 10, 50, 60);
        var results = AttackResolver.ResolveDamageEffect(a, d, DamageEffect(extraHitChance: 0.4f), rng);
        Assert.AreEqual(2, results.Count);
        Assert.AreEqual(420, d.Hp);                   // 500 - 40 - 40
    }

    [Test]
    public void ResolveDamageEffect_ExtraHit_NotTriggeredAtChanceBoundary()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(50, 60, 40);        // 40 không nhỏ hơn 40 -> không có đòn thêm
        var results = AttackResolver.ResolveDamageEffect(a, d, DamageEffect(extraHitChance: 0.4f), rng);
        Assert.AreEqual(1, results.Count);
    }

    [Test]
    public void ResolveDamageEffect_NoExtraChance_DoesNotRoll()
    {
        var a = NewAttacker(); var d = NewDefender();
        var rng = new FakeRandom(50, 60);             // chỉ đủ số cho 1 đòn; không được tung xác suất thừa
        var results = AttackResolver.ResolveDamageEffect(a, d, DamageEffect(), rng);
        Assert.AreEqual(1, results.Count);
    }

    // ===== Quokka: con đỡ đòn =====

    // người chơi là Quokka, bot là Cá sấu; cho sẵn đầy tinh thể
    private static CombatState NewQuokkaState()
    {
        var s = new CombatState(AnimalId.Quokka, AnimalId.CaSau);
        s.Player.Crystals.Gain(8);
        return s;
    }

    [Test]
    public void Child_Takes70Percent()
    {
        var s = NewQuokkaState();
        s.Player.ThemCon(1);
        s.Player.NemCon(250);
        var r = Actions.Execute(s, s.Bot, ActionKind.DanhThuong, new FakeRandom(50, 60)); // không né, không bạo: 40
        Assert.AreEqual(28, r.Hits[0].Absorbed);
        Assert.AreEqual(488, s.Player.Hp);
        Assert.AreEqual(222, s.Player.ConHp);
    }

    [Test]
    public void Child_Dies_OverflowGoesToMother()
    {
        var s = NewQuokkaState();
        s.Player.ThemCon(1);
        s.Player.NemCon(10);
        Actions.Execute(s, s.Bot, ActionKind.DanhThuong, new FakeRandom(50, 60));
        Assert.IsFalse(s.Player.CoConDungSan);
        Assert.AreEqual(470, s.Player.Hp);                                // mẹ nhận 40 - 10
    }
}