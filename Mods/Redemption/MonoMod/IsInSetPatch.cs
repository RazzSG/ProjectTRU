using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Redemption.Base;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class IsInSetPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(BasePlayer).FindMethod(nameof(BasePlayer.IsInSet), [typeof(Mod), typeof(string), typeof(Item[])]);

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        
        cursor.GotoNext(i => i.MatchLdcI4(0), i => i.MatchStloc(out _), i => i.MatchBr(out _));
        cursor.Remove();
        cursor.EmitLdarg1();
        cursor.EmitLdarg2();
        cursor.EmitDelegate((string setName, Item[] items) => setName == "Dryad" && items.Length == 3 ? 1 : 0);

        cursor.GotoNext(i => i.MatchCallvirt(typeof(Item), "get_Name"), i => i.MatchLdarg(1), i => i.MatchCallvirt(typeof(string), nameof(string.StartsWith)));
        cursor.RemoveRange(3);
        cursor.EmitLdarg1();
        cursor.EmitDelegate(MatchesSet);
    };

    private static bool MatchesSet(Item item, string setName)
    {
        if (item.ModItem == null)
            return ItemID.Search.GetName(item.type).StartsWith(setName);

        if (item.ModItem.Mod != ModInstances.Redemption)
            return item.Name.StartsWith(setName);

        string name = item.ModItem.Name;
        return setName switch
        {
            "Common Guard" => name.StartsWith("CommonGuard"),
            "Iron Realm" => name.StartsWith("PureIron"),
            "Living Wood" => name.StartsWith("LivingWood"),
            "Dragon-Lead" => name.StartsWith("DragonLead"),
            "Springlock" => name.StartsWith("Springtrap"),
            "Tied's" => name.StartsWith("Tieds"),
            "Joe's" => name.StartsWith("Joes"),
            "Devilish" => name.StartsWith("Devilish") || name.StartsWith("ImpTailor"),
            "Shinkite" => name.StartsWith("Shinkite") || name is "CursedShinkiteHead" or "CursedShinkiteBody",
            _ => name.StartsWith(setName)
        };
    }
}
