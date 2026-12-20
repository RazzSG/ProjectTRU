using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Mono.Cecil;
using MonoMod.Cil;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class AvailableDialogueStylesPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => ModLoader.GetMod("BetterDialogue").Code.GetType("BetterDialogue.UI.Config.AvailableDialogueStyles").FindMethod("Draw");

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        int style = -1, name = -1;
        cursor.GotoNext(MoveType.After, i => i.MatchLdloc(out style), i => i.MatchCallvirt("BetterDialogue.UI.DialogueStyle", "get_DisplayName"), i => i.MatchStloc(out name));

        for (int j = 0; j < 2; j++)
        {
            cursor.GotoNext(MoveType.After, i => i.MatchLdsfld(typeof(FontAssets), nameof(FontAssets.MouseText)), i => i.MatchCallvirt(out MethodReference getter) && getter.Name == "get_Value", i => i.MatchLdloc(name));
            cursor.EmitLdloc(style);
            cursor.EmitDelegate(Translate);
        }
    };

    private static string Translate(string name, ModType style)
    {
        if (style.Mod != ModInstances.Redemption)
            return name;

        return name switch
        {
            "Epidotra" => "Эпидотра",
            "Kingdom" => "Королевство",
            "Cavern" => "Пещера",
            "Demon" => "Демон",
            "Liden" => "Лидэн",
            "Omega" => "Омега",
            "Nebuleus" => "Небулеус",
            "Black" => "Чёрный",
            _ => name
        };
    }
}
