using System;
using System.Collections.Generic;

namespace Core
{
    // Đầu não của bot: thử từng hành động trên BẢN SAO của trận, mô phỏng vài round, chấm điểm,
    // rồi chọn bằng softmax. Trận thật không bị thay đổi.
    public static class BotBrain
    {
        public const double DefaultTemperature = 0.05; // càng thấp bot càng "khôn", càng cao càng ngẫu nhiên
        public const int DefaultSamples = 200;         // số lần mô phỏng cho mỗi hành động
        public const int DefaultHorizon = 8;           // số round nhìn trước (tính cả round hiện tại)
        private const double CrystalWeight = 0.02;     // giá trị của 1 tinh thể khi chấm điểm

        // Oẳn tù tì: chọn ngẫu nhiên đều, không hề nhìn nét vẽ của người chơi
        public static RpsMove ChooseRpsMove(IRandom rng)
        {
            return RandomBot.ChooseRpsMove(rng);
        }

        // Tạo hàm chọn hành động đúng kiểu mà RoundRunner.PlayRound cần
        public static Func<Fighter, ActionKind, ActionKind> Chooser(CombatState state, IRandom rng,
            double temperature = DefaultTemperature, int samples = DefaultSamples, int horizon = DefaultHorizon)
        {
            // opponentAction == None nghĩa là mình đi trước (đối thủ chưa hành động)
            return (actor, opponentAction) => ChooseAction(state, actor, opponentAction == ActionKind.None,
                                                           rng, temperature, samples, horizon);
        }

        // Chọn 1 hành động cho 'actor'. Không dùng được gì thì BoLuot
        public static ActionKind ChooseAction(CombatState state, Fighter actor, bool actsFirst, IRandom rng,
            double temperature = DefaultTemperature, int samples = DefaultSamples, int horizon = DefaultHorizon)
        {
            var usable = new List<ActionKind>(); // các hành động đủ tinh thể
            foreach (var kind in new[] { ActionKind.DanhThuong, ActionKind.Skill, ActionKind.Ulti })
                if (Actions.CanUse(actor, kind)) usable.Add(kind);

            if (usable.Count == 0) return ActionKind.BoLuot; // không có gì để làm
            if (usable.Count == 1) return usable[0];         // chỉ 1 lựa chọn, khỏi mô phỏng

            int seed = rng.Range(0, 1000000); // hạt giống chung cho đợt mô phỏng này
            var scores = new double[usable.Count];
            for (int i = 0; i < usable.Count; i++)
                scores[i] = Evaluate(state, actor, usable[i], actsFirst, seed, samples, horizon);

            return usable[PickSoftmax(scores, temperature, rng)];
        }

        // Điểm trung bình của 1 hành động qua nhiều lần mô phỏng
        public static double Evaluate(CombatState state, Fighter actor, ActionKind kind, bool actsFirst,
            int seed, int samples = DefaultSamples, int horizon = DefaultHorizon)
        {
            double total = 0;
            for (int s = 0; s < samples; s++)
            {
                // mọi hành động dùng cùng dãy seed để so sánh công bằng hơn, giảm nhiễu
                var rng = new SystemRandom(seed + s);
                CombatState sim = Clone(state);
                Fighter me = actor == state.Player ? sim.Player : sim.Bot; // "mình" trong bản sao
                Simulate(sim, me, kind, actsFirst, horizon, rng);
                total += Score(sim, me);
            }
            return total / Math.Max(1, samples);
        }

        // Chạy hành động đang xét, đi hết round hiện tại, rồi đánh ngẫu nhiên thêm vài round
        private static void Simulate(CombatState sim, Fighter me, ActionKind kind, bool actsFirst,
                                     int horizon, IRandom rng)
        {
            Actions.Execute(sim, me, kind, rng);

            // mình đi trước thì đối thủ còn 1 lượt trong round này (đoán là đánh ngẫu nhiên)
            if (actsFirst && !sim.IsOver)
                RoundRunner.TakeTurn(sim, sim.GetOpponent(me), kind, RandomBot.Chooser(rng), rng);

            // kết thúc round hiện tại (đòn mỗi lượt + giảm buff)
            if (!sim.IsOver && sim.FirstMover != null) RoundRunner.EndOfRound(sim, rng);

            for (int r = 1; r < horizon && !sim.IsOver; r++)
            {
                RpsMove a = RandomBot.ChooseRpsMove(rng);
                RpsMove b = RandomBot.ChooseRpsMove(rng);
                while (a == b) b = RandomBot.ChooseRpsMove(rng); // bỏ qua hòa để round luôn chạy
                RoundRunner.PlayRound(sim, a, b, RandomBot.Chooser(rng), rng);
            }
        }

        // Chấm điểm từ phía 'me': thắng/thua quan trọng nhất, sau đó tới chênh lệch % máu và tinh thể
        private static double Score(CombatState sim, Fighter me)
        {
            Fighter foe = sim.GetOpponent(me);
            double score = (double)me.Hp / me.Def.MaxHp - (double)foe.Hp / foe.Def.MaxHp;
            score += CrystalWeight * (me.Crystals.Current - foe.Crystals.Current);
            if (!foe.IsAlive) score += 1; // hạ được đối thủ
            if (!me.IsAlive) score -= 1;  // bị hạ
            return score;
        }

        // Softmax: điểm cao được chọn nhiều hơn. temperature <= 0 thì luôn chọn điểm cao nhất
        public static int PickSoftmax(double[] scores, double temperature, IRandom rng)
        {
            int best = 0;
            for (int i = 1; i < scores.Length; i++)
                if (scores[i] > scores[best]) best = i;
            if (temperature <= 0) return best;

            var weights = new double[scores.Length];
            double sum = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                // trừ điểm cao nhất trước khi exp để không bị tràn số
                weights[i] = Math.Exp((scores[i] - scores[best]) / temperature);
                sum += weights[i];
            }

            double roll = rng.Range(0, 1000000) / 1000000.0 * sum; // điểm rơi trong khoảng [0, sum)
            for (int i = 0; i < weights.Length; i++)
            {
                roll -= weights[i];
                if (roll < 0) return i;
            }
            return best; // phòng sai số số thực
        }

        // Sao chép trận bằng các hàm public sẵn có.
        // LƯU Ý: Fighter có thêm trạng thái mới (vd: túi quokka) thì phải chép thêm ở CopyFighter
        public static CombatState Clone(CombatState state)
        {
            var copy = new CombatState(state.Player.Def.Id, state.Bot.Def.Id);
            if (state.FirstMover != null)
            {
                Fighter first = state.FirstMover == state.Player ? copy.Player : copy.Bot;
                // gọi đủ số round để Round và bộ đếm hồi tinh thể khớp với trận thật
                for (int i = 0; i < state.Round; i++) copy.StartRound(first);
            }
            CopyFighter(state.Player, copy.Player); // chép SAU khi StartRound để ghi đè tinh thể
            CopyFighter(state.Bot, copy.Bot);
            return copy;
        }

        private static void CopyFighter(Fighter from, Fighter to)
        {
            to.TakeDamage(to.Hp - from.Hp); // máu

            int diff = from.Crystals.Current - to.Crystals.Current; // tinh thể
            if (diff > 0) to.Crystals.Gain(diff);
            else to.Crystals.TrySpend(-diff);

            foreach (var b in from.Buffs.Buffs) // buff đang chạy, giữ số round còn lại
                to.Buffs.AddOrRefresh(b.Id, b.Stat, b.Amount, b.RemainingRounds, b.TheoGoc);

            if (from.CoConDungSan) // quokka con đang đứng sân, giữ đúng máu còn lại
            {
                to.ThemCon(1);
                to.NemCon(from.ConHp);
            }
            to.ThemCon(from.ConTrongTui); // con còn trong túi

            if (from.DonMoiLuot != null) to.BatDonMoiLuot(from.DonMoiLuot); // sói tiên phong
        }
    }
}
