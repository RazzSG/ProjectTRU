using System;
using System.Collections.Generic;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Common.Utilities;

public static class ItemHelper
{
    public static void TranslateTooltip(List<TooltipLine> tooltips, string lineName, Action<TooltipLine> action)
    {
        TranslateTooltip(tooltips, line => line.Name == lineName, action);
    }

    public static void TranslateTooltip(List<TooltipLine> tooltips, Func<TooltipLine, bool> predicate, Action<TooltipLine> action)
    {
        foreach (TooltipLine line in tooltips)
            if (line != null && predicate(line))
                action(line);
    }

    public static void ReplaceText(this List<TooltipLine> tooltips, string oldValue, string newValue)
    {
        TooltipLine line = tooltips.Find(x => x?.Text?.Contains(oldValue) == true);
        if (line != null)
            line.Text = line.Text.Replace(oldValue, newValue);
    }
}