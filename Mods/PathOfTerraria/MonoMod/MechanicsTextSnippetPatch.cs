using System;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Microsoft.Xna.Framework;
using Terraria.UI.Chat;

namespace CalamityRuTranslate.Mods.PathOfTerraria.MonoMod;

public class ParsePatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.PathOfTerraria != null && TRuConfig.Instance.PathOfTerrariaLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => ModInstances.PathOfTerraria.Code.GetType("PathOfTerraria.Common.NPCs.Dialogue.MechanicsTagHandler").FindMethod("Parse");

    public override Delegate Delegate => Translation;

    private TextSnippet Translation(Func<object, string, Color, string, TextSnippet> orig, object self, string text, Color baseColor, string options)
    {
        int separator = text.IndexOf("::", StringComparison.Ordinal);
        if (separator < 0)
            return orig(self, text, baseColor, options);

        TextSnippet snippet = orig(self, text[..separator], baseColor, options);
        if (snippet != null)
            snippet.Text = text[(separator + 2)..];

        return snippet;
    }
}

public class TagPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.PathOfTerraria != null && TRuConfig.Instance.PathOfTerrariaLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => ModInstances.PathOfTerraria.Code.GetType("PathOfTerraria.Common.NPCs.Dialogue.MechanicsTagHandler+MechanicsTextSnippet").FindMethod("get_Tag");

    public override Delegate Delegate => Translation;

    private string Translation(Func<TextSnippet, string> orig, TextSnippet self)
    {
        return string.IsNullOrEmpty(self.Text) ? orig(self) : self.Text;
    }
}