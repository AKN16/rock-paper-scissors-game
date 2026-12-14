using System;

namespace Core
{
    // Kết quả cả trận
    public class MatchResult
    {
        public Fighter Winner;          // bên thắng (null nếu trận không kết thúc)
        public int Rounds;              // số round đã chơi (không tính các lần hòa oẳn tù tì)
        public bool HitAttemptLimit;    // true nếu chạm giới hạn số lần thử mà trận vẫn chưa xong (thường là lỗi luật)
    }

    // Chạy cả trận bot đấu bot (dùng để thử luật và sau này mô phỏng cân bằng)
    public static class MatchRunner
    {
        // Tối đa số lần gọi PlayRound (kể cả các lần hòa oẳn tù tì). Để chặn vòng lặp vô hạn
        public const int MaxAttempts = 1000;

        public static MatchResult RunBotVsBot(CombatState state, IRandom rng)
        {
            int attempts = 0;   // đếm số lần đã gọi PlayRound

            while (!state.IsOver && attempts < MaxAttempts)
            {
                attempts++;

                RpsMove playerMove = RandomBot.ChooseRpsMove(rng);
                RpsMove botMove = RandomBot.ChooseRpsMove(rng);

                RoundRunner.PlayRound(state, playerMove, botMove, RandomBot.Chooser(rng), rng);
            }

            var result = new MatchResult();

            result.Winner = state.Winner;
            result.Rounds = state.Round;
            result.HitAttemptLimit = !state.IsOver;
            return result;
        }
    }
}