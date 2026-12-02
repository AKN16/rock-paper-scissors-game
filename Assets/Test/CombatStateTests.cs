using System;
using NUnit.Framework;
using Core;

public class CombatStateTests
{
    // Tạo nhanh 1 trận: người chơi Cá sấu, bot Báo đốm
    private static CombatState NewState()
    {
        return new CombatState(AnimalId.CaSau, AnimalId.BaoDom);
    }

    // ===== Khởi tạo =====

    [Test]
    public void New_StartsAtRoundZeroNotOver()
    {
        var s = NewState();
        Assert.AreEqual(0, s.Round);                 // chưa vào round nào
        Assert.IsNull(s.FirstMover);                 // chưa ai đi trước
        Assert.IsFalse(s.IsOver);                    // chưa kết thúc
        Assert.IsNull(s.Winner);                     // chưa có người thắng
    }

    // ===== Kết thúc trận =====

    [Test]
    public void BotDies_IsOverAndPlayerWins()
    {
        var s = NewState();
        s.Bot.TakeDamage(9999);                      // bot hết máu
        Assert.IsTrue(s.IsOver);
        Assert.AreSame(s.Player, s.Winner);          // người chơi thắng
    }

    [Test]
    public void PlayerDies_IsOverAndBotWins()
    {
        var s = NewState();
        s.Player.TakeDamage(9999);                   // người chơi hết máu
        Assert.IsTrue(s.IsOver);
        Assert.AreSame(s.Bot, s.Winner);             // bot thắng
    }

    [Test]
    public void BothDie_IsOverButNoWinner()
    {
        var s = NewState();
        s.Player.TakeDamage(9999);
        s.Bot.TakeDamage(9999);                      // cả hai cùng chết
        Assert.IsTrue(s.IsOver);
        Assert.IsNull(s.Winner);                     // hòa, không ai thắng
    }

    // ===== Đối thủ =====

    [Test]
    public void GetOpponent_ReturnsTheOtherSide()
    {
        var s = NewState();
        Assert.AreSame(s.Bot, s.GetOpponent(s.Player));  // đối thủ của người chơi là bot
        Assert.AreSame(s.Player, s.GetOpponent(s.Bot));  // đối thủ của bot là người chơi
    }

    // ===== Bắt đầu round =====

    [Test]
    public void StartRound_IncrementsRoundAndSetsFirstMover()
    {
        var s = NewState();
        s.StartRound(s.Bot);
        Assert.AreEqual(1, s.Round);                 // round 1
        Assert.AreSame(s.Bot, s.FirstMover);         // bot đi trước
        s.StartRound(s.Player);
        Assert.AreEqual(2, s.Round);                 // round 2
        Assert.AreSame(s.Player, s.FirstMover);      // round này người chơi đi trước (đổi mỗi round)
    }

    [Test]
    public void StartRound_UnknownFighter_Throws()
    {
        var s = NewState();
        var stranger = new Fighter(AnimalId.Soi);    // không thuộc trận này
        Assert.Throws<ArgumentException>(() => s.StartRound(stranger));
    }

    [Test]
    public void StartRound_NoCrystalRegenBeforeRound5()
    {
        var s = NewState();
        for (int i = 0; i < 4; i++) s.StartRound(s.Player);  // round 1..4
        Assert.AreEqual(3, s.Player.Crystals.Current);       // chưa hồi
        Assert.AreEqual(3, s.Bot.Crystals.Current);
    }

    [Test]
    public void StartRound_Round5_BothSidesGain2()
    {
        var s = NewState();
        for (int i = 0; i < 5; i++) s.StartRound(s.Player);  // tới round 5
        Assert.AreEqual(5, s.Player.Crystals.Current);       // 3 + 2
        Assert.AreEqual(5, s.Bot.Crystals.Current);          // cả hai bên cùng được
    }

    [Test]
    public void StartRound_Round10_GainsAgain()
    {
        var s = NewState();
        for (int i = 0; i < 10; i++) s.StartRound(s.Player);
        Assert.AreEqual(7, s.Player.Crystals.Current);       // 3 + 2 + 2
        Assert.AreEqual(7, s.Bot.Crystals.Current);
    }

    // ===== Kết thúc round =====

    [Test]
    public void EndRound_TicksBuffsOfBothSides()
    {
        var s = NewState();
        s.Player.Buffs.AddOrRefresh("A", Stat.Ne, 50, 2);    // buff 2 round của người chơi
        s.Bot.Buffs.AddOrRefresh("B", Stat.Giap, 80, 1, theoGoc: true); // buff 1 round của bot
        s.EndRound();
        Assert.AreEqual(1, s.Player.Buffs.Buffs[0].RemainingRounds); // 2 -> 1
        Assert.AreEqual(0, s.Bot.Buffs.Buffs.Count);                 // 1 -> 0, hết hạn bị xóa
    }
}