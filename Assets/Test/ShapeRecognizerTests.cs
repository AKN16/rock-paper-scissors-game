using System;
using System.Collections.Generic;
using NUnit.Framework;
using Core;

public class ShapeRecognizerTests
{
    // Tạo nét vẽ đi qua các đỉnh cho trước, mỗi cạnh chia thành nhiều điểm (giống chuột/ngón tay kéo)
    private static List<DrawPoint> Draw(int stroke, params (float x, float y)[] corners)
    {
        var points = new List<DrawPoint>();
        for (int e = 0; e < corners.Length - 1; e++)
        for (int i = 0; i <= 20; i++)
        {
            float t = i / 20f;
            points.Add(new DrawPoint(
                corners[e].x + (corners[e + 1].x - corners[e].x) * t,
                corners[e].y + (corners[e + 1].y - corners[e].y) * t,
                stroke));
        }
        return points;
    }

    private static List<DrawPoint> Circle(float centerX, float centerY, float radius)
    {
        var points = new List<DrawPoint>();
        for (int i = 0; i <= 40; i++)
        {
            double angle = 2 * Math.PI * i / 40;
            points.Add(new DrawPoint(centerX + radius * (float)Math.Cos(angle), centerY + radius * (float)Math.Sin(angle)));
        }
        return points;
    }

    private static RpsMove Recognize(List<DrawPoint> points) => ShapeRecognizer.Recognize(points).Move;

    // ===== Nhận đúng hình =====

    [TestCase(0f, 0f, 1f)]
    [TestCase(500f, 300f, 120f)]   // vị trí và kích thước không ảnh hưởng
    [TestCase(-40f, -25f, 3f)]     // tọa độ âm vẫn được
    public void Circle_IsBua(float x, float y, float radius)
    {
        Assert.AreEqual(RpsMove.Bua, Recognize(Circle(x, y, radius)));
    }

    [TestCase(100f, 100f)]   // vuông
    [TestCase(200f, 90f)]    // ngang
    [TestCase(90f, 180f)]    // dọc
    public void Rectangle_IsBao(float width, float height)
    {
        var points = Draw(0, (0, 0), (width, 0), (width, height), (0, height), (0, 0));
        Assert.AreEqual(RpsMove.Bao, Recognize(points));
    }

    [Test]
    public void Rectangle_FourStrokesAnyOrderAndDirection_IsBao()
    {
        var points = Draw(0, (100, 100), (0, 100));
        points.AddRange(Draw(1, (0, 0), (100, 0)));
        points.AddRange(Draw(2, (100, 0), (100, 100)));
        points.AddRange(Draw(3, (0, 100), (0, 0)));
        Assert.AreEqual(RpsMove.Bao, Recognize(points));
    }

    [Test]
    public void V_IsKeo_InBothDirections()
    {
        Assert.AreEqual(RpsMove.Keo, Recognize(Draw(0, (0, 100), (50, 0), (100, 100))));
        Assert.AreEqual(RpsMove.Keo, Recognize(Draw(0, (100, 100), (50, 0), (0, 100))));
    }

    [Test]
    public void V_SlightlyUneven_IsKeo()
    {
        Assert.AreEqual(RpsMove.Keo, Recognize(Draw(0, (5, 90), (60, 0), (105, 115))));
    }

    // ===== Từ chối hình lạ =====

    [Test]
    public void StraightLine_IsNone()
    {
        Assert.AreEqual(RpsMove.None, Recognize(Draw(0, (0, 0), (100, 30))));
    }

    [Test]
    public void UpsideDownV_IsNone()
    {
        Assert.AreEqual(RpsMove.None, Recognize(Draw(0, (0, 0), (50, 100), (100, 0))));
    }

    [Test]
    public void Cross_IsNone()
    {
        var points = Draw(0, (0, 0), (100, 100));
        points.AddRange(Draw(1, (0, 100), (100, 0)));
        Assert.AreEqual(RpsMove.None, Recognize(points));
    }

    [Test]
    public void Triangle_IsNone()
    {
        Assert.AreEqual(RpsMove.None, Recognize(Draw(0, (0, 0), (100, 0), (50, 87), (0, 0))));
    }

    // ===== Dữ liệu không đủ thì không được văng lỗi =====

    [Test]
    public void NullOrEmpty_IsNone()
    {
        Assert.AreEqual(RpsMove.None, ShapeRecognizer.Recognize(null).Move);
        Assert.AreEqual(RpsMove.None, Recognize(new List<DrawPoint>()));
    }

    [Test]
    public void SingleTap_IsNone()
    {
        Assert.AreEqual(RpsMove.None, Recognize(new List<DrawPoint> { new DrawPoint(5, 5) }));
        Assert.AreEqual(RpsMove.None, Recognize(new List<DrawPoint> { new DrawPoint(5, 5), new DrawPoint(5, 5) }));
    }
}
