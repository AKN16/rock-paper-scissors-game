using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

// Chọn kéo búa bao bằng cách vẽ: ○ = Búa, ▭ = Bao, V = Kéo
[RequireComponent(typeof(DrawBoard))]
public class DrawRpsInput : MonoBehaviour, IRpsInput
{
    [SerializeField] private bool startOnPlay; // bật để thử riêng phần vẽ, chưa cần GameFlow

    public event Action<RpsMove> MoveChosen;
    public event Action Unrecognized; // vẽ không ra hình nào: UI có thể hiện "vẽ lại đi"

    private DrawBoard board;

    private void Awake()
    {
        board = GetComponent<DrawBoard>();
        board.Completed += OnCompleted;
    }

    private void Start()
    {
        if (startOnPlay) Begin();
    }

    private void OnDestroy()
    {
        if (board != null) board.Completed -= OnCompleted;
    }

    public void Begin() => board.Open();

    public void Cancel() => board.Close();

    private void OnCompleted(IReadOnlyList<DrawPoint> points)
    {
        ShapeResult result = ShapeRecognizer.Recognize(points);
        Debug.Log($"[Draw] {result.Move}, distance = {result.Distance:F2}"); // để chỉnh MaxDistance

        if (result.Move == RpsMove.None)
        {
            Unrecognized?.Invoke(); // bảng vẽ vẫn mở, vẽ lại được ngay
            return;
        }

        board.Close();
        MoveChosen?.Invoke(result.Move);
        if (startOnPlay) Begin(); // chế độ thử: vẽ liên tục
    }
}
