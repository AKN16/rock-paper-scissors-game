using System;
using System.Collections.Generic;

namespace Core
{
    // Một điểm trên nét vẽ. Trục y hướng LÊN (giống Unity): đáy chữ V là điểm có y nhỏ nhất
    public readonly struct DrawPoint
    {
        public readonly float X;
        public readonly float Y;
        public readonly int Stroke; // nét thứ mấy (mỗi lần nhấc bút thì tăng 1)

        public DrawPoint(float x, float y, int stroke = 0)
        {
            X = x;
            Y = y;
            Stroke = stroke;
        }
    }

    // Kết quả nhận dạng
    public readonly struct ShapeResult
    {
        public readonly RpsMove Move;  // None nếu không nhận ra
        public readonly float Distance; // khoảng cách tới mẫu gần nhất, càng nhỏ càng giống

        public ShapeResult(RpsMove move, float distance)
        {
            Move = move;
            Distance = distance;
        }
    }

    // Nhận dạng hình vẽ bằng thuật toán $P (Vatavu, Anthony, Wobbrock - ICMI 2012)
    // ○ = Búa, ▭ = Bao, V = Kéo
    // $P coi nét vẽ là một đám điểm: thứ tự nét, chiều vẽ, số nét đều không quan trọng.
    // Không bất biến với phép xoay, nên chữ V phải vẽ đứng.
    public static class ShapeRecognizer
    {
        // Số điểm sau khi lấy mẫu lại. Tài liệu dùng n = 32, mình dùng 64 vì đo thử thấy
        // tách hình đúng với hình vẽ bậy (tam giác, nguệch ngoạc) rõ hơn hẳn
        public const int SampleCount = 64;

        // Xa hơn ngưỡng này thì coi là vẽ bậy. $P gốc KHÔNG có ngưỡng, số này mình tự chọn,
        // nên chỉnh lại theo nét vẽ thật của người chơi
        public const float MaxDistance = 2.5f;

        // Bước nhảy giữa các điểm bắt đầu: floor(n^(1 - 0.5))
        private static readonly int Step = (int)Math.Floor(Math.Sqrt(SampleCount));

        private static readonly List<(RpsMove move, DrawPoint[] points)> Templates = BuildTemplates();

        public static ShapeResult Recognize(IReadOnlyList<DrawPoint> points)
        {
            DrawPoint[] cloud = Normalize(points);
            if (cloud == null) return new ShapeResult(RpsMove.None, float.PositiveInfinity);

            RpsMove best = RpsMove.None;
            float bestDistance = float.PositiveInfinity;
            foreach (var template in Templates)
            {
                float d = GreedyCloudMatch(cloud, template.points);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = template.move;
                }
            }

            if (bestDistance > MaxDistance) best = RpsMove.None;
            return new ShapeResult(best, bestDistance);
        }

        // ===== So khớp hai đám điểm =====

        private static float GreedyCloudMatch(DrawPoint[] a, DrawPoint[] b)
        {
            float min = float.PositiveInfinity;
            for (int start = 0; start < SampleCount; start += Step)
            {
                // Ghép theo cả hai chiều rồi lấy kết quả nhỏ hơn
                min = Math.Min(min, CloudDistance(a, b, start));
                min = Math.Min(min, CloudDistance(b, a, start));
            }
            return min;
        }

        // Mỗi điểm của a ghép với điểm gần nhất chưa bị ghép của b.
        // Cặp ghép càng muộn thì trọng số càng nhỏ
        private static float CloudDistance(DrawPoint[] a, DrawPoint[] b, int start)
        {
            var matched = new bool[SampleCount];
            float sum = 0f;
            for (int k = 0; k < SampleCount; k++)
            {
                int i = (start + k) % SampleCount;
                float min = float.PositiveInfinity;
                int index = 0;
                for (int j = 0; j < SampleCount; j++)
                {
                    if (matched[j]) continue;
                    float d = Distance(a[i], b[j]);
                    if (d < min)
                    {
                        min = d;
                        index = j;
                    }
                }
                matched[index] = true;
                sum += (1f - (float)k / SampleCount) * min;
            }
            return sum;
        }

        // ===== Chuẩn hóa: lấy mẫu lại -> co giãn -> dời về gốc =====

        // Trả về null nếu không đủ dữ liệu để thành hình (rỗng, chỉ chấm một cái, tọa độ lỗi)
        private static DrawPoint[] Normalize(IReadOnlyList<DrawPoint> points)
        {
            if (points == null || points.Count < 2) return null;
            float length = PathLength(points);
            if (!(length > 0f) || float.IsInfinity(length)) return null;

            DrawPoint[] cloud = Resample(points, length);
            Scale(cloud);
            TranslateToOrigin(cloud);
            return cloud;
        }

        private static float PathLength(IReadOnlyList<DrawPoint> points)
        {
            float length = 0f;
            for (int i = 1; i < points.Count; i++)
            {
                if (points[i].Stroke == points[i - 1].Stroke)
                    length += Distance(points[i - 1], points[i]);
            }
            return length;
        }

        // Rải lại đúng SampleCount điểm cách đều nhau dọc theo các nét
        private static DrawPoint[] Resample(IReadOnlyList<DrawPoint> points, float length)
        {
            float interval = length / (SampleCount - 1);
            float accumulated = 0f;
            var result = new DrawPoint[SampleCount];
            result[0] = points[0];
            int count = 1;

            for (int i = 1; i < points.Count && count < SampleCount; i++)
            {
                DrawPoint previous = points[i - 1];
                DrawPoint current = points[i];
                if (current.Stroke != previous.Stroke) continue; // không tính đoạn nhấc bút

                float d = Distance(previous, current);
                while (accumulated + d >= interval && d > 0f && count < SampleCount)
                {
                    float t = Math.Min((interval - accumulated) / d, 1f);
                    previous = new DrawPoint(
                        previous.X + t * (current.X - previous.X),
                        previous.Y + t * (current.Y - previous.Y),
                        current.Stroke);
                    result[count++] = previous;
                    d = Distance(previous, current);
                    accumulated = 0f;
                }
                accumulated += d;
            }

            // Sai số số thực có thể làm thiếu điểm cuối
            while (count < SampleCount) result[count++] = points[points.Count - 1];
            return result;
        }

        // Co giãn cho cạnh dài nhất bằng 1, giữ nguyên tỉ lệ hình
        private static void Scale(DrawPoint[] points)
        {
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;
            foreach (DrawPoint p in points)
            {
                minX = Math.Min(minX, p.X);
                minY = Math.Min(minY, p.Y);
                maxX = Math.Max(maxX, p.X);
                maxY = Math.Max(maxY, p.Y);
            }
            float size = Math.Max(maxX - minX, maxY - minY);
            for (int i = 0; i < points.Length; i++)
                points[i] = new DrawPoint((points[i].X - minX) / size, (points[i].Y - minY) / size, points[i].Stroke);
        }

        private static void TranslateToOrigin(DrawPoint[] points)
        {
            float x = 0f, y = 0f;
            foreach (DrawPoint p in points)
            {
                x += p.X;
                y += p.Y;
            }
            x /= points.Length;
            y /= points.Length;
            for (int i = 0; i < points.Length; i++)
                points[i] = new DrawPoint(points[i].X - x, points[i].Y - y, points[i].Stroke);
        }

        private static float Distance(DrawPoint a, DrawPoint b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        // ===== Mẫu có sẵn, sinh bằng code =====

        private static List<(RpsMove, DrawPoint[])> BuildTemplates()
        {
            var list = new List<(RpsMove, DrawPoint[])>();

            // $P giữ tỉ lệ rộng/cao, nên mỗi hình cần vài tỉ lệ khác nhau
            foreach (float height in new[] { 0.7f, 1f, 1.4f })
            {
                var circle = new DrawPoint[65];
                for (int i = 0; i < circle.Length; i++)
                {
                    double angle = 2 * Math.PI * i / (circle.Length - 1);
                    circle[i] = new DrawPoint((float)Math.Cos(angle), height * (float)Math.Sin(angle));
                }
                list.Add((RpsMove.Bua, Normalize(circle)));
            }

            // Thêm mẫu hơi nghiêng: không có thì hình vuông vẽ lệch dễ bị nhầm thành hình tròn
            foreach (float height in new[] { 0.4f, 0.65f, 1f, 1.5f, 2.2f })
            foreach (float degrees in new[] { -7f, 0f, 7f })
            {
                list.Add((RpsMove.Bao, Normalize(new[]
                {
                    Rotated(0, 0, degrees), Rotated(1, 0, degrees), Rotated(1, height, degrees),
                    Rotated(0, height, degrees), Rotated(0, 0, degrees)
                })));
            }

            foreach (float height in new[] { 0.6f, 1f, 1.7f })
            {
                list.Add((RpsMove.Keo, Normalize(new[]
                {
                    new DrawPoint(0, height), new DrawPoint(0.5f, 0), new DrawPoint(1, height)
                })));
            }

            return list;
        }

        private static DrawPoint Rotated(float x, float y, float degrees)
        {
            double radians = degrees * Math.PI / 180;
            double cos = Math.Cos(radians), sin = Math.Sin(radians);
            return new DrawPoint((float)(x * cos - y * sin), (float)(x * sin + y * cos));
        }
    }
}
