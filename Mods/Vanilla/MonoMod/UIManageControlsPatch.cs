using CalamityRuTranslate.Common.Utilities;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class UIManageControlsPatch : ILoadable
{
    private UIElement _container;
    private (StyleDimension Width, StyleDimension MaxWidth) _originalSize;

    public bool IsLoadingEnabled(Mod mod) => TranslationHelper.IsRussianLanguage && !Main.dedServ;

    public void Load(Mod mod)
    {
        Main.ManageControlsMenu.OnDraw += ExpandMenu;
    }

    public void Unload()
    {
        Main.ManageControlsMenu.OnDraw -= ExpandMenu;
        if (_container != null)
            (_container.Width, _container.MaxWidth) = _originalSize;
    }

    private void ExpandMenu(UIElement menu)
    {
        menu.OnDraw -= ExpandMenu;
        _container = menu.GetMemberValue<UIElement>("_outerContainer");
        if (_container == null)
            return;

        _originalSize = (_container.Width, _container.MaxWidth);
        _container.Width = _container.MaxWidth = StyleDimension.FromPixels(800f);
        _container.Recalculate();
    }
}