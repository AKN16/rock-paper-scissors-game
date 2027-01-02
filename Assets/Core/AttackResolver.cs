using System;
using System.Collections.Generic;

namespace Core
{
    // Kết quả của 1 đòn đánh
    public struct HitResult
    {
        public bool Dodged; // đòn bị né
        public bool Crit;   // đòn bạo kích
        public int Damage;  // sát thương thực đã trừ vào HP (0 nếu bị né hoặc giáp chặn hết)
        public int Absorbed; // phần sát thương sói già hoặc quokka con gánh (0 = không gánh)
    }

    // Xử lý đòn đánh: né -> bạo -> trừ giáp -> sói già gánh -> trừ HP
    public static class AttackResolver
    {
        // Đổi số thực (0,4 = 40%) sang điểm phần trăm nguyên (40), làm tròn gần nhất
        private static int ToPercent(float value)
        {
            return (int)Math.Round(value * 100, MidpointRounding.AwayFromZero);
        }

        // Sói: trả về % sát thương sói già gánh cho đòn này (0 = sói già không xuất hiện)
        private static int RollOldWolfShare(Fighter defender, IRandom rng)
        {
            PassiveDef appear = null; // nội tại (1): tỉ lệ xuất hiện và phần gánh thường
            PassiveDef lowHp = null;  // nội tại (2): phần gánh khi HP thấp

            foreach (var passive in defender.Def.Passives)
            {
                if (passive.Id == PassiveId.LaChanBayDan) appear = passive;
                if (passive.Id == PassiveId.LaChanBayDanHpThap) lowHp = passive;
            }

            // con khác không có nội tại này thì không tung xúc xắc
            if (appear == null || !rng.Roll(ToPercent(appear.Chance))) return 0;

            // HP tính theo trước đòn đang đánh
            bool isLow = lowHp != null && defender.IsLowHp(lowHp.Threshold);
            return ToPercent(isLow ? lowHp.DamageShare : appear.DamageShare);
        }

        public const int PhanConDo = 70; // quokka con đứng sân nhận thay mẹ 70% sát thương

        // Xử lý 1 đòn từ attacker vào defender và TRỪ HP của defender luôn
        // multiplierPercent: hệ số sát thương theo phần trăm của sát thương gốc (100 = đúng sát thương gốc)
        // forceCrit: true thì bạo chắc chắn (nhưng vẫn bị né được)
        // Thứ tự tung xúc xắc (quan trọng khi test): né trước, rồi mới tới bạo (bỏ qua nếu forceCrit)
        public static HitResult ResolveHit(Fighter attacker, Fighter defender, int multiplierPercent, bool forceCrit, IRandom rng, bool ignoreArmor = false)
        {
            var result = new HitResult();

            // Bước 1: tung né. Trúng né thì đòn trượt, không tung bạo, không mất máu
            if (rng.Roll(defender.GetDodgeForRoll()))
            {
                result.Dodged = true;
                return result;
            }

            // Bước 2: bạo kích. forceCrit thì bạo luôn, không cần tung (không dùng thêm số ngẫu nhiên)
            result.Crit = forceCrit || rng.Roll(attacker.GetCritRateForRoll());

            // Bước 3: sát thương gốc nhân hệ số của chiêu (làm tròn gần nhất)
            int baseDamage = DamageCalculator.ApplyPercent(attacker.Def.Damage, multiplierPercent);

            // Sát thương bạo = gốc + buff (Gấu xám Cuồng nộ cộng thêm ở đây), đơn vị điểm phần trăm
            int critDamagePercent = ToPercent(attacker.Def.SatThuongBao) + attacker.Buffs.GetTotal(Stat.SatThuongBao);

            // Bước 4: nhân bạo rồi trừ giáp của người bị đánh (công thức đã làm trong DamageCalculator)
            int armor = ignoreArmor ? 0 : defender.GetArmor(); // đòn xuyên giáp coi như giáp = 0
            result.Damage = DamageCalculator.Calculate(baseDamage, result.Crit, critDamagePercent, armor);

            // Bước 5: sói già gánh một phần, Sói chỉ nhận phần còn lại
            int share = RollOldWolfShare(defender, rng);
            result.Absorbed = DamageCalculator.ApplyPercent(result.Damage, share);
            result.Damage -= result.Absorbed;

            // Quokka: con đứng sân đỡ 70% (con hết máu giữa chừng thì phần dư về mẹ)
            if (defender.CoConDungSan)
            {
                int conNhan = defender.ConDoDon(DamageCalculator.ApplyPercent(result.Damage, PhanConDo));
                result.Absorbed += conNhan;
                result.Damage -= conNhan;
            }

            // Bước 6: trừ máu
            defender.TakeDamage(result.Damage);
            return result;
        }

        // Xử lý 1 hiệu ứng gây sát thương của chiêu: nhiều đòn + đòn thêm theo xác suất
        // Trả về kết quả từng đòn theo thứ tự đánh. Defender chết thì dừng, không đánh thêm
        public static List<HitResult> ResolveDamageEffect(Fighter attacker, Fighter defender, EffectDef effect, IRandom rng)
        {
            var results = new List<HitResult>();
            int multiplierPercent = ToPercent(effect.Multiplier); // hệ số chiêu: 1f -> 100, 0.2f -> 20

            // Các đòn chính: mỗi đòn tung né và bạo riêng
            for (int i = 0; i < effect.Hits; i++)
            {
                if (!defender.IsAlive) break; // đối thủ đã chết thì không đánh thêm
                results.Add(ResolveHit(attacker, defender, multiplierPercent, effect.ForceCrit, rng, effect.XuyenGiap));
            }

            // Đòn thêm (Gấu xám: 40% ra thêm 1 đòn). Chỉ tung xác suất khi chiêu có đòn thêm và đối thủ còn sống
            if (defender.IsAlive && effect.ExtraHitChance > 0 && rng.Roll(ToPercent(effect.ExtraHitChance) + attacker.Buffs.GetTotal(Stat.TiLeDoiDon))) // cộng buff Cuồng nộ
            {
                results.Add(ResolveHit(attacker, defender, multiplierPercent, effect.ForceCrit, rng, effect.XuyenGiap));
            }

            return results;
        }
    }
}