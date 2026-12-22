using System;

namespace CalamityRuTranslate.Core.ArmorSetBonusPreview;

public sealed class ArmorSetBonusData(int itemID, Func<string> setBonusText)
{
    public int ItemID { get; } = itemID;

    public string GetSetBonusText() => setBonusText();
}