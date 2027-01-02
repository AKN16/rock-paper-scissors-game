using Core;
using NUnit.Framework;

public class BotBrainTests
{
    // bản sao dùng để mô phỏng phải giữ nguyên túi con và con đứng sân
    [Test]
    public void Clone_KeepsPouchAndChild()
    {
        var s = new CombatState(AnimalId.Quokka, AnimalId.CaSau);
        s.Player.ThemCon(3);
        s.Player.NemCon(100);
        var c = BotBrain.Clone(s);
        Assert.AreEqual(2, c.Player.ConTrongTui);
        Assert.AreEqual(100, c.Player.ConHp);
    }
}
