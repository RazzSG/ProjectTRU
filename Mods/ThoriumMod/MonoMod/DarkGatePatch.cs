using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using ThoriumMod.Items.Donate;

namespace CalamityRuTranslate.Mods.ThoriumMod.MonoMod;

public class DarkGatePatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Thorium != null && TRuConfig.Instance.ThoriumModLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(DarkGate).FindMethod(nameof(DarkGate.DoTeleport));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        TranslationHelper.ModifyIL(il, "\n", "\nВрата игрока ");
        TranslationHelper.ModifyIL(il, "'s Gateway", "");
    };
}