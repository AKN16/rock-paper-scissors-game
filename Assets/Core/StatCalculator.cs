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
        // +80% nghĩa là lấy 180% giáp gốc, nên phần trăm truyền vào là 100 + 80
        // ApplyPercent tự làm tròn gần nhất (115 * 110% = 126,5 -> 127)
        int armor = DamageCalculator.ApplyPercent(baseArmor, 100 + armorBonusPercent);

        // debuff quá nặng có thể ra số âm, giáp thấp nhất là 0
        return Math.Max(0, armor);
    }

    // Tỉ lệ né dùng khi tung xúc xắc = né gốc + tổng buff, rồi kẹp trong 0..90
    public static int GetDodgeForRoll(int baseDodge, int dodgeBonus)
    {
        // cộng trước (có thể vượt 90 hoặc xuống âm), kẹp sau cùng ở bước tung xúc xắc
        // Math.Clamp(giá trị, nhỏ nhất, lớn nhất): dưới 0 thành 0, trên 90 thành 90
        return Math.Clamp(baseDodge + dodgeBonus, 0, MaxDodgeForRoll);
    }

    // Tỉ lệ bạo dùng khi tung xúc xắc = bạo gốc + tổng buff, rồi kẹp trong 0..100
    public static int GetCritRateForRoll(int baseCritRate, int critRateBonus)
    {
        // giống né, chỉ khác mức trần là 100
        return Math.Clamp(baseCritRate + critRateBonus, 0, MaxCritForRoll);
    }
}