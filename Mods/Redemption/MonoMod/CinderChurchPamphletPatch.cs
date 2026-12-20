using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Redemption.Items.Lore;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class CinderChurchPamphletPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(CinderChurchPamphlet).FindMethod(nameof(CinderChurchPamphlet.PostDrawTooltipLine));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        TranslationHelper.ModifyIL(il, "Redemption/UI/CinderPamphletUI", "CalamityRuTranslate/Assets/Sprites/Redemption/CinderPamphletUI");
    };
}
