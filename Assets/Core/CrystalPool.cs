using System;

public class CrystalPool
{
    public const int StartAmount = 3;
    public const int MaxAmount = 8;
    public const int RegenInterval = 5; // cứ 5 lượt
    public const int RegenAmount = 2;   // hồi 2 tinh thể

    public int Current { get; private set; }
    private int turnCounter;

    public CrystalPool(int startAmount = StartAmount)
    {
        Current = Math.Clamp(startAmount, 0, MaxAmount);
    }

    public bool CanAfford(int cost)
    {
        return cost >= 0 && Current >= cost;
    }

    // Trả về false và không trừ gì nếu không đủ
    public bool TrySpend(int cost)
    {
        if (!CanAfford(cost)) return false;
        Current -= cost;
        return true;
    }

    // Cộng và cắt ở MaxAmount
    public void Gain(int amount)
    {
        if (amount <= 0) return;
        Current = Math.Min(Current + amount, MaxAmount);
    }

    // Gọi 1 lần mỗi khi "một lượt" trôi qua. Đủ RegenInterval thì hồi RegenAmount
    public void AdvanceTurn()
    {
        turnCounter++;
        if (turnCounter % RegenInterval == 0)
            Gain(RegenAmount);
    }
}