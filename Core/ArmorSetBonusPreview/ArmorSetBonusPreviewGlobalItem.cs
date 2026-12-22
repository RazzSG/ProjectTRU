using System.Collections.Generic;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Core.ArmorSetBonusPreview;

public class ArmorSetBonusPreviewGlobalItem : GlobalItem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage;
    }

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        if (!TRuConfig.Instance.ArmorSetBonusPreview || item.wornArmor)
            return;

        string setBonus = ArmorSetBonusPreviewSystem.GetSetBonusForItem(item.type);
        if (string.IsNullOrEmpty(setBonus))
            return;

        List<string> keys = PlayerInput.CurrentProfile.InputModes[InputMode.Keyboard].KeyStatus[TriggerNames.SmartSelect];
        string key = keys.Count > 0 ? keys[0] : null;
        if (key == null || PlayerInput.Triggers.Current.SmartSelect)
        {
            tooltips.Add(new TooltipLine(Mod, "ArmorSetBonusInfo", setBonus)
            {
                OverrideColor = Color.Gray
            });
        }
        else
        {
            string wizardHatTooltip = Language.GetTextValue("CommonItemTooltip.WizardHatDuringAnniversary");
            int index = tooltips.FindLastIndex(line => line.Text == wizardHatTooltip || (line.Mod == "Terraria" && line.Name?.StartsWith("Tooltip") == true));

            TooltipLine hint = new(Mod, "ForMoreInfo", $"Удерживайте {key} без автоматической паузы для предпросмотра бонуса комплекта")
            {
                OverrideColor = Color.Gray
            };

            tooltips.Insert(index == -1 ? tooltips.Count : index + 1, hint);
        }
    }
}