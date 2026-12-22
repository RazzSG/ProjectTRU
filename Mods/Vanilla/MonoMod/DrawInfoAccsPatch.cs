using System.Reflection;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Terraria;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class DrawInfoAccsPatch : ILPatcher
{
    public override bool AutoLoad => TranslationHelper.IsRussianLanguage && TRuConfig.Instance.VanillaLocalization;

    public override MethodInfo ModifiedMethod => typeof(Main).FindMethod("DrawInfoAccs");

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        // 12-часовой формат в 24-часовой
        TranslationHelper.ModifyIL(il, 12, 24);
        TranslationHelper.ModifyIL(il, 12, 0, 3);
        // мили в километры
        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.After, i => i.MatchLdstr("GameUI.Speed"), i => i.MatchLdloc(out _));
        cursor.EmitLdcR4(1.60934f);
        cursor.EmitMul();
    };
}