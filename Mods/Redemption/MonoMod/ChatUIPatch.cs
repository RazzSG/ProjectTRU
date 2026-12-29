using System;
using System.Linq;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using MonoMod.Cil;
using Redemption.UI.ChatUI;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class ChatUIPatch : ILPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodBase ModifiedMethod => typeof(Dialogue).GetConstructors().Single();

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.AfterLabel, i => i.MatchStfld<Dialogue>(nameof(Dialogue.text)));
        cursor.EmitDelegate(Translate);
    };

    private static string Translate(string text)
    {
        const string mopLine = "[0.3] Darn mops hittin' my noggin!";
        bool hitByMop = text.EndsWith(mopLine, StringComparison.Ordinal);
        if (hitByMop)
            text = text[..^mopLine.Length];

        text = text switch
        {
            "Oru'takh!" => "Ору'такх!",
            "Eye beam!" => "Лазер!",
            "Oof!" => "Уф!",
            "Owch!" => "Ой!",
            "Yowch!" => "Ауч!",
            "Ow!" => "Ох!",
            "Arg!" => "Арг!",
            "Ah!" => "Ах!",
            "D'oh!" => "Д'ох!",
            "Oops!" => "Упс!",
            "Whoops!" => "Ой-ой!",
            "Not again!" => "Только не снова!",
            "Damn it!" => "Чёрт возьми!",
            "Mur yeborti?" => "Мур йеборти?",
            "Gorhal'on..." => "Горхал'он...",
            "Mur sium'roro?[0.2] Bidu'oque, khru!" => "Мур сиум'роро?[0.2] Биду'окве, кхру!",
            "Gor'on!" => "Гор'он!",
            "[@d]Mubirok abo,[0.2][@c] lo tasium ye!" => "[@d]Мубирок або,[0.2][@c] ло тасиум йе!",
            ".^0.3^..^0.05^ [@e]Ta baadurlo ye." => ".^0.3^..^0.05^ [@e]Та баадурло йе.",
            _ => text
        };

        return hitByMop ? text + "[0.3] Чёртовы швабры бьют по голове!" : text;
    }
}
