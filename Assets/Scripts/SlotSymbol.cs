using UnityEngine;

// Represents one possible slot symbol and its payout value.
// This keeps symbol data separate from reel/spin logic.
[System.Serializable]
public class SlotSymbol
{
    public string symbolName;
    public Sprite symbolSprite;
    public int payout;
}