using System; // cần cho Math.Max

namespace Core
{
    // 1 hiệu ứng đang chạy trên 1 nhân vật
    public class Buff
    {
        // Mã định danh theo nguồn gây ra buff, dùng để nhận ra "cùng 1 skill" và làm mới thay vì cộng dồn
        public string Id { get; }

        public Stat Stat { get; }              // buff này tác động lên chỉ số nào (dùng enum Stat trong Enums.cs)
        public int Amount { get; }             // giá trị cộng thêm theo điểm phần trăm (80 nghĩa là +80%)
        public bool TheoGoc { get; }           // true: tính theo giá trị gốc (giáp); false: cộng thẳng điểm % (né, bạo)
        public int RemainingRounds { get; private set; } // số round còn hiệu lực

        // Hết hiệu lực khi không còn round nào
        public bool IsExpired => RemainingRounds <= 0;

        public Buff(string id, Stat stat, int amount, int durationRounds, bool theoGoc = false)
        {
            Id = id;
            Stat = stat;
            Amount = amount;
            TheoGoc = theoGoc;                              // mặc định false, giống cờ TheoGoc trong EffectDef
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
}