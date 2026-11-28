using System; // cần cho Math.Clamp, Math.Max

// Tính chỉ số cuối cùng của nhân vật từ chỉ số gốc + tổng buff
public static class StatCalculator
{
    public const int MaxDodgeForRoll = 90;  // né tối đa 90% khi tung xúc xắc
    public const int MaxCritForRoll = 100;  // bạo tối đa 100% khi tung xúc xắc

    // Giáp cuối = giáp gốc * (1 + tổng % buff). Ví dụ giáp 100, buff +80% -> 180
    // armorBonusPercent: tổng buff giáp theo điểm phần trăm (80 nghĩa là +80%)
    public static int GetArmor(int baseArmor, int armorBonusPercent)
    {
        // TODO 1:
        //  - Tính giáp = giáp gốc * (100 + armorBonusPercent) / 100, làm tròn gần nhất
        //    (gợi ý: DamageCalculator.ApplyPercent(giá trị, phần trăm) đã làm tròn sẵn,
        //     truyền vào baseArmor và (100 + armorBonusPercent))
        //  - Giáp không được âm (debuff quá nặng thì giáp = 0)
        //    (gợi ý: Math.Max(0, ...))
        throw new NotImplementedException();
    }

    // Tỉ lệ né dùng khi tung xúc xắc = né gốc + tổng buff, rồi kẹp trong 0..90
    public static int GetDodgeForRoll(int baseDodge, int dodgeBonus)
    {
        // TODO 2:
        //  - Cộng baseDodge + dodgeBonus (cộng điểm phần trăm, KHÔNG chặn trước khi cộng)
        //  - Kẹp kết quả trong khoảng 0..MaxDodgeForRoll
        //    (gợi ý: Math.Clamp(giá trị, nhỏ nhất, lớn nhất))
        throw new NotImplementedException();
    }

    // Tỉ lệ bạo dùng khi tung xúc xắc = bạo gốc + tổng buff, rồi kẹp trong 0..100
    public static int GetCritRateForRoll(int baseCritRate, int critRateBonus)
    {
        // TODO 3:
        //  - Giống TODO 2 nhưng kẹp trong khoảng 0..MaxCritForRoll
        throw new NotImplementedException();
    }
}