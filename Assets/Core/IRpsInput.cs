using System;
using Core;

// Cách người chơi chọn kéo / búa / bao (vẽ hình hoặc bấm nút). GameFlow chỉ cần biết interface này
public interface IRpsInput
{
    event Action<RpsMove> MoveChosen; // bắn đúng 1 lần cho mỗi lần Begin

    void Begin();  // bắt đầu chờ người chơi chọn
    void Cancel(); // hủy chờ (hết giờ, thoát trận...)
}
