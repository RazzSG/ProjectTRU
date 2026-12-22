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
    private delegate void AdjustButtonPosition(object button, ref Vector2 position);

    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(RedeGlobalButton).FindMethod("ModifyPosition");

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.EmitLdarg1();
        cursor.EmitLdarg(4);
        cursor.EmitDelegate<AdjustButtonPosition>((object button, ref Vector2 position) =>
        {
            if (button is PoisonWeaponButton || button is RestringBowButton || button is ShineArmorButton)
                position.Y -= 10f;
        });
    };
}
