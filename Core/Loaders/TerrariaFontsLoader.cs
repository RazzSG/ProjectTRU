using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Core.Loaders;

[Autoload(Side = ModSide.Client)]
public class TerrariaFontsLoader : ModSystem
{
    private Asset<DynamicSpriteFont> _itemStackBackup;
    private Asset<DynamicSpriteFont> _mouseTextBackup;
    private Asset<DynamicSpriteFont> _deathTextBackup;
    private Asset<DynamicSpriteFont>[] _combatTextBackup;

    public override bool IsLoadingEnabled(Mod mod)
    {
        return TRuConfig.Instance.NewRussianTerrariaFont && TranslationHelper.IsRussianLanguage;
    }

    public override void Load()
    {
        Asset<DynamicSpriteFont> itemStack = LoadFont("Item_Stack");
        Asset<DynamicSpriteFont> mouseText = LoadFont("Mouse_Text");
        Asset<DynamicSpriteFont> deathText = LoadFont("Death_Text");
        Asset<DynamicSpriteFont>[] combatText = [LoadFont("Combat_Text"), LoadFont("Combat_Crit")];

        _itemStackBackup = FontAssets.ItemStack;
        _mouseTextBackup = FontAssets.MouseText;
        _deathTextBackup = FontAssets.DeathText;
        _combatTextBackup = FontAssets.CombatText;

        FontAssets.ItemStack = itemStack;
        FontAssets.MouseText = mouseText;
        FontAssets.DeathText = deathText;
        FontAssets.CombatText = combatText;
    }

    private Asset<DynamicSpriteFont> LoadFont(string name)
    {
        return Mod.Assets.Request<DynamicSpriteFont>($"Assets/Fonts/{name}", AssetRequestMode.ImmediateLoad);
    }

    public override void Unload()
    {
        if (_combatTextBackup == null)
            return;

        if (Program.IsMainThread)
            RestoreFonts();
        else
            Main.RunOnMainThread(RestoreFonts).GetAwaiter().GetResult();
    }

    private void RestoreFonts()
    {
        FontAssets.ItemStack = _itemStackBackup;
        FontAssets.MouseText = _mouseTextBackup;
        FontAssets.DeathText = _deathTextBackup;
        FontAssets.CombatText = _combatTextBackup;

        _itemStackBackup = null;
        _mouseTextBackup = null;
        _deathTextBackup = null;
        _combatTextBackup = null;
    }
}