using System;
using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.InputSystem;

// Thu nét vẽ từ chuột / ngón tay. Không biết gì về kéo búa bao
[RequireComponent(typeof(StrokeRenderer))]
public class DrawBoard : MonoBehaviour
{
    [SerializeField] private Camera cam; // để trống thì dùng Camera.main

    // Vùng được phép vẽ, tính theo tỉ lệ màn hình (0..1), gốc ở góc dưới trái
    [SerializeField] private Rect area = new Rect(0.1f, 0.08f, 0.8f, 0.5f);

    // Nhấc bút bao lâu thì coi là vẽ xong (đủ để vẽ tiếp nét sau)
    [SerializeField] private float submitDelay = 0.6f;

    // Hình nhỏ hơn mức này (tỉ lệ so với cạnh ngắn của màn hình) coi là chạm nhầm
    [SerializeField] private float minSize = 0.08f;

    private const float MinPointSpacing = 3f; // pixel

    // Bắn khi người chơi vẽ xong một hình
    public event Action<IReadOnlyList<DrawPoint>> Completed;

    private readonly List<DrawPoint> points = new List<DrawPoint>();
    private StrokeRenderer strokeRenderer;
    private Vector2 lastPosition;
    private int stroke;
    private bool active;
    private bool drawing;
    private bool clearOnNextStroke;
    private float releasedAt;

    private void Awake()
    {
        strokeRenderer = GetComponent<StrokeRenderer>();
        if (cam == null) cam = Camera.main;
    }

    public void Open()
    {
        ResetPoints();
        strokeRenderer.Clear();
        strokeRenderer.ShowFrame(new[]
        {
            ToWorld(ToPixels(area.xMin, area.yMin)), ToWorld(ToPixels(area.xMax, area.yMin)),
            ToWorld(ToPixels(area.xMax, area.yMax)), ToWorld(ToPixels(area.xMin, area.yMax))
        });
        active = true;
    }

    public void Close()
    {
        active = false;
        ResetPoints();
        strokeRenderer.Clear();
        strokeRenderer.HideFrame();
    }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (!active || pointer == null) return;

        // Tọa độ màn hình của Input System có y hướng lên, đúng với ShapeRecognizer
        Vector2 position = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame && InArea(position)) StartStroke(position);
        else if (drawing && pointer.press.isPressed) Extend(position);

        if (drawing && !pointer.press.isPressed)
        {
            Extend(position);
            drawing = false;
            stroke++;
            releasedAt = Time.unscaledTime;
        }

        if (!drawing && points.Count > 0 && Time.unscaledTime - releasedAt >= submitDelay) Submit();
    }

    private void StartStroke(Vector2 position)
    {
        if (clearOnNextStroke)
        {
            strokeRenderer.Clear();
            clearOnNextStroke = false;
        }
        drawing = true;
        lastPosition = position;
        points.Add(new DrawPoint(position.x, position.y, stroke));
        strokeRenderer.BeginStroke(ToWorld(position));
    }

    private void Extend(Vector2 position)
    {
        if (Vector2.Distance(position, lastPosition) < MinPointSpacing) return;
        lastPosition = position;
        points.Add(new DrawPoint(position.x, position.y, stroke));
        strokeRenderer.AddPoint(ToWorld(position));
    }

    private void Submit()
    {
        var drawn = new List<DrawPoint>(points);
        ResetPoints();
        clearOnNextStroke = true; // giữ hình trên màn hình tới khi người chơi vẽ lại

        if (IsBigEnough(drawn)) Completed?.Invoke(drawn);
        else strokeRenderer.Clear();
    }

    private bool IsBigEnough(List<DrawPoint> drawn)
    {
        float minX = float.MaxValue, minY = float.MaxValue;
        float maxX = float.MinValue, maxY = float.MinValue;
        foreach (DrawPoint p in drawn)
        {
            minX = Mathf.Min(minX, p.X);
            minY = Mathf.Min(minY, p.Y);
            maxX = Mathf.Max(maxX, p.X);
            maxY = Mathf.Max(maxY, p.Y);
        }
        return Mathf.Max(maxX - minX, maxY - minY) >= minSize * Mathf.Min(Screen.width, Screen.height);
    }

    private void ResetPoints()
    {
        points.Clear();
        stroke = 0;
        drawing = false;
        clearOnNextStroke = false;
    }

    private bool InArea(Vector2 position) =>
        area.Contains(new Vector2(position.x / Screen.width, position.y / Screen.height));

    private static Vector2 ToPixels(float x, float y) => new Vector2(x * Screen.width, y * Screen.height);

    private Vector3 ToWorld(Vector2 screen) =>
        cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
}
