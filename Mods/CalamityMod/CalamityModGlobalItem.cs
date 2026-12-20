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
            TooltipLine donorLine = tooltips.Find(x => x.Name == "CalamityMod:DonorItem");
            if (donorLine != null)
            {
                tooltips.Remove(donorLine);
                int lastSetBonusIndex = tooltips.FindLastIndex(x => x.Name.Contains("SetBonus") || x.Name == "CalamityMod:HoldShiftExtensionIndicator");
                tooltips.Insert(lastSetBonusIndex == -1 ? tooltips.Count : lastSetBonusIndex + 1, donorLine);
            }
        }

        if (item.DamageType == DamageClass.Summon || item.DamageType == DamageClass.SummonMeleeSpeed)
        {
            TooltipLine previousLine = tooltips.Find(x => x.Mod == "Terraria" && x.Name == "Knockback");
            if (previousLine != null)
            {
                TooltipLine[] tags =
                [
                    tooltips.Find(x => x.Name == "CalamityMod:FlatSummonTag"),
                    tooltips.Find(x => x.Name == "CalamityMod:MultiplicativeSummonTag"),
                    tooltips.Find(x => x.Name == "CalamityMod:CritSummonTag")
                ];

                foreach (TooltipLine tag in tags)
                {
                    if (tag == null)
                        continue;

                    tooltips.Remove(tag);
                    tooltips.Insert(tooltips.IndexOf(previousLine) + 1, tag);
                    previousLine = tag;
                }
            }
        }
    }
}
