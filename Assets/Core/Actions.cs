using System;
using System.Collections.Generic;

namespace Core
{
    // Kết quả của 1 hành động trong lượt
    public class ActionResult
    {
        public bool Performed;  // hành động được thực hiện
        public bool Skipped;    // mất lượt hợp lệ (BoLuot khi không đủ tinh thể cho hành động nào)
        public List<HitResult> Hits = new List<HitResult>(); // các đòn đã đánh (nếu có)
        public ActionKind Kind; // hành động đã chọn (để bên đi sau biết bên đi trước vừa làm gì)   <- THÊM DÒNG NÀY
    }

    // Thực hiện hành động của 1 bên trong lượt
    public static class Actions
    {
        // Đổi số thực (0,8 = 80%) sang điểm phần trăm nguyên (80), làm tròn gần nhất
        private static int ToPercent(float value)
        {
            return (int)Math.Round(value * 100, MidpointRounding.AwayFromZero);
        }

        // Lấy chiêu tương ứng với hành động: Skills[0] thường, [1] skill, [2] ulti. Hành động khác thì null
        public static SkillDef GetSkill(Fighter fighter, ActionKind kind)
        {
            switch (kind)
            {
                case ActionKind.DanhThuong: return fighter.Def.Skills[0];
                case ActionKind.Skill: return fighter.Def.Skills[1];
                case ActionKind.Ulti: return fighter.Def.Skills[2];
                default: return null;
            }
        }

        // Có dùng được hành động này không (có chiêu và đủ tinh thể)
        public static bool CanUse(Fighter fighter, ActionKind kind)
        {
            SkillDef skill = GetSkill(fighter, kind);
            return skill != null && fighter.Crystals.CanAfford(skill.CrystalCost);
        }

        // Mất lượt khi không đủ tinh thể cho BẤT KỲ hành động nào (Gấu xám hết tinh thể: đánh thường cũng tốn 1)
        public static bool MustSkipTurn(Fighter fighter)
        {
            return !CanUse(fighter, ActionKind.DanhThuong)
                && !CanUse(fighter, ActionKind.Skill)
                && !CanUse(fighter, ActionKind.Ulti);
        }

        // Thực hiện hành động của 'actor'. Không hợp lệ thì trả về kết quả Performed = false và KHÔNG thay đổi gì
        public static ActionResult Execute(CombatState state, Fighter actor, ActionKind kind, IRandom rng)
        {
            var result = new ActionResult();
            result.Kind = kind;

            // Trận đã kết thúc hoặc người hành động đã chết thì không làm gì
            if (state.IsOver || !actor.IsAlive) return result;

            // Bỏ lượt: chỉ hợp lệ khi thật sự không đủ tinh thể cho hành động nào
            if (kind == ActionKind.BoLuot)
            {
                result.Skipped = MustSkipTurn(actor);
                return result;
            }

            // Không đủ tinh thể (hoặc hành động không có chiêu) thì từ chối
            if (!CanUse(actor, kind)) return result;

            SkillDef skill = GetSkill(actor, kind);
            actor.Crystals.TrySpend(skill.CrystalCost);   // trừ tinh thể trước
            Fighter target = state.GetOpponent(actor);    // đối thủ

            // Ghi nhận TRƯỚC khi chạy hiệu ứng: lúc tung chiêu trong túi có con không
            bool coConTrongTui = actor.ConTrongTui > 0;

            // Thực hiện từng hiệu ứng theo đúng thứ tự khai báo trong CharacterDb
            foreach (EffectDef effect in skill.Effects)
            {
                switch (effect.Kind)
                {
                    case EffectKind.Damage:
                        // đòn "mỗi lượt" chỉ bật lên, RoundRunner sẽ đánh ở cuối round
                        if (effect.MoiLuot)
                        {
                            actor.BatDonMoiLuot(effect);
                            break;
                        }
                        // gây sát thương (nhiều đòn, đòn thêm) bằng AttackResolver
                        result.Hits.AddRange(AttackResolver.ResolveDamageEffect(actor, target, effect, rng));
                        break;

                    case EffectKind.BuffStat:
                        // buff lên chính người dùng chiêu. Buff chưa có thời hạn (Turns = 0) thì bỏ qua, chờ chốt số liệu
                        // buff "chỉ khi không có con": còn con để ném thì bỏ qua
                        if (effect.ChiKhiKhongCoCon && coConTrongTui) break;
                        if (effect.Turns > 0)
                        {
                            // Id theo nguồn: cùng chiêu của cùng con thú thì làm mới chứ không cộng dồn
                            string buffId = actor.Def.Id + "_" + skill.Id;
                            actor.Buffs.AddOrRefresh(buffId, effect.Stat, ToPercent(effect.Amount), effect.Turns, effect.TheoGoc);
                        }
                        break;

                    case EffectKind.GainCrystal:
                        actor.Crystals.Gain(effect.Crystals); // Gấu xám ăn sashimi: hồi 6 tinh thể (cắt ở 8)
                        break;

                    case EffectKind.Summon:
                        if (effect.MoiNhu)
                        {
                            // ném con làm mồi nhử, máu = HpRatio x máu tối đa của mẹ (túi rỗng thì không có gì xảy ra)
                            actor.NemCon(DamageCalculator.ApplyPercent(actor.Def.MaxHp, ToPercent(effect.HpRatio)));
                        }
                        else
                        {
                            // sinh ngẫu nhiên Count..MaxCount con vào túi
                            int max = Math.Max(effect.Count, effect.MaxCount);
                            actor.ThemCon(max > effect.Count ? rng.Range(effect.Count, max + 1) : effect.Count);
                        }
                        break;
                }
            }

            // nội tại kích hoạt khi dùng skill / ulti (chạy sau hiệu ứng của chiêu)
            if (kind == ActionKind.Skill)
                RunPassives(actor, target, PassiveTrigger.DungSkill, rng, result);
            else if (kind == ActionKind.Ulti)
                RunPassives(actor, target, PassiveTrigger.DungUlti, rng, result);

            result.Performed = true;
            return result;
        }

        // Tung tỉ lệ cho từng nội tại đúng điều kiện, trúng thì áp dụng hiệu ứng
        private static void RunPassives(Fighter actor, Fighter target, PassiveTrigger trigger,
                                        IRandom rng, ActionResult result)
        {
            foreach (PassiveDef passive in actor.Def.Passives)
            {
                if (passive.Trigger != trigger || !rng.Roll(ToPercent(passive.Chance))) continue;

                foreach (EffectDef effect in passive.Effects)
                {
                    if (effect.Kind == EffectKind.Damage)
                    {
                        // Gấu xám: thêm 1 tát
                        result.Hits.AddRange(AttackResolver.ResolveDamageEffect(actor, target, effect, rng));
                    }
                    else if (effect.Kind == EffectKind.BuffStat && effect.Turns > 0)
                    {
                        // Id riêng của nội tại để cộng thêm với buff của skill, không ghi đè
                        string buffId = actor.Def.Id + "_" + passive.Id;
                        actor.Buffs.AddOrRefresh(buffId, effect.Stat, ToPercent(effect.Amount), effect.Turns, effect.TheoGoc);
                    }
                }
            }
        }
    }
}