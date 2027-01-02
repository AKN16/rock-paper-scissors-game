using System; // cần cho Math.Max, Math.Min, Math.Round, Math.Clamp

namespace Core
{
    // Trạng thái của 1 bên trong trận: HP, tinh thể, buff và chỉ số cuối cùng
    public class Fighter
    {
        public AnimalDef Def { get; }          // dữ liệu gốc của con thú (lấy từ CharacterDb)
        public int Hp { get; private set; }    // HP hiện tại
        public CrystalPool Crystals { get; }   // kho tinh thể
        public BuffSet Buffs { get; }          // các buff đang chạy

        public bool IsAlive => Hp > 0;         // còn sống khi HP lớn hơn 0
        public EffectDef DonMoiLuot { get; private set; } // đòn tự đánh mỗi round (null = chưa bật)

        // ===== Quokka con =====

        public const int TuiToiDa = 5;                 // túi chứa tối đa 5 con
        public int ConTrongTui { get; private set; }   // số con đang dự bị trong túi
        public int ConHp { get; private set; }         // máu con đang đứng sân (0 = không có con đứng sân)
        public bool CoConDungSan => ConHp > 0;         // có con đang đứng sân không

        // Sinh thêm con vào túi, vượt quá sức chứa thì bỏ phần dư
        public void ThemCon(int soCon)
        {
            ConTrongTui = Math.Min(ConTrongTui + Math.Max(0, soCon), TuiToiDa);
        }

        // Ném 1 con từ túi ra sân với lượng máu cho trước. Con cũ (nếu còn) bị thay thế. Túi rỗng thì trả về false
        public bool NemCon(int hp)
        {
            if (ConTrongTui <= 0) return false;
            ConTrongTui--;
            ConHp = hp;
            return true;
        }

        // Con đứng sân đỡ thay một phần đòn. Trả về lượng con đã nhận (không quá máu còn lại của con)
        public int ConDoDon(int damage)
        {
            int nhan = Math.Min(damage, ConHp);
            ConHp -= nhan;
            return nhan;
        }

        // Bật đòn đánh mỗi round. Bật lại chỉ ghi đè nên không cộng dồn
        public void BatDonMoiLuot(EffectDef effect)
        {
            DonMoiLuot = effect;
        }

        public Fighter(AnimalId id)
        {
            Def = CharacterDb.Get(id);         // lấy dữ liệu con thú theo id
            Hp = Def.MaxHp;                    // vào trận đầy máu
            Crystals = new CrystalPool();      // bắt đầu 3 tinh thể
            Buffs = new BuffSet();             // chưa có buff nào
        }

        // Đổi số thực (0,8 = +80%) sang điểm phần trăm nguyên (80), làm tròn gần nhất
        private static int ToPercent(float value)
        {
            return (int)Math.Round(value * 100, MidpointRounding.AwayFromZero);
        }

        // ===== HP =====

        // Bị trừ máu. HP không được xuống dưới 0
        public void TakeDamage(int damage)
        {
            Hp = Math.Max(0, Hp - damage);
        }

        // Hồi máu. HP không được vượt MaxHp của con thú (Def.MaxHp)
        public void Heal(int amount)
        {
            Hp = Math.Min(Hp + amount, Def.MaxHp);
        }

        // HP hiện tại có "dưới ngưỡng" chưa? threshold là số thực, ví dụ 0.3f = 30%
        public bool IsLowHp(float threshold)
        {
            int percent = ToPercent(threshold);
            return Hp * 100 < Def.MaxHp * percent;
        }

        // ===== Chỉ số =====

        // Tổng cộng thêm từ NỘI TẠI dạng "HP dưới ngưỡng" cho chỉ số 'stat' (đơn vị: điểm phần trăm)
        private int GetPassiveBonus(Stat stat)
        {
            int total = 0;
            foreach (var passive in Def.Passives)
            {
                if (passive.Trigger == PassiveTrigger.HpDuoi && IsLowHp(passive.Threshold))
                {
                    foreach (var effect in passive.Effects)
                    {
                        if (effect.Kind == EffectKind.BuffStat && effect.Stat == stat)
                        {
                            total += ToPercent(effect.Amount);
                        }
                    }
                }
            }
            return total;
        }

        // Giáp cuối = giáp gốc, cộng buff và nội tại (cộng gộp rồi nhân giáp gốc)
        public int GetArmor()
        {
            int armorBonusPercent = Buffs.GetTotal(Stat.Giap) + GetPassiveBonus(Stat.Giap);
            return StatCalculator.GetArmor(Def.Giap, armorBonusPercent);
        }

        // Tỉ lệ né dùng khi tung xúc xắc (0..90)
        public int GetDodgeForRoll()
        {
            int baseDodge = ToPercent(Def.Ne);
            int dodgeBonusPercent = Buffs.GetTotal(Stat.Ne) + GetPassiveBonus(Stat.Ne);
            return StatCalculator.GetDodgeForRoll(baseDodge, dodgeBonusPercent);
        }

        // Tỉ lệ bạo dùng khi tung xúc xắc (0..100)
        public int GetCritRateForRoll()
        {
            int baseCritRate = ToPercent(Def.TiLeBao);
            int critRateBonusPercent = Buffs.GetTotal(Stat.TiLeBao) + GetPassiveBonus(Stat.TiLeBao);
            return StatCalculator.GetCritRateForRoll(baseCritRate, critRateBonusPercent);
        }
    }
}