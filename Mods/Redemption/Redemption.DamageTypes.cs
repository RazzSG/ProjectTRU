using System.Collections.Generic;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Microsoft.Xna.Framework;
using Redemption.DamageClasses;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption;

public partial class RedemptionGlobalItem
{
    private void ModifyDamageTypes(Item item, List<TooltipLine> tooltips)
    {
        if (TRuConfig.Instance.ColoredDamageTypes && item.CountsAsClass<RitualistClass>())
            ItemHelper.TranslateTooltip(tooltips, x => x.Mod == "Terraria" && x.Name == "Damage", line => line.OverrideColor = new Color(251, 170, 7));
    }
}