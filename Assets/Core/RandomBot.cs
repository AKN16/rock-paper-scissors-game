using System;
using System.Collections.Generic;

namespace Core
{
    // Bot đơn giản: chọn ngẫu nhiên, chỉ chọn hành động hợp lệ
    public static class RandomBot
    {
        // Chọn ngẫu nhiên 1 nước oẳn tù tì (đều 1/3 mỗi nước)
        public static RpsMove ChooseRpsMove(IRandom rng)
        {
            int n = rng.Range(0, 3);

            switch (n)
            {
                case 0: return RpsMove.Bua;
                case 1: return RpsMove.Bao;
                case 2: return RpsMove.Keo;
            }

            throw new InvalidOperationException("rng.Range(0, 3) trả về giá trị ngoài 0..2: " + n);
        }

        // Chọn ngẫu nhiên 1 hành động trong các hành động đang dùng được. Không có hành động nào thì BoLuot
        public static ActionKind ChooseAction(Fighter actor, IRandom rng)
        {
            var usable = new List<ActionKind>();

            foreach (var action in new[] { ActionKind.DanhThuong, ActionKind.Skill, ActionKind.Ulti })
            {
                if (Actions.CanUse(actor, action))
                    usable.Add(action);
            }

            if (usable.Count == 0)
                return ActionKind.BoLuot;

            return usable[rng.Range(0, usable.Count)];
        }

        // Tạo hàm chọn hành động đúng kiểu mà RoundRunner.PlayRound cần (phần này mình viết sẵn)
        // Bot đơn giản bỏ qua hành động đối thủ vừa làm
        public static Func<Fighter, ActionKind, ActionKind> Chooser(IRandom rng)
        {
            return (actor, opponentAction) => ChooseAction(actor, rng);
        }
    }
}