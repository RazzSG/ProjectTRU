using System;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Terraria;
using Terraria.Localization;

namespace CalamityRuTranslate.Mods.PathOfTerraria.MonoMod;

public class PlayerStatInnerPanelPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.PathOfTerraria != null && TRuConfig.Instance.PathOfTerrariaLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodBase ModifiedMethod => ModInstances.PathOfTerraria.Code.GetType("PathOfTerraria.Common.UI.PlayerStats.PlayerStatInnerPanel+PlayerStatUI").FindConstructor(typeof(LocalizedText), typeof(Func<Player, string>), typeof(float), typeof(bool), typeof(bool), typeof(LocalizedText), typeof(bool));
    
    public override Delegate Delegate => Translation;

    private void Translation(Action<object, LocalizedText, Func<Player, string>, float, bool, bool, LocalizedText, bool> orig, object self, LocalizedText text, Func<Player, string> getValue, float scale, bool big, bool noColon, LocalizedText hover, bool isHeader)
    {
        if (scale == 1f)
            scale = 0.85f;

        if (text?.Key == "Mods.PathOfTerraria.UI.StatUI.BlockCooldown" && getValue != null)
        {
            Func<Player, string> originalValue = getValue;
            getValue = player => LocalizeSeconds(originalValue(player));
        }

        orig(self, text, getValue, scale, big, noColon, hover, isHeader);
    }

    private static string LocalizeSeconds(string value)
    {
        if (value is not { Length: >= 2 } || value[^1] != 's' || !char.IsAsciiDigit(value[^2]))
            return value;

        return string.Concat(value.AsSpan(0, value.Length - 1), " сек");
    }
}