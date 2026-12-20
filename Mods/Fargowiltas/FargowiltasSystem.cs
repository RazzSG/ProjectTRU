using System;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Fargowiltas.Content.UI;
using Fargowiltas.Content.UI.StatSheet;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Fargowiltas;

public class FargowiltasSystem : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return !Main.dedServ && ModInstances.Fargowiltas != null && TRuConfig.Instance.FargowiltasLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void SetStaticDefaults()
    {
        FargoUIManager.Get<StatSheetUI>().BackWidth = 780;

        Stat immunity = StatRegistry.FindStat("Fargowiltas", "KnockbackImmunity");
        immunity.Value = () => Language.GetTextValue(Main.LocalPlayer.noKnockback ? "LegacyMenu.104" : "LegacyMenu.105");
        immunity.TextFunction = () => Language.GetTextValue("Mods.Fargowiltas.UI.StatSheet.KnockbackImmunity");

        const double kilometersPerMile = 1.609344;

        Stat maxSpeed = StatRegistry.FindStat("Fargowiltas", "MaxSpeed");
        Func<object> maxSpeedMph = maxSpeed.Value;
        maxSpeed.Value = () => Math.Round(Convert.ToDouble(maxSpeedMph()) * kilometersPerMile);
        maxSpeed.TextFunction = () => Language.GetTextValue("Mods.Fargowiltas.UI.StatSheet.MaxSpeed");

        Stat wingMaxSpeed = StatRegistry.FindStat("Fargowiltas", "WingMaxSpeed");
        Func<object> wingMaxSpeedMph = wingMaxSpeed.Value;
        wingMaxSpeed.Value = () => Math.Round(Convert.ToDouble(wingMaxSpeedMph()) * kilometersPerMile);
        wingMaxSpeed.TextFunction = () => Language.GetTextValue("Mods.Fargowiltas.UI.StatSheet.WingMaxSpeed");
    }
}