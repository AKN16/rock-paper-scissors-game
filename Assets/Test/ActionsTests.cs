using NUnit.Framework;
using Core;

public class ActionsTests
{
    // Tạo trận với bên người chơi và bot tuỳ chọn
    private static CombatState NewState(AnimalId player, AnimalId bot)
    {
        return new CombatState(player, bot);
    }

    // ===== GetSkill =====

    [Test]
    public void GetSkill_ReturnsCorrectSlot()
    {
        var f = new Fighter(AnimalId.BaoDom);
        Assert.AreEqual(SkillId.Vo, Actions.GetSkill(f, ActionKind.DanhThuong).Id);     // thường = Skills[0]
        Assert.AreEqual(SkillId.SanMoi, Actions.GetSkill(f, ActionKind.Skill).Id);      // skill = Skills[1]
        Assert.AreEqual(SkillId.CanXuyenSo, Actions.GetSkill(f, ActionKind.Ulti).Id);   // ulti = Skills[2]
        Assert.IsNull(Actions.GetSkill(f, ActionKind.BoLuot));                          // bỏ lượt không có chiêu
    }

    // ===== CanUse / MustSkipTurn =====

    [Test]
    public void CanUse_DependsOnCrystals()
    {
        var f = new Fighter(AnimalId.BaoDom);                       // 3 tinh thể: thường 0, skill 2, ulti 3
        Assert.IsTrue(Actions.CanUse(f, ActionKind.DanhThuong));
        Assert.IsTrue(Actions.CanUse(f, ActionKind.Skill));
        Assert.IsTrue(Actions.CanUse(f, ActionKind.Ulti));
        f.Crystals.TrySpend(2);                                     // còn 1
        Assert.IsTrue(Actions.CanUse(f, ActionKind.DanhThuong));
        Assert.IsFalse(Actions.CanUse(f, ActionKind.Skill));        // 1 < 2
        Assert.IsFalse(Actions.CanUse(f, ActionKind.Ulti));         // 1 < 3
    }

    [Test]
    public void MustSkipTurn_FreeBasicAttack_NeverSkips()
    {
        var f = new Fighter(AnimalId.BaoDom);                       // đánh thường miễn phí
        f.Crystals.TrySpend(3);                                     // hết tinh thể
        Assert.IsFalse(Actions.MustSkipTurn(f));                    // vẫn đánh thường được
    }

    [Test]
    public void MustSkipTurn_GauNauWithoutCrystals_MustSkip()
    {
        var f = new Fighter(AnimalId.GauXam);                       // đánh thường tốn 1 tinh thể
        f.Crystals.TrySpend(3);                                     // hết tinh thể
        Assert.IsTrue(Actions.MustSkipTurn(f));                     // mất lượt
        f.Crystals.Gain(1);                                         // có 1 tinh thể
        Assert.IsFalse(Actions.MustSkipTurn(f));                    // đủ cho 1 cú Tát
    }

    // ===== Execute: đánh thường =====

    [Test]
    public void Execute_BasicAttack_FreeAndDealsDamage()
    {
        var s = NewState(AnimalId.BaoDom, AnimalId.GauXam);
        var rng = new FakeRandom(50, 60);                           // không né, không bạo
        var r = Actions.Execute(s, s.Player, ActionKind.DanhThuong, rng);
        Assert.IsTrue(r.Performed);
        Assert.AreEqual(1, r.Hits.Count);
        Assert.AreEqual(460, s.Bot.Hp);                             // 80 - 40 giáp = 40
        Assert.AreEqual(3, s.Player.Crystals.Current);              // đánh thường của Báo đốm không tốn tinh thể
    }

    [Test]
    public void Execute_GauNauBasicAttack_SpendsOneCrystal()
    {
        var s = NewState(AnimalId.GauXam, AnimalId.BaoDom);
        var rng = new FakeRandom(50, 60, 50);                       // đòn chính, rồi tung đòn thêm (50 >= 40: không có)
        var r = Actions.Execute(s, s.Player, ActionKind.DanhThuong, rng);
        Assert.IsTrue(r.Performed);
        Assert.AreEqual(2, s.Player.Crystals.Current);              // 3 - 1
        Assert.AreEqual(460, s.Bot.Hp);
    }

    // ===== Execute: skill buff =====

    [Test]
    public void Execute_BuffSkill_SpendsCrystalsAndAppliesBuffs()
    {
        var s = NewState(AnimalId.BaoDom, AnimalId.GauXam);
        var r = Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom(99)); // Săn mồi: 99: nội tại Báo không kích hoạt
        Assert.IsTrue(r.Performed);
        Assert.AreEqual(0, r.Hits.Count);                           // skill này không gây sát thương
        Assert.AreEqual(1, s.Player.Crystals.Current);              // 3 - 2
        Assert.AreEqual(50, s.Player.Buffs.GetTotal(Stat.Ne));      // +50% né
        Assert.AreEqual(20, s.Player.Buffs.GetTotal(Stat.TiLeBao)); // +20% bạo
        Assert.AreEqual(2, s.Player.Buffs.Buffs[0].RemainingRounds);// 2 round
    }

    [Test]
    public void Execute_BuffSkillTwice_RefreshesAndDoesNotStack()
    {
        var s = NewState(AnimalId.BaoDom, AnimalId.GauXam);
        Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom(99)); // dùng lần 1
        s.EndRound();                                               // qua 1 round: còn 1 round
        s.Player.Crystals.Gain(2);                                  // có lại đủ tinh thể
        Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom(99)); // dùng lần 2
        Assert.AreEqual(2, s.Player.Buffs.Buffs.Count);             // vẫn chỉ 2 buff (né, bạo)
        Assert.AreEqual(50, s.Player.Buffs.GetTotal(Stat.Ne));      // không cộng dồn
        Assert.AreEqual(2, s.Player.Buffs.Buffs[0].RemainingRounds);// làm mới về 2 round
    }

    // ===== Execute: ulti =====

    [Test]
    public void Execute_Ulti_ForceCritDamage()
    {
        var s = NewState(AnimalId.BaoDom, AnimalId.GauXam);
        var rng = new FakeRandom(50);                               // không né; bạo chắc chắn nên không tung bạo
        var r = Actions.Execute(s, s.Player, ActionKind.Ulti, rng);
        Assert.IsTrue(r.Performed);
        Assert.AreEqual(0, s.Player.Crystals.Current);              // 3 - 3
        Assert.AreEqual(380, s.Bot.Hp);                             // 80 * 2 = 160, trừ giáp 40 = 120
    }

    // ===== Execute: hồi tinh thể =====

    [Test]
    public void Execute_GauNauSashimi_SpendsThenGainsCrystals()
    {
        var s = NewState(AnimalId.GauXam, AnimalId.BaoDom);
        var r = Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom()); // Ăn sashimi: tốn 3, hồi 6
        Assert.IsTrue(r.Performed);
        Assert.AreEqual(6, s.Player.Crystals.Current);              // 3 - 3 + 6
    }

    // ===== Execute: từ chối =====

    [Test]
    public void Execute_NotEnoughCrystals_RejectedAndNothingChanges()
    {
        var s = NewState(AnimalId.BaoDom, AnimalId.GauXam);
        s.Player.Crystals.TrySpend(2);                              // còn 1
        var r = Actions.Execute(s, s.Player, ActionKind.Ulti, new FakeRandom()); // ulti cần 3
        Assert.IsFalse(r.Performed);
        Assert.AreEqual(1, s.Player.Crystals.Current);              // không bị trừ
        Assert.AreEqual(500, s.Bot.Hp);                             // đối thủ không mất máu
    }

    [Test]
    public void Execute_WhenCombatOver_Rejected()
    {
        var s = NewState(AnimalId.BaoDom, AnimalId.GauXam);
        s.Bot.TakeDamage(9999);                                     // trận đã kết thúc
        var r = Actions.Execute(s, s.Player, ActionKind.DanhThuong, new FakeRandom());
        Assert.IsFalse(r.Performed);
    }

    // ===== Execute: bỏ lượt =====

    [Test]
    public void Execute_BoLuot_OnlyValidWhenNoActionAffordable()
    {
        var s = NewState(AnimalId.GauXam, AnimalId.BaoDom);
        var early = Actions.Execute(s, s.Player, ActionKind.BoLuot, new FakeRandom()); // đang có 3 tinh thể
        Assert.IsFalse(early.Skipped);                              // chưa được bỏ lượt
        s.Player.Crystals.TrySpend(3);                              // hết tinh thể
        var late = Actions.Execute(s, s.Player, ActionKind.BoLuot, new FakeRandom());
        Assert.IsTrue(late.Skipped);                                // giờ mới được mất lượt
        Assert.IsFalse(late.Performed);
    }

    // ===== Luật mới =====

    [Test]
    public void SanMoi_Passive_AddsCritOnTopOfSkillBuff()
    {
        var s = NewState(AnimalId.BaoDom, AnimalId.GauXam);
        Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom(10)); // 10 < 20: nội tại kích hoạt
        Assert.AreEqual(50, s.Player.Buffs.GetTotal(Stat.TiLeBao));         // 20 (skill) + 30 (nội tại)
    }

    [Test]
    public void CuongNo_Passive_AddsOneSlapWithBuffedCrit()
    {
        var s = NewState(AnimalId.GauXam, AnimalId.BaoDom);
        s.Player.Crystals.Gain(1);                                          // đủ 4 cho ulti
        var r = Actions.Execute(s, s.Player, ActionKind.Ulti, new FakeRandom(10, 50, 10)); // trúng nội tại, không né, bạo
        Assert.AreEqual(1, r.Hits.Count);
        Assert.AreEqual(160, r.Hits[0].Damage);                             // 80 * 250% - 40
    }

    [Test]
    public void CuongNo_ExtraHitChanceBecomes70_ForTwoRounds()
    {
        var s = NewState(AnimalId.GauXam, AnimalId.BaoDom);
        s.Player.Crystals.Gain(5);
        Actions.Execute(s, s.Player, ActionKind.Ulti, new FakeRandom(99));  // nội tại không kích hoạt
        s.EndRound();
        var r = Actions.Execute(s, s.Player, ActionKind.DanhThuong, new FakeRandom(50, 60, 69, 50, 60)); // 69 < 70
        Assert.AreEqual(2, r.Hits.Count);
        s.EndRound();                                                       // hết 2 round
        Assert.AreEqual(0, s.Player.Buffs.GetTotal(Stat.TiLeDoiDon));
    }

    [Test]
    public void ChienThuat_HitsEveryRound_PiercesArmor_NoStack()
    {
        var s = NewState(AnimalId.Soi, AnimalId.CaSau);
        s.StartRound(s.Player);
        var r = Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom());
        Assert.AreEqual(0, r.Hits.Count);                                   // chưa đánh ngay
        RoundRunner.EndOfRound(s, new FakeRandom(50, 60));
        Assert.AreEqual(484, s.Bot.Hp);                                     // 16, không trừ giáp
        s.StartRound(s.Player);
        s.Player.Crystals.Gain(2);
        Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom());   // bật lại
        var hits = RoundRunner.EndOfRound(s, new FakeRandom(50, 10));       // bạo
        Assert.AreEqual(1, hits.Count);                                     // không cộng dồn
        Assert.AreEqual(452, s.Bot.Hp);                                     // 484 - 32
    }

    [Test]
    public void DanhHoiDong_FiveWolvesRollSeparately()
    {
        var s = NewState(AnimalId.Soi, AnimalId.CaSau);
        var rng = new FakeRandom(50, 60, 50, 60, 50, 10, 50, 10, 10);       // chính thường, rồi phụ: thường, bạo, bạo, né
        var r = Actions.Execute(s, s.Player, ActionKind.Ulti, rng);
        Assert.AreEqual(5, r.Hits.Count);
        Assert.AreEqual(380, s.Bot.Hp);                                     // 40 + 0 + 40 + 40 + 0 (né)
    }

    // ===== Quokka: sinh con, ném con =====

    // người chơi là Quokka, bot là Cá sấu; cho sẵn đầy tinh thể
    private static CombatState NewQuokkaState()
    {
        var s = new CombatState(AnimalId.Quokka, AnimalId.CaSau);
        s.Player.Crystals.Gain(8);
        return s;
    }

    [Test]
    public void SinhSan_AddsChildrenToPouch_NotOnField()
    {
        var s = NewQuokkaState();
        Actions.Execute(s, s.Player, ActionKind.Skill, new FakeRandom(2)); // tung ra 2 con
        Assert.AreEqual(2, s.Player.ConTrongTui);
        Assert.IsFalse(s.Player.CoConDungSan);
    }

    [Test]
    public void Ulti_WithChild_ThrowsIt_NoDodgeBuff()
    {
        var s = NewQuokkaState();
        s.Player.ThemCon(1);                                              // đúng 1 con, ném xong túi rỗng
        Actions.Execute(s, s.Player, ActionKind.Ulti, new FakeRandom());
        Assert.AreEqual(250, s.Player.ConHp);                             // 50% của 500
        Assert.AreEqual(0, s.Player.ConTrongTui);
        Assert.AreEqual(0, s.Player.Buffs.GetTotal(Stat.Ne));
    }

    [Test]
    public void Ulti_EmptyPouch_GivesDodgeForTwoRounds()
    {
        var s = NewQuokkaState();
        Actions.Execute(s, s.Player, ActionKind.Ulti, new FakeRandom());
        Assert.AreEqual(30, s.Player.Buffs.GetTotal(Stat.Ne));
        s.EndRound();
        Assert.AreEqual(30, s.Player.Buffs.GetTotal(Stat.Ne));
        s.EndRound();
        Assert.AreEqual(0, s.Player.Buffs.GetTotal(Stat.Ne));
    }
}
