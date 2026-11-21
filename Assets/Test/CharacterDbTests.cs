using NUnit.Framework;
using Core;

public class CharacterDbTests
{
    const float Eps = 0.0001f;   // sai số khi so sánh số thực

    // 1. Cả 5 con đều dùng đúng bộ số thử nghiệm chung
    [Test]
    public void CaNamCon_DungBoSoChung()
    {
        foreach (AnimalId id in System.Enum.GetValues(typeof(AnimalId)))
        {
            if (id == AnimalId.None) continue;

            var d = CharacterDb.Get(id);
            Assert.AreEqual(500, d.MaxHp, id.ToString());
            Assert.AreEqual(80, d.Damage, id.ToString());
            Assert.AreEqual(100, d.Giap, id.ToString());
            Assert.AreEqual(0.2f, d.Ne, Eps, id.ToString());
            Assert.AreEqual(0.5f, d.TiLeBao, Eps, id.ToString());
            Assert.AreEqual(1.0f, d.SatThuongBao, Eps, id.ToString());
        }
    }

    // 2. Mỗi con có đúng 3 chiêu, chi phí tinh thể đúng bảng
    [TestCase(AnimalId.CaSau,  0, 2, 3)]
    [TestCase(AnimalId.BaoDom, 0, 2, 3)]
    [TestCase(AnimalId.GauNau, 1, 3, 4)]
    [TestCase(AnimalId.Soi,    0, 2, 3)]
    [TestCase(AnimalId.Quokka, 0, 2, 3)]
    public void ChiPhiTinhThe_DungBang(AnimalId id, int thuong, int skill, int ulti)
    {
        var s = CharacterDb.Get(id).Skills;
        Assert.AreEqual(3, s.Length);
        Assert.AreEqual(thuong, s[0].CrystalCost);
        Assert.AreEqual(skill, s[1].CrystalCost);
        Assert.AreEqual(ulti, s[2].CrystalCost);
    }

    // 3. Gấu: Ăn sashimi hồi 5 tinh thể
    [Test]
    public void Gau_AnSashimi_HoiNamTinhThe()
    {
        var skill = CharacterDb.Get(AnimalId.GauNau).Skills[1];
        Assert.AreEqual(SkillId.AnSashimi, skill.Id);
        Assert.AreEqual(EffectKind.GainCrystal, skill.Effects[0].Kind);
        Assert.AreEqual(5, skill.Effects[0].Crystals);
    }

    // 4. Báo đốm: có 2 nội tại, hoảng sợ trừ 40% tỉ lệ bạo
    [Test]
    public void BaoDom_HoangSo_TruBaoKich()
    {
        var p = CharacterDb.Get(AnimalId.BaoDom).Passives;
        Assert.AreEqual(2, p.Length);
        Assert.AreEqual(PassiveId.HoangSo, p[1].Id);
        Assert.AreEqual(Stat.TiLeBao, p[1].Effects[0].Stat);
        Assert.AreEqual(-0.4f, p[1].Effects[0].Amount, Eps);
    }

    // 5. Quokka: nội tại 10% xác suất
    [Test]
    public void Quokka_NoiTai_MuoiPhanTram()
    {
        var p = CharacterDb.Get(AnimalId.Quokka).Passives[0];
        Assert.AreEqual(0.1f, p.Chance, Eps);
    }
}