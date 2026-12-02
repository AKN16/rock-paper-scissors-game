using System;
using NUnit.Framework;
using Core;

public class RpsTests
{
    // ===== Beats =====

    // [TestCase] chạy cùng 1 test với nhiều cặp giá trị khác nhau
    [TestCase(RpsMove.Bua, RpsMove.Keo)]  // búa thắng kéo
    [TestCase(RpsMove.Keo, RpsMove.Bao)]  // kéo thắng bao
    [TestCase(RpsMove.Bao, RpsMove.Bua)]  // bao thắng búa
    public void Beats_WinningPair_ReturnsTrue(RpsMove winner, RpsMove loser)
    {
        Assert.IsTrue(Rps.Beats(winner, loser));  // bên thắng đánh bại bên thua
        Assert.IsFalse(Rps.Beats(loser, winner)); // chiều ngược lại thì không
    }

    [TestCase(RpsMove.Bua)]
    [TestCase(RpsMove.Keo)]
    [TestCase(RpsMove.Bao)]
    public void Beats_SameMove_ReturnsFalse(RpsMove move)
    {
        Assert.IsFalse(Rps.Beats(move, move));    // cùng nước đi thì không ai thắng
    }

    // ===== Compare =====

    [TestCase(RpsMove.Bua)]
    [TestCase(RpsMove.Keo)]
    [TestCase(RpsMove.Bao)]
    public void Compare_SameMove_IsDraw(RpsMove move)
    {
        Assert.AreEqual(RpsResult.Draw, Rps.Compare(move, move));
    }

    [Test]
    public void Compare_FirstWins_ReturnsWin()
    {
        Assert.AreEqual(RpsResult.Win, Rps.Compare(RpsMove.Bao, RpsMove.Bua)); // bao thắng búa
    }

    [Test]
    public void Compare_FirstLoses_ReturnsLose()
    {
        Assert.AreEqual(RpsResult.Lose, Rps.Compare(RpsMove.Bua, RpsMove.Bao)); // búa thua bao
    }

    [Test]
    public void Compare_NoneMove_Throws()
    {
        Assert.Throws<ArgumentException>(() => Rps.Compare(RpsMove.None, RpsMove.Bua));
        Assert.Throws<ArgumentException>(() => Rps.Compare(RpsMove.Bua, RpsMove.None));
    }
}