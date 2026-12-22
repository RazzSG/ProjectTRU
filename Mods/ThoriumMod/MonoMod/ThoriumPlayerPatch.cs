using System;
using System.Collections.Generic;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Microsoft.Xna.Framework;
using ReLogic.OS;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityRuTranslate.Mods.ThoriumMod.MonoMod;

public class ThoriumPlayerPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.Thorium != null && TRuConfig.Instance.ThoriumModLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(ThoriumPlayer).FindMethod(nameof(ThoriumPlayer.AddCoinTooltip));

    public override Delegate Delegate => Translation;

    private void Translation(Action<ThoriumPlayer, List<TooltipLine>, int, Color, bool> _, ThoriumPlayer self, List<TooltipLine> list, int amount, Color color = default, bool noCopper = false)
    {
        int index = list.FindLastIndex(line => line.Mod.Equals("Terraria") && line.Name.StartsWith("Tooltip"));
        if (index == -1)
            return;

        if (noCopper)
            amount -= amount % Item.silver;

        string text = amount > 0 ? Main.ValueToCoins(amount) : "0 монет";

        if (!Platform.IsOSX)
        {
            if (color == default)
            {
                color = amount >= Item.platinum ? Colors.CoinPlatinum :
                    amount >= Item.gold ? Colors.CoinGold :
                    amount >= Item.silver ? Colors.CoinSilver :
                    Colors.CoinCopper;
            }

            string hex = Colors.AlphaDarken(color).Hex3();
            text = $"[c/{hex}:{text}]";
        }

        list.Insert(++index, new TooltipLine(self.Mod, "MoneyAmount", $"Дополнительно монет получено: {text}"));
    }
}