using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Redemption.NPCs.Friendly.TownNPCs;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class FallenPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;
    
    public override MethodInfo ModifiedMethod => typeof(Fallen).FindMethod(nameof(Fallen.GetChat));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        TranslationHelper.ModifyIL(il, "Tenvon", "Тенвон");
        TranslationHelper.ModifyIL(il, "Happins", "Хэппинс");
    };
}

public class FallenPortraitPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(Fallen).FindMethod(nameof(Fallen.HasPortrait));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        TranslationHelper.ModifyIL(il, "Tenvon", "Тенвон");
        TranslationHelper.ModifyIL(il, "Happins", "Хэппинс");
    };
}
