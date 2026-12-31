using System;
using System.Collections.Generic;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityRuTranslate.Core.ModCompatibilities;

[Autoload(Side = ModSide.Client)]
public class ModCompatibilityChecker : ModSystem
{
    private UserInterface _warningUI;

    private readonly ModCompatibilityInfo[] _modCompatibilityInfo =
    [
        new("CalamityMod", new Version(2, 2, 4), TRuConfig.Instance.CalamityModLocalization),
        new("CatalystMod", new Version(1, 1, 8), TRuConfig.Instance.CatalystLocalization),
        new("Fargowiltas", new Version(3, 4, 0, 10), TRuConfig.Instance.FargowiltasLocalization),
        new("FargowiltasSouls", new Version(2, 0, 0, 19), TRuConfig.Instance.FargowiltasSoulsLocalization),
        new("InfernumMode", new Version(2, 0, 1, 35), TRuConfig.Instance.InfernumModeLocalization),
        new("NoxusBoss", new Version(1, 2, 31), TRuConfig.Instance.NoxusBossLocalization),
        new("Redemption", new Version(0, 8, 0, 5100), TRuConfig.Instance.RedemptionLocalization),
        new("StarsAbove", new Version(2, 2, 0, 1), TRuConfig.Instance.StarsAboveLocalization),
        new("ThoriumMod", new Version(1, 7, 3, 0), TRuConfig.Instance.ThoriumModLocalization),
        new("PathOfTerraria", new Version(0, 3, 12), TRuConfig.Instance.PathOfTerrariaLocalization)
    ];

    public override bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage;
    }

    public override void OnWorldLoad()
    {
        foreach (ModCompatibilityInfo info in _modCompatibilityInfo)
        {
            if (!info.ModLocalization || !ModLoader.TryGetMod(info.InternalName, out Mod mod))
                continue;

            if (mod.Version >= info.ExpectedVersion)
                continue;

            _warningUI = new UserInterface();
            _warningUI.SetState(new ModCompatibilityUI(_warningUI, mod.DisplayNameClean, info.ExpectedVersion));
            break;
        }
    }

    public override void OnWorldUnload()
    {
        _warningUI?.SetState(null);
        _warningUI = null;
    }

    public override void UpdateUI(GameTime gameTime)
    {
        _warningUI?.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (_warningUI?.CurrentState == null)
            return;

        int mouseTextIndex = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (mouseTextIndex == -1)
            return;

        layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer("Project tRU: ModCompatibilityUI", () =>
        {
            _warningUI.Draw(Main.spriteBatch, Main._drawInterfaceGameTime);
            return true;
        }, InterfaceScaleType.UI));
    }
}