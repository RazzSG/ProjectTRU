using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Redemption.UI;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class PassivePanelUIPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(PassivePanelUI).FindMethod(nameof(PassivePanelUI.AddPassive));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        TranslationHelper.ModifyIL(il, "\n[[c/FF4C4C:Disabled]]", "\n[[c/FF4C4C:Отключено]]");
        TranslationHelper.ModifyIL(il, "\n[[c/4CFF61:Enabled]]", "\n[[c/4CFF61:Включено]]");
    };
}
