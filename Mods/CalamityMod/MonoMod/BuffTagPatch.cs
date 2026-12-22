using System.Reflection;
using CalamityMod.ChatTags;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Terraria;
using Terraria.UI.Chat;

namespace CalamityRuTranslate.Mods.CalamityMod.MonoMod;

public abstract class BuffTagPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Calamity != null && TRuConfig.Instance.CalamityModLocalization && TranslationHelper.IsRussianLanguage;

    public override ILContext.Manipulator PatchMethod => FormatBuffName;

    private void FormatBuffName(ILContext il)
    {
        int occurrence = ModifiedMethod.Name == nameof(TextSnippet.UniqueDraw) ? 2 : 1;
        TranslationHelper.ModifyIL(il, 26f, 22f, occurrence);

        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.After, i => i.MatchCall(typeof(Lang), nameof(Lang.GetBuffName)));
        cursor.EmitDelegate((string name) => $"«{name}»");
    }
}

public class EnemyBuffDrawPatch : BuffTagPatch
{
    public override MethodInfo ModifiedMethod => typeof(BuffTagEnemyEffectHandler.Snippet).FindMethod(nameof(TextSnippet.UniqueDraw));
}

public class EnemyBuffLengthPatch : BuffTagPatch
{
    public override MethodInfo ModifiedMethod => typeof(BuffTagEnemyEffectHandler.Snippet).FindMethod(nameof(TextSnippet.GetStringLength));
}

public class PlayerBuffDrawPatch : BuffTagPatch
{
    public override MethodInfo ModifiedMethod => typeof(BuffTagPlayerEffectHandler.Snippet).FindMethod(nameof(TextSnippet.UniqueDraw));
}

public class PlayerBuffLengthPatch : BuffTagPatch
{
    public override MethodInfo ModifiedMethod => typeof(BuffTagPlayerEffectHandler.Snippet).FindMethod(nameof(TextSnippet.GetStringLength));
}
