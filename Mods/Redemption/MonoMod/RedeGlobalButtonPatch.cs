using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Redemption.NPCs.Friendly.TownNPCs;
using Redemption.UI.Dialect;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class RedeGlobalButtonPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(RedeGlobalButton).FindMethod(nameof(RedeGlobalButton.ModifyPosition));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.EmitLdarg1();
        cursor.EmitLdarg(4);
        cursor.EmitDelegate((object button, ref Vector2 position) =>
        {
            if (button is PoisonWeaponButton or RestringBowButton or ShineArmorButton)
                position.Y -= 10f;
        });
    };
}
