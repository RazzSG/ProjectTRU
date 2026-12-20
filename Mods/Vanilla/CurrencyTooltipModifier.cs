using System.Collections.Generic;
using System.Text.RegularExpressions;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Vanilla;

public class CurrencyTooltipModifier : GlobalItem
{
    private static readonly Regex CurrencyRegex = new(@"([0-9]+)\s*(\p{L}+\.)", RegexOptions.Compiled);

    public override bool IsLoadingEnabled(Mod mod) => TranslationHelper.IsRussianLanguage && TRuConfig.Instance.VanillaLocalization;

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        ItemHelper.TranslateTooltip(tooltips, static line => line.Name == "Price", tooltip =>
        {
            int lastValue = 0;
            string price = CurrencyRegex.Replace(tooltip.Text, match =>
            {
                string key = match.Groups[2].Value.ToLowerInvariant() switch
                {
                    "платин." => "Currency.Platinum",
                    "зол." => "Currency.Gold",
                    "сереб." => "Currency.Silver",
                    "медн." => "Currency.Copper",
                    _ => null
                };

                if (key == null || !int.TryParse(match.Groups[1].ValueSpan, out int value))
                    return match.Value;

                lastValue = value;
                return Language.GetTextValue(key, value).TrimEnd();
            });

            if (lastValue > 0)
                tooltip.Text = price.TrimEnd() + LocalizedText.ApplyPluralization(" {^0:монета;монеты;монет}", lastValue);
        });
    }
}