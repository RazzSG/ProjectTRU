using System;
using System.Linq;
using CalamityRuTranslate.Common.Utilities;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class UIBestiaryPatch : ILoadable
{
    public bool IsLoadingEnabled(Mod mod) => TranslationHelper.IsRussianLanguage;

    public void Load(Mod mod)
    {
        On_UIBestiaryEntryInfoPage.ctor += ResizePage;
        On_NPCPortraitInfoElement.ProvideUIElement += ResizePortrait;
        On_NPCStatsReportInfoElement.ProvideUIElement += ResizeStats;
    }

    public void Unload()
    {
        On_UIBestiaryEntryInfoPage.ctor -= ResizePage;
        On_NPCPortraitInfoElement.ProvideUIElement -= ResizePortrait;
        On_NPCStatsReportInfoElement.ProvideUIElement -= ResizeStats;
    }

    private void ResizePage(On_UIBestiaryEntryInfoPage.orig_ctor orig, UIBestiaryEntryInfoPage self)
    {
        orig(self);
        self.Width.Pixels = 370f;
    }

    private UIElement ResizePortrait(On_NPCPortraitInfoElement.orig_ProvideUIElement orig, NPCPortraitInfoElement self, BestiaryUICollectionInfo info)
    {
        UIElement panel = orig(self, info);
        UIBestiaryNPCEntryPortrait portrait = panel?.Children.OfType<UIBestiaryNPCEntryPortrait>().FirstOrDefault();
        UIImage frame = portrait?.Children.OfType<UIImage>().FirstOrDefault(image => GetSpriteName(image) == "Portrait_Front");
        if (frame == null)
            return panel;

        frame.SetImage(LoadSprite("Portrait_Front"));
        portrait.Width = frame.Width;
        portrait.Height = frame.Height;
        panel.Height = frame.Height;
        return panel;
    }

    private UIElement ResizeStats(On_NPCStatsReportInfoElement.orig_ProvideUIElement orig, NPCStatsReportInfoElement self, BestiaryUICollectionInfo info)
    {
        UIElement panel = orig(self, info);
        if (panel == null)
            return null;

        panel.Height.Pixels = (int)self.MonetaryValue > 0 ? 109f : 66f;

        foreach (UIImage image in panel.Children.OfType<UIImage>())
        {
            string name = GetSpriteName(image);
            float? left = name switch
            {
                "Stat_HP" or "Stat_Attack" => 3f,
                "Stat_Defense" or "Stat_Knockback" => 172f,
                "Stat_Platinum" => 3f,
                "Stat_Gold" => 88f,
                "Stat_Silver" => 174f,
                "Stat_Copper" => 259f,
                _ => null
            };

            if (left == null)
                continue;

            image.SetImage(LoadSprite(name));
            image.Left.Pixels = left.Value;
        }

        return panel;
    }

    private string GetSpriteName(UIImage image)
    {
        const string folder = "Images/UI/Bestiary/";
        string path = image.GetMemberValue<Asset<Texture2D>>("_texture")?.Name?.Replace('\\', '/');
        return path != null && path.StartsWith(folder, StringComparison.Ordinal) ? path[folder.Length..] : null;
    }

    private Asset<Texture2D> LoadSprite(string name)
    {
        return ModContent.Request<Texture2D>($"CalamityRuTranslate/Assets/Sprites/Bestiary/{name}", AssetRequestMode.ImmediateLoad);
    }
}