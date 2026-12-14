using System.Collections.Generic;
using NUnit.Framework;
using Core;

public class RandomBotTests
{
    // ===== ChooseRpsMove =====

    [Test]
    public void ChooseRpsMove_MapsNumbersToMoves()
    {
        Assert.AreEqual(RpsMove.Bua, RandomBot.ChooseRpsMove(new FakeRandom(0)));
        Assert.AreEqual(RpsMove.Bao, RandomBot.ChooseRpsMove(new FakeRandom(1)));
        Assert.AreEqual(RpsMove.Keo, RandomBot.ChooseRpsMove(new FakeRandom(2)));
    }

    [Test]
    public void ChooseRpsMove_NeverReturnsNone()
    {
        var rng = new SystemRandom(7);
        for (int i = 0; i < 300; i++)
            Assert.AreNotEqual(RpsMove.None, RandomBot.ChooseRpsMove(rng)); // luôn là 1 trong 3 nước thật
    }

    // ===== ChooseAction =====

    [Test]
    public void ChooseAction_AllAffordable_PicksByIndex()
    {
        var f = new Fighter(AnimalId.BaoDom);           // 3 tinh thể: thường 0, skill 2, ulti 3 -> dùng được cả 3
        Assert.AreEqual(ActionKind.DanhThuong, RandomBot.ChooseAction(f, new FakeRandom(0)));
        Assert.AreEqual(ActionKind.Skill, RandomBot.ChooseAction(f, new FakeRandom(1)));
        Assert.AreEqual(ActionKind.Ulti, RandomBot.ChooseAction(f, new FakeRandom(2)));
    }

    [Test]
    public void ChooseAction_OnlyBasicAffordable_ReturnsBasic()
    {
        var f = new Fighter(AnimalId.BaoDom);
        f.Crystals.TrySpend(2);                         // còn 1: chỉ đánh thường (0) dùng được
        Assert.AreEqual(ActionKind.DanhThuong, RandomBot.ChooseAction(f, new FakeRandom(0)));
    }

    [Test]
    public void ChooseAction_SkipsUnaffordable()
    {
        var f = new Fighter(AnimalId.GauNau);           // 3 tinh thể: Tát 1, Sashimi 3 dùng được; Cuồng nộ 4 thì không
        Assert.AreEqual(ActionKind.Skill, RandomBot.ChooseAction(f, new FakeRandom(1))); // phần tử thứ 1 là Skill, không phải Ulti
    }

    [Test]
    public void ChooseAction_NothingAffordable_ReturnsBoLuotWithoutRolling()
    {
        var f = new Fighter(AnimalId.GauNau);
        f.Crystals.TrySpend(3);                         // hết tinh thể
        // FakeRandom rỗng: nếu bot tung số ngẫu nhiên thì sẽ báo lỗi
        Assert.AreEqual(ActionKind.BoLuot, RandomBot.ChooseAction(f, new FakeRandom()));
    }

    [Test]
    public void ChooseAction_NeverPicksUnaffordableAction()
    {
        var f = new Fighter(AnimalId.GauNau);           // chỉ Tát và Sashimi dùng được
        var rng = new SystemRandom(11);
        for (int i = 0; i < 300; i++)
        {
            ActionKind k = RandomBot.ChooseAction(f, rng);
            Assert.IsTrue(k == ActionKind.DanhThuong || k == ActionKind.Skill); // không bao giờ là Ulti hay BoLuot
        }
    }

    // ===== Chooser =====

    [Test]
    public void Chooser_ReturnsSameAsChooseAction()
    {
        var f = new Fighter(AnimalId.BaoDom);
        var chooser = RandomBot.Chooser(new FakeRandom(1));
        // tham số thứ 2 (hành động đối thủ) bị bỏ qua
        Assert.AreEqual(ActionKind.Skill, chooser(f, ActionKind.Ulti));
    }
}