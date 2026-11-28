using System; // cần cho Math.Max

// Tính sát thương thực của 1 đòn đánh. Chỉ là hàm tính toán thuần, không giữ trạng thái.
public static class DamageCalculator
{
    // Giáp giảm 40% vào mỗi đòn 
    public const int ArmorEffectPercent = 40;

    // Hàm trả về sát thương thực sau khi nhân bạo và trừ giáp.
    // attackDamage: sát thương gốc của đòn
    // isCrit: đòn này có bạo kích không 
    // critDamagePercent: sát thương bạo cộng thêm 
    // targetArmor: chỉ số giáp của mục tiêu
    public static int Calculate(int attackDamage, bool isCrit, int critDamagePercent, int targetArmor)
    {
        int damage = attackDamage; // bắt đầu từ sát thương gốc

        if (isCrit) // bước 1: nếu bạo kích thì nhân thêm
        {
            // (100 + 100)% = 200% sát thương gốc, làm tròn gần nhất
            damage = ApplyPercent(damage, 100 + critDamagePercent);
        }

        // bước 2: tính mức giáp giảm = 40% giáp, làm tròn gần nhất
        int armorReduction = ApplyPercent(targetArmor, ArmorEffectPercent);

        // bước 3: trừ giáp sau khi đã nhân bạo; sàn là 0 để không bị hồi máu ngược
        return Math.Max(0, damage - armorReduction);
    }

    // Lấy 'percent'% của 'value' và làm tròn gần nhất (phần thập phân >= 0,5 thì +1)
    // Dùng số nguyên toàn bộ để tránh sai số của float
    public static int ApplyPercent(int value, int percent)
    {
        // value * percent / 100, cộng 50 trước khi chia để làm tròn gần nhất
        return (value * percent + 50) / 100;
    }
}