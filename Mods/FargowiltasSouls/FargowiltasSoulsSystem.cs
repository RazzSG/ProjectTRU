using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.UI;
using FargowiltasSouls.Content.UI.SoulToggler;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.FargowiltasSouls;

public class FargowiltasSoulsSystem : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return !Main.dedServ && ModInstances.FargowiltasSouls != null && TRuConfig.Instance.FargowiltasSoulsLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void PostAddRecipes()
    {
        const float backWidth = 540f;
        SoulTogglerUI soulToggler = FargoUIManager.Get<SoulTogglerUI>();
        soulToggler.GetMemberValue<UIElement>("BackPanel").Width.Set(backWidth, 0f);
        soulToggler.GetMemberValue<UIElement>("InnerPanel").Width.Set(backWidth - 12f, 0f);
        soulToggler.GetMemberValue<UIElement>("PresetPanel").Width.Set(backWidth - 20f, 0f);
        FargoUIManager.Get<DifficultySelectionMenu>().BackPanel.Width.Set(200f, 0f);
    }
}