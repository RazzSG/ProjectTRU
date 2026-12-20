using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Fargowiltas.Content.UI;
using FargowiltasSouls.Content.UI;
using FargowiltasSouls.Content.UI.SoulToggler;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.FargowiltasSouls;

public class FargowiltasSoulsSystem : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return !Main.dedServ && ModInstances.FargowiltasSouls != null && TRuConfig.Instance.FargowiltasSoulsLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void Load()
    {
        Language.GetOrRegister("Mods.FargowiltasSouls.Message.NoDLC1");
        Language.GetOrRegister("Mods.FargowiltasSouls.Message.NoDLC2");

        if (ModInstances.Redemption == null)
            return;

        Language.GetOrRegister("FargowiltasSouls.Conditions.MoROmega4thDefeat", () => "Mods.FargowiltasSouls.Conditions.MoROmega4thDefeat");
        Language.GetOrRegister("FargowiltasSouls.Conditions.MoRNebuleusDefeat", () => "Mods.FargowiltasSouls.Conditions.MoRNebuleusDefeat");
    }

    public override void PostAddRecipes()
    {
        const float backWidth = 540f;
        SoulTogglerUI soulToggler = FargoUIManager.Get<SoulTogglerUI>();
        soulToggler.GetMemberValue<UIElement>("BackPanel").Width.Set(backWidth, 0f);
        soulToggler.GetMemberValue<UIElement>("InnerPanel").Width.Set(backWidth - 12f, 0f);
        soulToggler.GetMemberValue<UIElement>("PresetPanel").Width.Set(backWidth - 20f, 0f);

        UIElement difficultyPanel = FargoUIManager.Get<DifficultySelectionMenu>().BackPanel;
        difficultyPanel.Width.Set(200f, 0f);
        difficultyPanel.Left.Set(-difficultyPanel.Width.Pixels / 2f, 0.5f);
    }
}