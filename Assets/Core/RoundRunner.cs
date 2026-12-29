using System;
using System.Collections.Generic;

namespace Core
{
    // Kết quả của 1 round
    public class RoundOutcome
    {
        public bool Started;              // false nếu oẳn tù tì hòa (chưa sang round mới)
        public Fighter FirstMover;        // bên đi trước
        public ActionResult FirstAction;  // kết quả hành động của bên đi trước
        public ActionResult SecondAction; // kết quả hành động của bên đi sau (null nếu không tới lượt, ví dụ bên kia đã chết)
        public List<HitResult> EndHits = new List<HitResult>(); // đòn đánh cuối round (sói tiên phong)
    }

    // Chạy trọn vẹn 1 round: oẳn tù tì -> bên thắng hành động -> bên thua hành động -> hết round
    public static class RoundRunner
    {
        // Một lượt của 1 bên.
        // chooseAction(actor, opponentAction): hàm chọn hành động; opponentAction là hành động đối thủ vừa làm
        //   (ActionKind.None nếu mình là bên đi trước)
        public static ActionResult TakeTurn(CombatState state, Fighter actor, ActionKind opponentAction,
                                            Func<Fighter, ActionKind, ActionKind> chooseAction, IRandom rng)
        {
            ActionKind kind;
            if (Actions.MustSkipTurn(actor))
                kind = ActionKind.BoLuot;                       // không đủ tinh thể cho hành động nào: tự mất lượt, không hỏi chooseAction
            else
                kind = chooseAction(actor, opponentAction);     // còn hành động làm được: hỏi bên đó chọn gì

            return Actions.Execute(state, actor, kind, rng);    // thực hiện hành động đã chọn
        }

        // Chạy 1 round. Trả về outcome.Started = false nếu hòa (round không tăng)
        public static RoundOutcome PlayRound(CombatState state, RpsMove playerMove, RpsMove botMove,
                                             Func<Fighter, ActionKind, ActionKind> chooseAction, IRandom rng)
        {
            var outcome = new RoundOutcome();

            // oẳn tù tì: hòa thì chưa sang round mới, trả về luôn (Started vẫn là false)
            if (!Rules.BeginRound(state, playerMove, botMove)) return outcome;
            outcome.Started = true;
            outcome.FirstMover = state.FirstMover;

            // bên đi trước hành động (chưa thấy hành động nào của đối thủ nên truyền None)
            Fighter first = state.FirstMover;
            outcome.FirstAction = TakeTurn(state, first, ActionKind.None, chooseAction, rng);
            if (state.IsOver) return outcome;                   // đối thủ đã chết: bên kia không được đánh, không cần hết round

            // bên đi sau hành động, và "nhìn thấy" hành động bên đi trước vừa làm
            Fighter second = state.GetOpponent(first);
            outcome.SecondAction = TakeTurn(state, second, outcome.FirstAction.Kind, chooseAction, rng);

            // hết round (trận đã kết thúc thì bỏ qua)
            if (!state.IsOver) outcome.EndHits = EndOfRound(state, rng);
            return outcome;
        }

        // Cuối round: đòn mỗi lượt đánh trước (bên đi trước trước), rồi mới giảm thời gian buff
        public static List<HitResult> EndOfRound(CombatState state, IRandom rng)
        {
            var hits = new List<HitResult>();
            Fighter first = state.FirstMover;

            foreach (Fighter actor in new[] { first, state.GetOpponent(first) })
            {
                if (state.IsOver) break;                  // có người chết thì dừng
                if (actor.DonMoiLuot == null) continue;   // bên này không có đòn mỗi lượt
                hits.AddRange(AttackResolver.ResolveDamageEffect(actor, state.GetOpponent(actor), actor.DonMoiLuot, rng));
            }

            if (!state.IsOver) state.EndRound();
            return hits;
        }
    }
}