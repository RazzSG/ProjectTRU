using System;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Redemption.NPCs.Templar;
using Terraria;
using Terraria.Localization;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class TemplarNamePatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(NPC).FindProperty(nameof(NPC.GivenOrTypeName)).GetMethod;

    public override Delegate Delegate => Translation;

    private static string Translation(Func<NPC, string> orig, NPC npc)
    {
        string text = orig(npc);
        if (npc.ModNPC is not (AnglonTemplar_DHN or TemplarSmith))
            return text;

        string name = npc.GivenName switch
        {
            "Bobert" => Language.GetTextValue("Mods.Redemption.NPCs.AnglonTemplar_Bobert_BestiaryDummy.DisplayName"),
            "Demon Slayer David" => Language.GetTextValue("Mods.Redemption.NPCs.AnglonTemplar_David_BestiaryDummy.DisplayName"),
            "Reid" => Language.GetTextValue("Mods.Redemption.NPCs.AnglonTemplar_Reid_BestiaryDummy.DisplayName"),
            "Jacob" => "Джейкоб",
            "Francis" => "Фрэнсис",
            "Erthel" => "Эртель",
            "Robin" => "Робин",
            "Theodric" => "Теодрик",
            "Jack" => "Джек",
            "Ricard" => "Рикард",
            "Hamund" => "Хамунд",
            "Bertol" => "Бертол",
            "Reynold" => "Рейнольд",
            "Bartelmeu" => "Бартелмеу",
            "Giffard" => "Гиффард",
            "Jeffroy" => "Жоффруа",
            "Joseph" => "Джозеф",
            "Enoch" => "Енох",
            "Adaephon" => "Адэфон",
            "Karpath" => "Карпат",
            "Griffin" => "Гриффин",
            "William" => "Уильям",
            "Peter" => "Питер",
            _ => null
        };

        return name == null ? text : text.Replace(npc.GivenName, name);
    }
}

public class TemplarFullNamePatch : TemplarNamePatch
{
    public override MethodInfo ModifiedMethod => typeof(NPC).FindProperty(nameof(NPC.FullName)).GetMethod;
}
