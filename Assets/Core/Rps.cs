using System;

namespace Core
{
    // Kết quả oẳn tù tì nhìn từ phía bên thứ nhất
    public enum RpsResult
    {
        Draw,   // hòa
        Win,    // bên thứ nhất thắng
        Lose    // bên thứ nhất thua
    }

    // Luật oẳn tù tì
    public static class Rps
    {
        // a có thắng b không? (true nếu a thắng, ngược lại false, kể cả khi hòa)
        public static bool Beats(RpsMove a, RpsMove b)
        {
            if (a == RpsMove.Keo && b == RpsMove.Bao) return true;
            if (a == RpsMove.Bua && b == RpsMove.Keo) return true;
            if (a == RpsMove.Bao && b == RpsMove.Bua) return true;
            else return false;
        }

        // So 2 nước đi, trả về kết quả nhìn từ phía a
        public static RpsResult Compare(RpsMove a, RpsMove b)
        {
            // Bảo vệ: chưa chọn nước đi (None) thì không so được (phần này mình viết sẵn)
            if (a == RpsMove.None || b == RpsMove.None)
                throw new ArgumentException("Cả hai bên phải chọn nước đi trước khi so");

            if (a == b) return RpsResult.Draw;
            if (Beats(a, b)) return RpsResult.Win;
            else return RpsResult.Lose;
        }
    }
}