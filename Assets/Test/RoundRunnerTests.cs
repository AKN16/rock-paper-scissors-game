using System;
using System.Collections.Generic;
using NUnit.Framework;
using Core;

public class RoundRunnerTests
{
    // Người chơi Báo đốm, bot Gấu nâu
    private static CombatState NewState()
    {
        return new CombatState(AnimalId.BaoDom, AnimalId.GauXam);
    }

    // Bộ chọn hành động đơn giản: luôn chọn 1 hành động
    private static Func<Fighter, ActionKind, ActionKind> Always(ActionKind kind)
    {
        return (actor, opponentAction) => kind;
    }

    // Người chơi thắng oẳn tù tì (bao thắng búa) / bot thắng (búa thua bao)
    private const RpsMove PlayerWinMove = RpsMove.Bao, BotLoseMove = RpsMove.Bua;

    // ===== Oẳn tù tì =====

    [Test]
    public void PlayRound_Draw_DoesNotStartAndNeverAsksForAction()
    {
        var s = NewState();
        int calls = 0;
        var o = RoundRunner.PlayRound(s, RpsMove.Bua, RpsMove.Bua,
            (a, opp) => { calls++; return ActionKind.DanhThuong; }, new FakeRandom());
        Assert.IsFalse(o.Started);                      // hòa: chưa bắt đầu
        Assert.AreEqual(0, s.Round);                    // round không tăng
        Assert.AreEqual(0, calls);                      // không ai được chọn hành động
    }

    [Test]
    public void PlayRound_PlayerWins_PlayerActsFirstThenBot()
    {
        var s = NewState();
        var order = new List<Fighter>();                // ghi lại thứ tự ai được chọn hành động
        // người chơi (Báo đốm) đánh: 50,60 (không né, không bạo); bot (Gấu) đánh: 50,60 + 50 (không có đòn thêm)
        var rng = new FakeRandom(50, 60, 50, 60, 50);
        var o = RoundRunner.PlayRound(s, PlayerWinMove, BotLoseMove,
            (a, opp) => { order.Add(a); return ActionKind.DanhThuong; }, rng);
        Assert.IsTrue(o.Started);
        Assert.AreEqual(1, s.Round);
        Assert.AreSame(s.Player, o.FirstMover);         // người chơi đi trước
        Assert.AreSame(s.Player, order[0]);             // và được chọn trước
        Assert.AreSame(s.Bot, order[1]);                // bot chọn sau
        Assert.IsTrue(o.FirstAction.Performed);
        Assert.IsTrue(o.SecondAction.Performed);
        Assert.AreEqual(460, s.Bot.Hp);                 // 500 - 40
        Assert.AreEqual(460, s.Player.Hp);              // 500 - 40
    }

    [Test]
    public void PlayRound_BotWins_BotActsFirst()
    {
        var s = NewState();
        var rng = new FakeRandom(50, 60, 50, 50, 60);  // bot (Gấu) đánh trước (có tung đòn thêm), rồi người chơi
        var o = RoundRunner.PlayRound(s, RpsMove.Bua, RpsMove.Bao, Always(ActionKind.DanhThuong), rng);
        Assert.AreSame(s.Bot, o.FirstMover);            // búa thua bao -> bot thắng, đi trước
    }

    // ===== Bên thua thấy hành động của bên thắng =====

    [Test]
    public void PlayRound_SecondChooserSeesFirstAction()
    {
        var s = NewState();
        var seen = new List<ActionKind>();              // ghi lại "hành động đối thủ vừa làm" mà mỗi bên nhìn thấy
        // người chơi dùng Skill (Săn mồi, không tung xúc xắc); bot dùng Skill (Ăn sashimi, cũng không tung)
        var o = RoundRunner.PlayRound(s, PlayerWinMove, BotLoseMove,
            (a, opp) => { seen.Add(opp); return ActionKind.Skill; }, new FakeRandom(99));
        Assert.AreEqual(ActionKind.None, seen[0]);      // bên đi trước chưa thấy gì
        Assert.AreEqual(ActionKind.Skill, seen[1]);     // bên đi sau thấy đối thủ vừa dùng Skill
    }

    // ===== Kết thúc sớm =====

    [Test]
    public void PlayRound_FirstKillsSecond_SecondDoesNotActAndNoEndRound()
    {
        var s = NewState();
        s.Bot.TakeDamage(490);                          // bot còn 10 HP
        s.Player.Buffs.AddOrRefresh("T", Stat.Ne, 50, 2); // buff 2 round để kiểm tra có bị giảm không
        int calls = 0;
        var rng = new FakeRandom(50, 60);               // người chơi đánh trúng thường (40) -> bot chết
        var o = RoundRunner.PlayRound(s, PlayerWinMove, BotLoseMove,
            (a, opp) => { calls++; return ActionKind.DanhThuong; }, rng);
        Assert.IsTrue(s.IsOver);
        Assert.IsNull(o.SecondAction);                  // bot không được hành động
        Assert.AreEqual(1, calls);                      // chỉ hỏi chọn hành động 1 lần
        Assert.AreEqual(2, s.Player.Buffs.Buffs[0].RemainingRounds); // trận đã kết thúc: không EndRound
    }

    // ===== Hết round =====

    [Test]
    public void PlayRound_NormalRound_EndsRoundAndTicksBuffs()
    {
        var s = NewState();
        var o = RoundRunner.PlayRound(s, PlayerWinMove, BotLoseMove, Always(ActionKind.Skill), new FakeRandom(99));
        // người chơi dùng Săn mồi (buff 2 round) rồi hết round: còn 1
        Assert.AreEqual(1, s.Player.Buffs.Buffs[0].RemainingRounds);
    }

    // ===== Mất lượt và hành động sai =====

    [Test]
    public void PlayRound_NoCrystals_AutoSkipsWithoutAskingChooser()
    {
        var s = NewState();
        s.Bot.Crystals.TrySpend(3);                     // Gấu nâu hết tinh thể: không làm được gì
        var asked = new List<Fighter>();
        var rng = new FakeRandom(50, 60);               // chỉ người chơi đánh
        var o = RoundRunner.PlayRound(s, PlayerWinMove, BotLoseMove,
            (a, opp) => { asked.Add(a); return ActionKind.DanhThuong; }, rng);
        Assert.IsTrue(o.SecondAction.Skipped);          // bot mất lượt
        Assert.AreEqual(1, asked.Count);                // chỉ hỏi người chơi
        Assert.AreSame(s.Player, asked[0]);
    }

    [Test]
    public void PlayRound_InvalidChoice_DoesNothing()
    {
        var s = NewState();
        s.Player.Crystals.TrySpend(3);                  // người chơi hết tinh thể nhưng đánh thường vẫn miễn phí
        // người chơi chọn Skill (cần 2) -> không đủ; bot Gấu chọn Skill (3) -> đủ, không tung xúc xắc
        var o = RoundRunner.PlayRound(s, PlayerWinMove, BotLoseMove, Always(ActionKind.Skill), new FakeRandom());
        Assert.IsFalse(o.FirstAction.Performed);        // hành động sai bị từ chối
        Assert.IsTrue(o.SecondAction.Performed);        // bot vẫn làm bình thường
    }
}