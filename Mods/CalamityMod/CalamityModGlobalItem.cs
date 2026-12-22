using System.Collections.Generic;
using CalamityMod.Items.Accessories;
using CalamityMod.Items.Armor.GemTech;
using CalamityMod.Items.SummonItems;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.CalamityMod;

public partial class CalamityModGlobalItem : GlobalItem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Calamity != null && TRuConfig.Instance.CalamityModLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        if (TRuConfig.Instance.ColoredDamageTypes)
            ModifyDamageTypes(item, tooltips);

        if (item.ModItem is SandstormsCore)
        {
            tooltips.ReplaceText("Пустыня", "пустыне");
            tooltips.ReplaceText("Астральная пустыня", "астральной пустыне");
        }

        if (item.ModItem is ScionsCurio)
            tooltips.ReplaceText(" DPS", " ед. урона в секунду");

        if (item.ModItem is GemTechHeadgear or GemTechBodyArmor or GemTechSchynbaulds)
        {
            int donorIndex = tooltips.FindIndex(line => line.Name == "CalamityMod:DonorItem");
            int lastSetBonusIndex = tooltips.FindLastIndex(line => line.Name.Contains("SetBonus") || line.Name == "CalamityMod:HoldShiftExtensionIndicator");

            if (donorIndex >= 0 && donorIndex < lastSetBonusIndex)
            {
                TooltipLine donorLine = tooltips[donorIndex];
                tooltips.RemoveAt(donorIndex);
                tooltips.Insert(lastSetBonusIndex, donorLine);
            }
        }

        if (item.DamageType == DamageClass.Summon || item.DamageType == DamageClass.SummonMeleeSpeed)
        {
            TooltipLine knockback = tooltips.Find(line => line.Mod == "Terraria" && line.Name == "Knockback");
            List<TooltipLine> tags = tooltips.FindAll(line => line.Name is "CalamityMod:FlatSummonTag" or "CalamityMod:MultiplicativeSummonTag" or "CalamityMod:CritSummonTag");

            if (knockback != null && tags.Count > 0)
            {
                foreach (TooltipLine tag in tags)
                    tooltips.Remove(tag);

                tooltips.InsertRange(tooltips.IndexOf(knockback) + 1, tags);
            }
        }
    }
}
