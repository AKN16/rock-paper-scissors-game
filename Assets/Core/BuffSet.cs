using System;
using System.Collections.Generic;

namespace Core
{
    // Danh sách các buff đang chạy trên 1 nhân vật
    public class BuffSet
    {
        // Danh sách buff thật sự (chỉ lớp này được sửa)
        private readonly List<Buff> buffs = new List<Buff>();

        // Cho bên ngoài chỉ được ĐỌC danh sách (test dùng cái này để kiểm tra)
        public IReadOnlyList<Buff> Buffs => buffs;

        // Thêm buff mới. Nếu đã có buff cùng Id VÀ cùng Stat thì làm mới thời gian, không thêm cái thứ hai
        // theoGoc: true nếu buff tính theo giá trị gốc (giáp), mặc định false
        public void AddOrRefresh(string id, Stat stat, int amount, int durationRounds, bool theoGoc = false)
        {
            foreach (var b in buffs) //vòng lặp duyệt từ thành phần trong danh sách
                                     //for thì dùng khi biết vị trí hiện tại và số vòng lặp
                                     // while là vong lặp điều kiện
            {
                if (b.Id == id && b.Stat == stat) // nếu buff có cùng id và stat thì làm mới thời gian
                {
                    b.Refresh(durationRounds); // làm mới thời gian
                    return; // xong, thoát khỏi hàm
                }
            }
            buffs.Add(new Buff(id, stat, amount, durationRounds, theoGoc)); //không có thì tạo new buff và thêm vào danh sách
        }

        // Gọi vào CUỐI mỗi round: mọi buff giảm 1 round, buff nào hết hạn thì bị xóa khỏi danh sách
        public void EndRound()
        {
            foreach (var b in buffs)
            {
                b.Tick(); // giảm 1 round
            }
            buffs.RemoveAll(b => b.IsExpired); // xóa buff hết hạn
        }

        // Tổng giá trị cộng thêm của mọi buff đang chạy thuộc chỉ số 'stat' (cộng điểm phần trăm)
        public int GetTotal(Stat stat)
        {
            int total = 0; // khai báo total = 0
            foreach (var b in buffs)
            {
                if (b.Stat == stat)
                    total += b.Amount; // cộng dồn Amount của buff có Stat == stat
            }
            return total; // trả về tổng cộng dồn
        }
    }
}