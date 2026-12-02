# Kéo Búa Bao – Đấu Thú Theo Lượt (Đang thực hiện)

Game đấu thú theo lượt làm bằng **Unity 6.3 LTS**, xây trên nền oẳn tù tì (kéo – búa – bao). Người chơi vẽ ký hiệu bằng tay để ra đòn, đấu với bot offline. Mục tiêu là bản **WebGL đăng lên itch.io**.

> **Trạng thái:** đang phát triển. Phần logic lõi (`Core`) đã có và có unit test, phần lượt chơi, bot, nhận diện nét vẽ và giao diện chưa làm. Xem bảng [Tiến độ](#tiến-độ).

## Ý tưởng

- Hai bên mỗi lượt chọn hành động (đánh thường / skill / ulti) và ra một nước oẳn tù tì.
- Oẳn tù tì quyết định **ai đi trước**. Hòa lần đầu thì chơi lại một lần, hòa lần hai thì chọn ngẫu nhiên.
- Mỗi con thú có **3 chiêu** và **1 nội tại** (kỹ năng bị động).
- Skill và ulti tốn **tinh thể năng lượng**. Không đủ tinh thể thì không dùng được.

### Nhân vật

| Thú | Đánh thường | Skill | Ulti |
| --- | --- | --- | --- |
| Cá sấu | Xé | Cường hóa giáp | Cú xoay tử thần |
| Báo đốm | Vồ | Săn mồi | Cắn xuyên sọ |
| Gấu nâu | Tát | Ăn sashimi | Cuồng nộ |
| Sói | Cắn | Chiến thuật | Đánh hội đồng |
| Quokka | Ném đá | Sinh sản | Đại nghĩa diệt thân |

Cả 5 con hiện dùng chung một bộ chỉ số thử nghiệm (HP 500, sát thương 80, giáp 100, tỉ lệ bạo 50%, né 20%, sát thương bạo 100%). Bộ số này nằm ở một chỗ duy nhất (`BaseStats`) và sẽ được chỉnh khi cân bằng.

### Luật chính (đã cài đặt trong `Core`)

- **Tinh thể năng lượng:** mỗi bên bắt đầu với 3, tối đa 8, **+2 tinh thể mỗi 5 round**.
  Chi phí (đánh thường / skill / ulti): 0 / 2 / 3, riêng Gấu nâu là 1 / 3 / 4.
- **Sát thương:** giáp giảm 40% vào mỗi đòn, sàn bằng 0 (không hồi máu ngược).
  Thứ tự mỗi đòn: né → nhân bạo → trừ giáp. Toàn bộ số liệu là số nguyên, làm tròn gần nhất.
- **Buff:** tính theo round, dùng lại cùng skill thì làm mới thời gian chứ không cộng dồn. Buff giáp cộng gộp rồi nhân với giáp gốc.
- **Tỉ lệ né và bạo** không bị chặn khi lưu, chỉ kẹp lúc tung xúc xắc (né tối đa 90%, bạo trong khoảng 0–100%).

## Cấu trúc dự án

```
Assets/
├── Core/     # Logic thuần C# (asmdef "Core"), không phụ thuộc UnityEngine
├── Game/     # Luồng game, nhập ký hiệu (chưa làm)
├── UI/       # Giao diện trận đấu (chưa làm)
└── Test/     # Unit test EditMode (asmdef "Test", tham chiếu Core)
```

Logic game tách riêng khỏi Unity để test nhanh trong EditMode và sau này dùng cho bot mô phỏng hàng nghìn trận để cân bằng.

## Chạy test

1. Mở project bằng **Unity 6.3 LTS (6000.3.10f1)**.
2. Vào `Window → General → Test Runner`.
3. Chọn tab **EditMode** và bấm **Run All**.

Các nhóm test hiện có: `CharacterDb`, `CrystalPool`, `DamageCalculator`, `BuffSet`, `StatCalculator`.

## Tiến độ

| Hạng mục | Trạng thái |
| --- | --- |
| Dữ liệu nhân vật (`CharacterDb`, `Enums`) | Xong, có test |
| Tinh thể năng lượng (`CrystalPool`) | Xong, có test |
| Công thức sát thương (`DamageCalculator`) | Xong, có test |
| Buff theo round (`Buff`, `BuffSet`) | Xong, có test |
| Tính chỉ số cuối (`StatCalculator`) | XOng, có test |
| Nội tại có điều kiện (HP dưới ngưỡng, xác suất) | Xong, có test |
| Luật lượt chơi (`Rules`, `CombatState`) | Đang làm |
| Bot (chấm điểm bằng mô phỏng luật + softmax) | Chưa làm |
| Nhận diện ký hiệu ○ ▭ V (C# thuần, chạy được trên WebGL và điện thoại) | Chưa làm |
| Giao diện 2D, hoạt ảnh, bản WebGL trên itch.io | Chưa làm |

## Công nghệ

Unity 6.3 LTS · C# · NUnit (Unity Test Framework) · WebGL

## Tác giả

**Huỳnh Thị Kim Ngọc** 
