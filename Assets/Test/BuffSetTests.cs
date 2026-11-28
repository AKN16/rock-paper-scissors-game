using NUnit.Framework;
using Core; // để dùng BuffSet và enum Stat trong namespace Core

public class BuffSetTests
{
    [Test]
    public void AddOrRefresh_NewBuff_IsAdded()
    {
        var set = new BuffSet();
        set.AddOrRefresh("BaoDom_Skill", Stat.Ne, 50, 2); // thêm 1 buff mới
        Assert.AreEqual(1, set.Buffs.Count);              // phải có đúng 1 buff trong danh sách
    }

    [Test]
    public void AddOrRefresh_SameIdAndStat_RefreshesAndDoesNotStack()
    {
        var set = new BuffSet();
        set.AddOrRefresh("BaoDom_Skill", Stat.Ne, 50, 2);
        set.EndRound();                                   // qua 1 round: còn 1 round
        set.AddOrRefresh("BaoDom_Skill", Stat.Ne, 50, 2); // dùng lại cùng skill
        Assert.AreEqual(1, set.Buffs.Count);              // vẫn chỉ 1 buff, không thêm cái thứ hai
        Assert.AreEqual(2, set.Buffs[0].RemainingRounds); // thời gian được làm mới về 2
        Assert.AreEqual(50, set.GetTotal(Stat.Ne));       // không cộng dồn: vẫn +50
    }

    [Test]
    public void AddOrRefresh_DifferentId_SameStat_Adds()
    {
        var set = new BuffSet();
        set.AddOrRefresh("BaoDom_Skill", Stat.Ne, 50, 2);  // buff từ skill
        set.AddOrRefresh("BaoDom_NoiTai", Stat.Ne, 30, 2); // buff từ nguồn khác (ví dụ nội tại)
        Assert.AreEqual(2, set.Buffs.Count);               // 2 nguồn khác nhau thì giữ cả hai
        Assert.AreEqual(80, set.GetTotal(Stat.Ne));        // cộng phần trăm: 50 + 30
    }

    [Test]
    public void AddOrRefresh_TheoGocFlag_IsStoredOnBuff()
    {
        var set = new BuffSet();
        set.AddOrRefresh("CaSau_Skill", Stat.Giap, 80, 2, theoGoc: true); // buff giáp tính theo giá trị gốc
        set.AddOrRefresh("BaoDom_Skill", Stat.Ne, 50, 2);                 // buff né, không truyền theoGoc
        Assert.IsTrue(set.Buffs[0].TheoGoc);                              // giáp: cờ TheoGoc được lưu lại
        Assert.IsFalse(set.Buffs[1].TheoGoc);                             // né: mặc định false
    }

    [Test]
    public void GetTotal_NoBuff_ReturnsZero()
    {
        var set = new BuffSet();
        Assert.AreEqual(0, set.GetTotal(Stat.Giap));      // chưa có buff nào thì tổng = 0
    }

    [Test]
    public void GetTotal_OnlyCountsMatchingStat()
    {
        var set = new BuffSet();
        set.AddOrRefresh("A", Stat.Ne, 50, 2);
        set.AddOrRefresh("B", Stat.Giap, 80, 2);
        Assert.AreEqual(50, set.GetTotal(Stat.Ne));       // chỉ cộng buff đúng chỉ số né
        Assert.AreEqual(80, set.GetTotal(Stat.Giap));     // buff giáp không lẫn vào né
    }

    [Test]
    public void EndRound_DecreasesRemainingRounds()
    {
        var set = new BuffSet();
        set.AddOrRefresh("A", Stat.Ne, 50, 3);
        set.EndRound();
        Assert.AreEqual(2, set.Buffs[0].RemainingRounds); // 3 -> 2
    }

    [Test]
    public void EndRound_RemovesExpiredBuff_AfterFullDuration()
    {
        var set = new BuffSet();
        set.AddOrRefresh("A", Stat.Ne, 50, 2);            // hiệu lực 2 round
        set.EndRound();                                   // hết round đầu
        Assert.AreEqual(50, set.GetTotal(Stat.Ne));       // vẫn còn hiệu lực ở round thứ 2
        set.EndRound();                                   // hết round thứ 2
        Assert.AreEqual(0, set.Buffs.Count);              // buff bị xóa
        Assert.AreEqual(0, set.GetTotal(Stat.Ne));        // không còn tác dụng
    }
}