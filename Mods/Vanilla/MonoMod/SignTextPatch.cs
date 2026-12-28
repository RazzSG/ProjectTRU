using System.Collections.Generic;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Microsoft.Xna.Framework;
using ReLogic.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class SignTextPatch : ILoadable
{
    private static bool FargoSeedsEnabled => ModInstances.FargoSeeds != null;
    private static bool RedemptionEnabled => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization;

    public bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage && (FargoSeedsEnabled || RedemptionEnabled);
    }

    public void Load(Mod mod)
    {
        On_Utils.WordwrapString += WrapHoveredSign;
        On_Utils.WordwrapStringSmart += WrapOpenSign;
    }

    public void Unload()
    {
        On_Utils.WordwrapString -= WrapHoveredSign;
        On_Utils.WordwrapStringSmart -= WrapOpenSign;
    }

    private static string[] WrapHoveredSign(On_Utils.orig_WordwrapString orig, string text, DynamicSpriteFont font, int maxWidth, int maxLines, out int lineAmount)
    {
        return orig(Translate(text, Main.signHover), font, maxWidth, maxLines, out lineAmount);
    }

    private static List<List<TextSnippet>> WrapOpenSign(On_Utils.orig_WordwrapStringSmart orig, string text, Color color, DynamicSpriteFont font, int maxWidth, int maxLines)
    {
        return orig(Translate(text, Main.gameMenu ? -1 : Main.LocalPlayer.sign), color, font, maxWidth, maxLines);
    }

    private static string Translate(string text, int signIndex)
    {
        if (signIndex < 0 || Main.editSign || Main.sign[signIndex]?.text != text)
            return text;

        return text switch
        {
            // Fargo's Best of Both Worlds
            "-- Gravedigger's Station --" when FargoSeedsEnabled => "-- Домик могильщика --",
            "-- John Doe --\n\n???? - 2007" when FargoSeedsEnabled => "-- Джон Доу --\n\n???? - 2007",

            // Mod of Redemption
            _ when !RedemptionEnabled => text,
            "\"This bastion is protected under Noza, Tamer of Evil!\nMass refurnishing due for our arrival.\nNO TOUCHING THIS PLACE, GOT IT!?\"\n - Kindest Regards, Noza ♥♥" => "«Бастион охраняет Ноза, Укротительница зла!\nК нашему приезду тут сменят всю обстановку.\nНИЧЕГО ЗДЕСЬ НЕ ТРОГАТЬ, ЯСНО?!»\n — С наилучшими пожеланиями, Ноза ♥♥",
            "\"This dumb tomb for those 'Obsidian Watchers' will be a good place for a LIVE MUSICAL BAND!\"\n - Noza ♥" => "«А в дурацкой гробнице этих „Обсидиановых наблюдателей“ пусть ГРУППА ИГРАЕТ ВЖИВУЮ!»\n — Ноза ♥",
            "\"A perfect fit for me, the Tamer of Evil!\nNOBODY ELSE MAY SIT ON THIS THRONE!\"\n - Noza ♥" => "«В самый раз для меня, Укротительницы зла!\nНА ЭТОМ ТРОНЕ МОГУ СИДЕТЬ ТОЛЬКО Я!»\n — Ноза ♥",
            "\"What kind of demon reads books!? Let's put up a cool bar here! My servants need refreshments too!\"\n - Noza ♥" => "«Да что за демон станет читать книжки?! Откроем тут классный бар! Моим слугам тоже хочется выпить!»\n — Ноза ♥",
            "\"This room will be for VIPs of my snazzy new 'reconstruction' of this dusty old bastion.\"\n - Noza ♥" => "«Как закончу шикарную „реконструкцию“ этого старого пыльного бастиона, эту комнату отдам особо важным гостям.»\n — Ноза ♥",
            "\"Balcony to become fancy seating for my amazing VIPs!\"\n - Noza ♥" => "«На балконе — роскошные места для моих самых дорогих гостей!»\n — Ноза ♥",
            "\"RESERVED FOR MY ULTIMATE WEAPON.\"\n - Noza ♥" => "«МЕСТО ДЛЯ МОЕГО ГЛАВНОГО ОРУЖИЯ.»\n — Ноза ♥",
            "\"This place is going to be demolished in favour of an awesome battle arena. Get out of your silly little hut before we bury you in bricks, imp!\"\n - Kindest Regards, Noza ♥" => "«Здесь всё снесут и построят потрясную арену для боёв. Бес, выметайся из своей дурацкой хибары, пока мы не завалили тебя кирпичами!»\n — С наилучшими пожеланиями, Ноза ♥",
            "Here lieth Sir Ulryth\nKnight of the Ryogan crown" => "Здесь покоится сэр Ульрит,\nРыцарь короны Рёги",
            _ => text
        };
    }
}
