using System.Collections.Generic;
using UnityEngine;

// Chỉ lo việc hiện nét vẽ: mỗi nét là một LineRenderer con
public class StrokeRenderer : MonoBehaviour
{
    [SerializeField] private Material material;          // để trống thì dùng Sprites/Default
    [SerializeField] private float width = 0.08f;
    [SerializeField] private Color strokeColor = Color.white;
    [SerializeField] private Color frameColor = new Color(1f, 1f, 1f, 0.25f);
    [SerializeField] private int sortingOrder = 100;     // vẽ đè lên sprite

    private readonly List<LineRenderer> strokes = new List<LineRenderer>();
    private LineRenderer frame;
    private Material fallback;

    public void BeginStroke(Vector3 position)
    {
        strokes.Add(CreateLine("Stroke", strokeColor, width));
        AddPoint(position);
    }

    public void AddPoint(Vector3 position)
    {
        if (strokes.Count == 0) return;
        LineRenderer line = strokes[strokes.Count - 1];
        line.positionCount++;
        line.SetPosition(line.positionCount - 1, position);
    }

    public void Clear()
    {
        foreach (LineRenderer line in strokes)
            if (line != null) Destroy(line.gameObject);
        strokes.Clear();
    }

    // Khung mờ cho biết vẽ ở đâu
    public void ShowFrame(Vector3[] corners)
    {
        if (frame == null)
        {
            frame = CreateLine("Frame", frameColor, width * 0.5f);
            frame.loop = true;
        }
        frame.enabled = true;
        frame.positionCount = corners.Length;
        frame.SetPositions(corners);
    }

    public void HideFrame()
    {
        if (frame != null) frame.enabled = false;
    }

    private LineRenderer CreateLine(string name, Color color, float lineWidth)
    {
        var child = new GameObject(name);
        child.transform.SetParent(transform, false);

        var line = child.AddComponent<LineRenderer>();
        if (material == null && fallback == null) fallback = new Material(Shader.Find("Sprites/Default"));
        line.sharedMaterial = material != null ? material : fallback;
        line.useWorldSpace = true;
        line.positionCount = 0;
        line.startWidth = line.endWidth = lineWidth;
        line.startColor = line.endColor = color;
        line.numCapVertices = 4;
        line.numCornerVertices = 4;
        line.sortingOrder = sortingOrder;
        return line;
    }

    private void OnDestroy()
    {
        if (fallback != null) Destroy(fallback);
    }
}
