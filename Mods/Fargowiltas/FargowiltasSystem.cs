using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Fargowiltas.Content.UI;
using Fargowiltas.Content.UI.StatSheet;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Fargowiltas;

public class FargowiltasSystem : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return !Main.dedServ && ModInstances.Fargowiltas != null && TRuConfig.Instance.FargowiltasLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void PostAddRecipes()
    {
        StatSheetUI statSheetUI = FargoUIManager.Get<StatSheetUI>();
        statSheetUI.BackWidth = 780;
        statSheetUI.BackPanel.Width.Set(statSheetUI.BackWidth, 0f);
        statSheetUI.InnerPanel.Width.Set(statSheetUI.BackWidth - 12f, 0f);
    }
}