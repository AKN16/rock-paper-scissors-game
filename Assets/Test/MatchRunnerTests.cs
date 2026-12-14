using NUnit.Framework;
using Core;

// Bộ tung xúc xắc luôn trả về cùng 1 số. Với 0: cả hai bên luôn ra Búa -> hòa mãi
public class ConstantRandom : IRandom
{
    private readonly int value;
    public ConstantRandom(int value) { this.value = value; }
    public int Range(int minInclusive, int maxExclusive) { return value; }
}

public class MatchRunnerTests
{
    private static readonly AnimalId[] All =
    {
        AnimalId.CaSau, AnimalId.BaoDom, AnimalId.GauNau, AnimalId.Soi, AnimalId.Quokka
    };

    [Test]
    public void RunBotVsBot_FinishesWithWinner()
    {
        var s = new CombatState(AnimalId.CaSau, AnimalId.BaoDom);
        var r = MatchRunner.RunBotVsBot(s, new SystemRandom(1));
        Assert.IsFalse(r.HitAttemptLimit);              // trận kết thúc trước khi chạm giới hạn
        Assert.IsTrue(s.IsOver);
        Assert.IsNotNull(r.Winner);                     // có người thắng (không thể cả hai cùng chết)
        Assert.IsTrue(r.Winner.IsAlive);                // người thắng còn sống
        Assert.GreaterOrEqual(r.Rounds, 1);
    }

    [Test]
    public void RunBotVsBot_SameSeed_SameResult()
    {
        var s1 = new CombatState(AnimalId.GauNau, AnimalId.Soi);
        var s2 = new CombatState(AnimalId.GauNau, AnimalId.Soi);
        var r1 = MatchRunner.RunBotVsBot(s1, new SystemRandom(42));
        var r2 = MatchRunner.RunBotVsBot(s2, new SystemRandom(42));
        Assert.AreEqual(r1.Rounds, r2.Rounds);                 // cùng seed thì trận diễn ra y hệt
        Assert.AreEqual(r1.Winner.Def.Id, r2.Winner.Def.Id);
        Assert.AreEqual(r1.Winner.Hp, r2.Winner.Hp);
    }

    [Test]
    public void RunBotVsBot_AllPairings_AlwaysFinish()
    {
        // 5 x 5 cặp thú, mỗi cặp 20 trận với seed khác nhau: không lỗi, không treo
        foreach (var p in All)
            foreach (var b in All)
                for (int seed = 1; seed <= 20; seed++)
                {
                    var s = new CombatState(p, b);
                    var r = MatchRunner.RunBotVsBot(s, new SystemRandom(seed));
                    Assert.IsFalse(r.HitAttemptLimit, p + " vs " + b + " seed " + seed + " không kết thúc");
                    Assert.IsNotNull(r.Winner, p + " vs " + b + " seed " + seed + " không có người thắng");
                }
    }

    [Test]
    public void RunBotVsBot_AlwaysDraw_HitsAttemptLimit()
    {
        var s = new CombatState(AnimalId.CaSau, AnimalId.BaoDom);
        var r = MatchRunner.RunBotVsBot(s, new ConstantRandom(0)); // luôn ra Búa: hòa mãi, không ai đánh
        Assert.IsTrue(r.HitAttemptLimit);               // vòng lặp dừng nhờ giới hạn
        Assert.AreEqual(0, r.Rounds);                   // hòa không tính round
        Assert.IsNull(r.Winner);
    }
}