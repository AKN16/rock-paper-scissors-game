using System;
using NUnit.Framework;
using Core;

public class RulesTests
{
    // Tạo nhanh 1 trận: người chơi Cá sấu, bot Báo đốm
    private static CombatState NewState()
    {
        return new CombatState(AnimalId.CaSau, AnimalId.BaoDom);
    }

    // ===== GetFirstMover =====

    [Test]
    public void GetFirstMover_PlayerWins_ReturnsPlayer()
    {
        var s = NewState();
        // búa thắng kéo -> người chơi thắng
        Assert.AreSame(s.Player, Rules.GetFirstMover(s, RpsMove.Bua, RpsMove.Keo));
    }

    [Test]
    public void GetFirstMover_BotWins_ReturnsBot()
    {
        var s = NewState();
        // búa thua bao -> bot thắng
        Assert.AreSame(s.Bot, Rules.GetFirstMover(s, RpsMove.Bua, RpsMove.Bao));
    }

    [Test]
    public void GetFirstMover_Draw_ReturnsNull()
    {
        var s = NewState();
        // cùng nước đi -> hòa, chưa có ai đi trước
        Assert.IsNull(Rules.GetFirstMover(s, RpsMove.Keo, RpsMove.Keo));
    }

    // ===== BeginRound =====

    [Test]
    public void BeginRound_PlayerWins_StartsRoundWithPlayerFirst()
    {
        var s = NewState();
        bool started = Rules.BeginRound(s, RpsMove.Bao, RpsMove.Bua); // bao thắng búa
        Assert.IsTrue(started);                      // bắt đầu được
        Assert.AreEqual(1, s.Round);                 // round 1
        Assert.AreSame(s.Player, s.FirstMover);      // người chơi đi trước
    }

    [Test]
    public void BeginRound_BotWins_StartsRoundWithBotFirst()
    {
        var s = NewState();
        bool started = Rules.BeginRound(s, RpsMove.Keo, RpsMove.Bua); // kéo thua búa
        Assert.IsTrue(started);
        Assert.AreSame(s.Bot, s.FirstMover);         // bot đi trước
    }

    [Test]
    public void BeginRound_Draw_DoesNotStartRound()
    {
        var s = NewState();
        bool started = Rules.BeginRound(s, RpsMove.Bua, RpsMove.Bua); // hòa
        Assert.IsFalse(started);                     // chưa bắt đầu
        Assert.AreEqual(0, s.Round);                 // round không tăng
        Assert.IsNull(s.FirstMover);                 // chưa ai đi trước
    }

    [Test]
    public void BeginRound_DrawsThenWin_CountsOnlyOneRound()
    {
        var s = NewState();
        Rules.BeginRound(s, RpsMove.Bua, RpsMove.Bua);  // hòa lần 1
        Rules.BeginRound(s, RpsMove.Bao, RpsMove.Bao);  // hòa lần 2
        Rules.BeginRound(s, RpsMove.Keo, RpsMove.Bao);  // kéo thắng bao
        Assert.AreEqual(1, s.Round);                    // chỉ tính 1 round, các lần hòa không tính
    }

    [Test]
    public void BeginRound_Draws_DoNotAdvanceCrystalRegen()
    {
        var s = NewState();
        for (int i = 0; i < 4; i++)                      // 4 round có người thắng (round 1..4)
            Rules.BeginRound(s, RpsMove.Bao, RpsMove.Bua);
        for (int i = 0; i < 10; i++)                     // 10 lần hòa liên tiếp
            Rules.BeginRound(s, RpsMove.Bua, RpsMove.Bua);
        Assert.AreEqual(3, s.Player.Crystals.Current);   // vẫn 3, các lần hòa không làm đếm tới round 5
        Rules.BeginRound(s, RpsMove.Bao, RpsMove.Bua);   // round 5 thật sự
        Assert.AreEqual(5, s.Player.Crystals.Current);   // lúc này mới +2
    }

    [Test]
    public void BeginRound_NoneMove_Throws()
    {
        var s = NewState();
        Assert.Throws<ArgumentException>(() => Rules.BeginRound(s, RpsMove.None, RpsMove.Bua));
    }
}