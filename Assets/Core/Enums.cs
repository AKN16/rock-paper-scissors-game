namespace Core
{
    public enum AnimalId
    {
        None = 0,
        CaSau,
        BaoDom,
        GauXam,
        Soi,
        Quokka
    }

    public enum RpsMove
    {
        None = 0,
        Bua,   // ○
        Bao,   // ▭
        Keo    // V
    }

    public enum SkillId
    {
        None = 0,

        // Cá sấu
        Xe, CuongHoaGiap, CuXoayTuThan,

        // Báo đốm
        Vo, SanMoi, CanXuyenSo,

        // Gấu xám
        Tat, AnSashimi, CuongNo,

        // Sói
        Can, ChienThuat, DanhHoiDong,

        // Quokka
        NemDa, SinhSan, DaiNghiaDietThan
    }

    public enum PassiveId
    {
        None = 0,
        CanhGiac,        // Cá sấu: HP<30% +50% giáp, +10% né
        SanMoiBaoKich,   // Báo đốm: dùng skill, 20% +30% tỉ lệ bạo
        HoangSo,         // Báo đốm: HP<30% -40% tỉ lệ bạo, +50% né
        BaoTat,          // Gấu xám: cuồng nộ có 15% thêm 1 tát
        LaChanBayDan,    // Sói: sói già gánh một phần sát thương
        LaChanBayDanHpThap, // Sói: HP thấp thì sói già gánh nhiều hơn
        TheThan          // Quokka
    }

    // Chỉ số có thể bị buff/debuff
    public enum Stat
    {
        None = 0,
        Giap,
        Ne,
        TiLeBao,
        SatThuongBao,
        TiLeDoiDon
    }

    // Loại hiệu ứng của chiêu/nội tại
    public enum EffectKind
    {
        None = 0,
        Damage,
        BuffStat,
        GainCrystal,
        Summon
    }

    // Điều kiện kích hoạt nội tại
    public enum PassiveTrigger
    {
        None = 0,
        HpDuoi,      // HP dưới một ngưỡng
        DungSkill,
        DungUlti
    }

    // Hành động chọn trong một lượt
    public enum ActionKind
    {
        None = 0,
        DanhThuong,  // dùng Skills[0]
        Skill,       // dùng Skills[1]
        Ulti,        // dùng Skills[2]
        BoLuot       // không đủ tinh thể cho hành động nào
    }
}