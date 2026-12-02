using System;

namespace Core
{
    // Trạng thái của cả trận: 2 bên, round hiện tại, ai đi trước, trận đã kết thúc chưa
    public class CombatState
    {
        public Fighter Player { get; }              // bên người chơi
        public Fighter Bot { get; }                 // bên bot
        public int Round { get; private set; }      // round hiện tại (0 = trận chưa bắt đầu)
        public Fighter FirstMover { get; private set; } // bên đi trước trong round này (null khi chưa có round nào)

        public CombatState(AnimalId playerAnimal, AnimalId botAnimal)
        {
            Player = new Fighter(playerAnimal);     // tạo bên người chơi
            Bot = new Fighter(botAnimal);           // tạo bên bot
            Round = 0;                              // chưa vào round nào
        }

        // Trận kết thúc khi có ít nhất một bên hết máu
        public bool IsOver
        {
            get
            {
                return !Player.IsAlive || !Bot.IsAlive; // trận kết thúc khi một bên chết
            }
        }

        // Bên thắng. null nếu trận chưa kết thúc hoặc cả hai cùng chết (hòa)
        public Fighter Winner
        {
            get
            {
                if (!IsOver) return null; // trận chưa kết thúc
                if (Player.IsAlive && !Bot.IsAlive) return Player; // người chơi thắng
                if (!Player.IsAlive && Bot.IsAlive) return Bot; // bot thắng
                return null; // cả hai cùng chết, hòa
            }
        }

        // Trả về bên đối diện: đưa Player vào thì ra Bot, đưa Bot vào thì ra Player
        public Fighter GetOpponent(Fighter fighter)
        {
            if (fighter == Player) return Bot;
            if (fighter == Bot) return Player;
            throw new ArgumentException("fighter phải là Player hoặc Bot của trận này");
        }

        // Bắt đầu 1 round mới: tăng số round, cho cả hai bên hồi tinh thể theo luật, ghi nhận ai đi trước
        public void StartRound(Fighter firstMover)
        {
            // Bảo vệ: bên đi trước phải là Player hoặc Bot của trận này (phần này mình viết sẵn)
            if (firstMover != Player && firstMover != Bot)
                throw new ArgumentException("firstMover phải là Player hoặc Bot của trận này");

            Round++; // tăng số round
            Player.Crystals.AdvanceTurn(); // hồi tinh thể cho người chơi
            Bot.Crystals.AdvanceTurn();    // hồi tinh thể cho bot
            FirstMover = firstMover;    // ghi nhận bên đi trước
        }

        // Kết thúc 1 round: giảm thời gian buff của cả hai bên
        public void EndRound()
        {
            Player.Buffs.EndRound(); // giảm thời gian buff của người chơi
            Bot.Buffs.EndRound();    // giảm thời gian buff của bot
        }
    }
}