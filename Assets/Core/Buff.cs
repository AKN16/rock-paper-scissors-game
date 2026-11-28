using System; // cần cho Math.Max

// Chỉ số mà 1 buff có thể tác động lên 
public enum BuffStat
{
    Armor,      // giáp
    Dodge,      // tỉ lệ né
    CritRate,   // tỉ lệ bạo
    CritDamage, // sát thương bạo
    Damage      // sát thương
}

// 1 hiệu ứng đang chạy trên 1 nhân vật
public class Buff
{
    // Mã định danh theo nguồn gây ra buff, dùng để nhận ra "cùng 1 skill" và làm mới thay vì cộng dồn
    public string Id { get; }

    public BuffStat Stat { get; }          // buff này tác động lên chỉ số nào
    public int Amount { get; }             // giá trị cộng thêm 
    public int RemainingRounds { get; private set; } // số round còn hiệu lực

    // Hết hiệu lực khi không còn round nào
    public bool IsExpired => RemainingRounds <= 0;

    public Buff(string id, BuffStat stat, int amount, int durationRounds)
    {
        Id = id;
        Stat = stat;
        Amount = amount;
        RemainingRounds = Math.Max(0, durationRounds); // thời gian không được âm
    }

    // Dùng lại skill khi buff còn hiệu lực: đặt lại về đủ thời gian, giá trị Amount giữ nguyên
    public void Refresh(int durationRounds)
    {
        RemainingRounds = Math.Max(0, durationRounds);
    }

    // Gọi 1 lần vào cuối mỗi round: giảm đi 1 round
    // (dùng ở round 3 với 2 round: hết round 3 còn 1, hết round 4 còn 0 -> hết hạn)
    public void Tick()
    {
        if (RemainingRounds > 0)
            RemainingRounds--;
    }
}