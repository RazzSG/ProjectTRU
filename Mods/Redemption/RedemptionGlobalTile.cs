using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Redemption.Tiles.Furniture.Shade;
using Redemption.Tiles.Furniture.SlayerShip;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption;

public class RedemptionGlobalTile : GlobalTile
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void MouseOver(int i, int j, int type)
    {
        if (TileLoader.GetTile(type) is not (SpaceBeaconTile or SpectralLanternTile))
            return;

        Player player = Main.LocalPlayer;
        player.cursorItemIconText = player.cursorItemIconText switch
        {
            "Disable Beacon" => "Выключить маяк",
            "Enable Beacon" => "Включить маяк",
            "Requires [i:Redemption/SpectralOil]x2" => "Требуется [i:Redemption/SpectralOil] ×2",
            _ => player.cursorItemIconText
        };
    }
}
