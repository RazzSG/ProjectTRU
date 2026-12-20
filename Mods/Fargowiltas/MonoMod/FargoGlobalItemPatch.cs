using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Fargowiltas.Content.Items;
using MonoMod.Cil;
using Terraria;
using Terraria.ID;

namespace CalamityRuTranslate.Mods.Fargowiltas.MonoMod;

public class FargoGlobalItemPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Fargowiltas != null && TRuConfig.Instance.FargowiltasLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(FargoGlobalItem).FindMethod(nameof(FargoGlobalItem.ModifyTooltips));

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new ILCursor(il);
        cursor.GotoNext(MoveType.After, i => i.MatchLdstr("Skeleton Merchant"));
        cursor.EmitDelegate((string _) => Lang.GetNPCNameValue(NPCID.SkeletonMerchant));
    };
}