using System;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Redemption.UI.ChatUI;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class ChatUIPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(ChatUI).FindMethod(nameof(ChatUI.Add));

    public override Delegate Delegate => Translation;

    private static void Translation(Action<IDialogue> orig, IDialogue entry)
    {
        if (entry is DialogueChain chain)
        {
            foreach (Dialogue part in chain.Dialogue)
                Translate(part);
        }
        else if (entry is Dialogue dialogue)
            Translate(dialogue);

        orig(entry);
    }

    private static void Translate(Dialogue dialogue)
    {
        const string mopLine = "[0.3] Darn mops hittin' my noggin!";
        bool hitByMop = dialogue.text.EndsWith(mopLine, StringComparison.Ordinal);
        string text = hitByMop ? dialogue.text[..^mopLine.Length] : dialogue.text;

        dialogue.text = text switch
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

        if (hitByMop)
            dialogue.text += "[0.3] Чёртовы швабры бьют по голове!";
    }
}
