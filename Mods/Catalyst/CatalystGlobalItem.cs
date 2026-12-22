using System.Collections.Generic;
using CalamityMod;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CatalystMod;
using CatalystMod.Items.Armor.Intergelactic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Catalyst;

public class CatalystGlobalItem : GlobalItem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage && ModInstances.Catalyst != null && TRuConfig.Instance.CatalystLocalization;
    }

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        ItemHelper.TranslateTooltip(tooltips, "SetBonus", line =>
        {
            if (line.Mod == "Terraria" && Main.LocalPlayer.armor[1].ModItem is IntergelacticBreastplate)
            {
                string unboundKey = Language.GetTextValue("Mods.CatalystMod.Common.UnboundKey");
                string hotkey = CatalystPlayer.AsteroidVisToggleKey.TooltipHotkeyString();

                line.Text = line.Text.Replace(unboundKey, hotkey);
            }
        });
    }
}