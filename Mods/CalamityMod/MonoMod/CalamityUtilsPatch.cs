using System;
using System.Reflection;
using CalamityMod;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace CalamityRuTranslate.Mods.CalamityMod.MonoMod;

public class GenerateRandomAlphanumericStringPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Calamity != null && TRuConfig.Instance.CalamityModLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(CalamityUtils).FindMethod(nameof(CalamityUtils.GenerateRandomAlphanumericString));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.GotoNext(i => i.MatchLdsfld(typeof(CalamityUtils), "AlphanumericCharacters"));
        cursor.Remove();
        cursor.Emit(OpCodes.Ldstr, "абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ0123456789");
    };
}

public abstract class WingSpeedPatch : OnPatcher
{
    private const float KilometersPerMile = 1.60934f;

    public override bool AutoLoad => ModInstances.Calamity != null && TRuConfig.Instance.CalamityModLocalization && TranslationHelper.IsRussianLanguage;

    public override Delegate Delegate { get; } = (Func<float, string> orig, float velocity) => orig(velocity * KilometersPerMile);
}

public class ToMphPatch : WingSpeedPatch
{
    public override MethodInfo ModifiedMethod => typeof(CalamityUtils).FindMethod(nameof(CalamityUtils.ToMph));
}

public class ToMphpsPatch : WingSpeedPatch
{
    public override MethodInfo ModifiedMethod => typeof(CalamityUtils).FindMethod(nameof(CalamityUtils.ToMphps));
}