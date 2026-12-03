using System;

namespace Core
{
    // Bộ tung xúc xắc. Dùng interface để trong test có thể thay bằng bộ "giả" cho ra số mình muốn
    public interface IRandom
    {
        // Trả về số nguyên từ minInclusive tới maxExclusive - 1 (giống System.Random.Next)
        int Range(int minInclusive, int maxExclusive);
    }

    // Bộ tung xúc xắc thật dùng khi chơi
    public class SystemRandom : IRandom
    {
        private readonly Random random;

        // seed: cùng seed thì ra cùng dãy số (hữu ích để chạy lại một trận khi tìm lỗi)
        public SystemRandom(int? seed = null)
        {
            random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            return random.Next(minInclusive, maxExclusive);
        }
    }

    // Hàm tiện ích gắn thêm cho mọi IRandom. Chữ "this" ở tham số đầu cho phép gọi kiểu rng.Roll(30)
    public static class RandomExtensions
    {
        // Tung xúc xắc với xác suất 'percent' phần trăm: trả về true nếu "trúng"
        // Ví dụ Roll(20) trúng 20% số lần
        public static bool Roll(this IRandom rng, int percent)
        {
            // số ngẫu nhiên 0..99; nhỏ hơn percent thì trúng (percent = 20 -> các số 0..19 = 20 trong 100)
            // percent = 0 không bao giờ trúng, percent = 100 luôn trúng, percent âm cũng không trúng
            return rng.Range(0, 100) < percent;
        }
    }
}