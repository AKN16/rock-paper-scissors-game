using System;

namespace Core
{
    // Các luật của trận đấu (chỉ chứa hàm, không giữ trạng thái)
    public static class Rules
    {
        // Xác định bên đi trước từ nước oẳn tù tì của 2 bên
        // Trả về null nếu hòa (lớp Game sẽ cho oẳn tù tì lại)
        public static Fighter GetFirstMover(CombatState state, RpsMove playerMove, RpsMove botMove)
        {
            RpsResult result = Rps.Compare(playerMove, botMove); // kết quả nhìn từ phía người chơi
            if (result == RpsResult.Win) return state.Player;    // người chơi thắng thì đi trước
            if (result == RpsResult.Lose) return state.Bot;      // người chơi thua thì bot đi trước
            return null;                                         // hòa thì chưa có ai đi trước
        }

        // Thử bắt đầu round mới từ kết quả oẳn tù tì
        // Trả về true nếu bắt đầu được, false nếu hòa (round KHÔNG tăng, phải oẳn tù tì lại)
        public static bool BeginRound(CombatState state, RpsMove playerMove, RpsMove botMove)
        {
            Fighter first = GetFirstMover(state, playerMove, botMove); // lấy bên đi trước
            if (first == null) return false;                           // hòa: không làm gì, báo lại để chơi lại
            state.StartRound(first);                                   // có người thắng: sang round mới
            return true;
        }
    }
}