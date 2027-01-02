# Kéo Búa Bao – Đấu Thú Theo Lượt (Đang thực hiện)

Game đấu thú theo lượt làm bằng **Unity 6.3 LTS**, xây trên nền oẳn tù tì (kéo – búa – bao). Người chơi vẽ ký hiệu bằng tay để ra đòn, đấu với bot offline. Mục tiêu là bản **WebGL đăng lên itch.io**.

> **Trạng thái:** đang phát triển. Phần luật trận đấu và nhận diện hình vẽ đã có; chưa có giao diện và chưa chơi được trong trận.

## Ý tưởng

- Mỗi round, hai bên ra một nước oẳn tù tì. Bên thắng đi trước.
- Đến lượt, mỗi bên chọn đánh thường, skill hoặc ulti. Bên đi sau biết bên đi trước vừa chọn gì.
- Skill và ulti tốn **tinh thể năng lượng**. Không đủ cho bất kỳ hành động nào thì mất lượt.
- Mỗi con thú có **3 chiêu** và **1–2 nội tại** (kỹ năng bị động).
- Ký hiệu vẽ tay: ○ = Búa, ▭ = Bao, V = Kéo.

## Nhân vật

| Thú | Đánh thường | Skill | Ulti |
| --- | --- | --- | --- |
| Cá sấu | Xé (0) | Cường hóa giáp (2) | Cú xoay tử thần (3) |
| Báo đốm | Vồ (0) | Săn mồi (2) | Cắn xuyên sọ (3) |
| Gấu xám | Tát (1) | Ăn sashimi (3) | Cuồng nộ (4) |
| Sói | Cắn (0) | Chiến thuật (2) | Đánh hội đồng (3) |
| Quokka | Ném đá (0) | Sinh sản (2) | Đại nghĩa diệt thân (3) |

Số trong ngoặc là số tinh thể phải tốn.

### Chiêu và nội tại

**Cá sấu**
- Cường hóa giáp: +80% giáp gốc trong 3 round.
- Cú xoay tử thần: đánh 3 đòn, +20% giáp gốc trong 3 round.
- Nội tại *Cảnh giác*: HP dưới 30% thì +50% giáp gốc và +10% né.

**Báo đốm**
- Săn mồi: +50% né và +20% tỉ lệ bạo trong 2 round.
- Cắn xuyên sọ: 1 đòn chắc chắn bạo (vẫn có thể bị né).
- Nội tại *Săn mồi bạo kích*: khi dùng skill, 20% cơ hội +30% tỉ lệ bạo trong 2 round.
- Nội tại *Hoảng sợ*: HP dưới 30% thì -40% tỉ lệ bạo và +50% né.

**Gấu xám**
- Tát: 40% cơ hội đánh thêm 1 đòn.
- Ăn sashimi: hồi 6 tinh thể.
- Cuồng nộ: +50% sát thương bạo và +30% tỉ lệ đánh thêm đòn trong 3 round.
- Nội tại *Bão tát*: khi dùng ulti, 15% cơ hội tát thêm 1 cái.

**Sói**
- Chiến thuật: sói tiên phong đánh 20% sát thương, xuyên giáp, ở cuối mỗi round cho tới hết trận. Dùng lại không cộng dồn.
- Đánh hội đồng: sói chính đánh 100%, thêm 4 đòn của sói phụ, mỗi đòn 50%.
- Nội tại *Lá chắn*: mỗi đòn phải nhận, 25% cơ hội sói già gánh 40% sát thương. Khi HP dưới 20% thì gánh 70%.

**Quokka** (phần lớn chưa hoạt động, xem mục Tiến độ)
- Sinh sản: tạo 1–2 quokka con dự bị.
- Đại nghĩa diệt thân: ném con làm mồi nhử; không có con thì +30% né.
- Nội tại *Thế thân*: 10% đổi quokka con đang đứng sân; không có con đứng sân thì +20% né.

## Luật chính (đã cài đặt trong `Core`)

- **Chỉ số:** cả 5 con đang dùng chung bộ số thử nghiệm: HP 500, sát thương 80, giáp 100, tỉ lệ bạo 50%, né 20%, sát thương bạo 100%. Bộ số nằm ở `BaseStats` và sẽ chỉnh khi cân bằng.
- **Tinh thể:** bắt đầu với 3, tối đa 8, +2 mỗi 5 round.
- **Sát thương:** thứ tự mỗi đòn là né → nhân bạo → trừ giáp → sói già gánh → trừ HP. Phần trừ giáp bằng 40% chỉ số giáp, sát thương thấp nhất là 0. Số liệu là số nguyên, làm tròn gần nhất.
- **Buff:** tính theo round, dùng lại cùng skill thì làm mới thời gian chứ không cộng dồn. Buff giáp cộng gộp rồi nhân với giáp gốc.
- **Né và bạo:** chỉ kẹp lúc tung xúc xắc (né 0–90%, bạo 0–100%).
- **Oẳn tù tì hòa:** round không tăng, hai bên ra lại.
- **Kết thúc:** một bên hết HP là trận dừng ngay.

> **Dự định, chưa cài:** hòa lần đầu thì chơi lại một lần, hòa lần hai thì chọn ngẫu nhiên bên đi trước.

## Cấu trúc dự án

```
Assets/
├── Core/     # Luật, dữ liệu, nhận diện hình (asmdef "Core")
├── Game/     # Luồng game, nhập ký hiệu (file còn trống)
├── UI/       # Giao diện trận đấu (file còn trống)
├── Test/     # Unit test EditMode (asmdef "Test", tham chiếu Core)
├── Scenes/   # Main.unity
└── Settings/ # Cấu hình URP 2D, Input System
```

Logic game được tách khỏi Unity để test nhanh trong EditMode và để mô phỏng nhiều trận khi cân bằng.

> **Việc cần sửa:** `DrawBoard.cs`, `DrawRpsInput.cs`, `IRpsInput.cs` và `StrokeRenderer.cs` đang nằm trong `Core` nhưng phụ thuộc UnityEngine. Cần chuyển sang `Game/` để `Core` chỉ còn C# thuần.

## Chạy test

1. Mở project bằng **Unity 6.3 LTS (6000.3.10f1)**.
2. Vào `Window → General → Test Runner`.
3. Chọn tab **EditMode** và bấm **Run All**.

Các nhóm test hiện có:

- **Dữ liệu và chỉ số:** `CharacterDb`, `CrystalPool`, `DamageCalculator`, `BuffSet`, `StatCalculator`, `Fighter`.
- **Luật trận đấu:** `Rps`, `Rules`, `CombatState`, `AttackResolver`, `Actions`, `RoundRunner`, `MatchRunner`.
- **Khác:** `Random`, `RandomBot`, `ShapeRecognizer`.

## Tiến độ

| Hạng mục | Trạng thái |
| --- | --- |
| Dữ liệu nhân vật (`CharacterDb`, `Enums`) | Xong, có test |
| Tinh thể, sát thương, buff, chỉ số cuối | Xong, có test |
| Xử lý đòn đánh, hành động, round (`AttackResolver`, `Actions`, `RoundRunner`) | Xong, có test |
| Nội tại của Cá sấu, Báo đốm, Gấu xám, Sói | Xong |
| Triệu hồi và nội tại của Quokka | Chưa làm |
| Luật hòa oẳn tù tì lần hai | Chưa làm |
| Bot ngẫu nhiên và chạy trận bot đấu bot (`RandomBot`, `MatchRunner`) | Xong, có test |
| Bot chấm điểm bằng mô phỏng luật + softmax (`Botbrain`) | Đã làm, cần kiểm lại|
| Mô phỏng cân bằng (`BalanceSimTests`) | Chưa làm |
| Nhận diện ký hiệu ○ ▭ V (`ShapeRecognizer`, thuật toán $P) | Xong, có test (cần test thêm nét vẽ thực tế) |
| Nhập bằng nét vẽ (chuột / cảm ứng) | Đã viết, cần chuyển khỏi `Core` và thử trên thiết bị |
| Luồng game, nút chọn thay cho vẽ | Chưa làm |
| Giao diện 2D, hoạt ảnh, bản WebGL trên itch.io | Chưa làm |

## Công nghệ

Unity 6.3 LTS · C# · Input System · URP 2D · NUnit (Unity Test Framework) · WebGL (mục tiêu)

## Tác giả

**Huỳnh Thị Kim Ngọc**
