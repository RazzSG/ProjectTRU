using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Microsoft.Xna.Framework;
using MonoMod.Cil;

namespace CalamityRuTranslate.Mods.Fargowiltas.MonoMod;

public class LumberjackInfoPanelPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Fargowiltas != null && TRuConfig.Instance.FargowiltasLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => ModInstances.Fargowiltas.Code.GetType("Fargowiltas.Content.UI.LumberjackUI.LumberjackInfoPanel").FindMethod("RebuildPanels");

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        MethodInfo concat = typeof(string).FindMethod(nameof(string.Concat), [typeof(string), typeof(string), typeof(string)]);

        cursor.GotoNext(MoveType.After, i => i.MatchLdstr("Mods.Fargowiltas.UI.LumberJack.Biome"));
        cursor.GotoNext(i => i.MatchCall(concat));
        cursor.Remove();
        cursor.EmitDelegate((string name, string separator, string biome) => name);

        TranslationHelper.ModifyIL(il, "None", "Ничего");
        TranslationHelper.ModifyIL(il, 1f, 0.9f, 3);
    };
}

public class LumberJackBottomPanelPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Fargowiltas != null && TRuConfig.Instance.FargowiltasLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => ModInstances.Fargowiltas.Code.GetType("Fargowiltas.Content.UI.LumberjackUI.LumberJackBottomPanel").FindMethod("DrawSelf");

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.After, i => i.MatchLdstr("Mods.Fargowiltas.UI.LumberJack.Cost"));
        cursor.GotoNext(MoveType.After, i => i.MatchLdfld<Vector2>(nameof(Vector2.X)));
        cursor.EmitDelegate((float x) => x - 60f);
    };
}
