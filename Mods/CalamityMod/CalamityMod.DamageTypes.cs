using System.Collections.Generic;
using CalamityMod;
using CalamityRuTranslate.Common.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.CalamityMod;

public partial class CalamityModGlobalItem
{
    private static void ModifyDamageTypes(Item item, List<TooltipLine> tooltips)
    {
        ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Terraria" && x.Name == "Damage", tooltip =>
        {
            if (item.CountsAsClass<RogueDamageClass>())
                tooltip.OverrideColor = new Color(255, 184, 108);

            if (item.CountsAsClass<TrueMeleeDamageClass>() || item.CountsAsClass<TrueMeleeNoSpeedDamageClass>())
                tooltip.OverrideColor = new Color(255, 85, 85);

            if (item.CountsAsClass<MeleeRangedHybridDamageClass>() && tooltip.Text.Split('/') is [string melee, string ranged])
                tooltip.Text = $"[c/FF5555:{melee}]/[c/50FA7B:{ranged}]";
        });
    }
}