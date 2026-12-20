using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class RedemptionMenuPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(MenuLoader).FindMethod("UpdateAndDrawModMenuInner");

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.After, i => i.MatchCallvirt(typeof(ModMenu), "get_DisplayName"));
        cursor.EmitDelegate((string name) => MenuLoader.CurrentMenu.Mod != ModInstances.Redemption ? name : name switch
        {
            "Ruined Kingdom" => Language.GetTextValue("Mods.Redemption.Biomes.RuinedKingdomBiome.DisplayName"),
            "Deep Space" => Language.GetTextValue("Mods.Redemption.Subworlds.SpaceSub.DisplayName"),
            "Epidotra Map (subject to change)" => "Карта Эпидотры (может измениться)",
            "Sliced Mountains" => "Расколотые горы",
            _ => name
        });
    };
}
