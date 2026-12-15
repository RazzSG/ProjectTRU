using System.Collections.Generic;
using CalamityMod.UI.DialogueDisplay;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Mods.CalamityMod.Content.Items;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.CalamityMod;

public class CalamityModSystem : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Calamity != null && TRuConfig.Instance.CalamityModLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void PostSetupContent()
    {
        if (ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist) && bossChecklist != null)
        {
            bossChecklist.Call(
            "SubmitEntryCollectibles",
            Mod,
            new Dictionary<string, object>
            {
                { "CalamityMod Yharon", ModContent.ItemType<YharonPhase2MusicBox>() }
            });
        }
    }

    private delegate bool TryGetDialogue(string key, out DialogueTextData data);

    public override void OnLocalizationsLoaded()
    {
        if (!TranslationHelper.IsRussianLanguage)
            return;

        TryGetDialogue tryGetDialogue = ModInstances.Calamity.Code.GetType("CalamityMod.Dialogues.DialogueLoader")?.GetMethod(nameof(TryGetDialogue))?.CreateDelegate<TryGetDialogue>();
        if (tryGetDialogue == null)
            return;

        void SetLines(string key, string[][] lines)
        {
            if (!tryGetDialogue(key, out DialogueTextData data) || data.Pages.Length != lines.Length)
                return;

            for (int i = 0; i < lines.Length; i++)
                data.Pages[i].Lines = lines[i];
        }

        SetLines("Mods.CalamityMod.DevourerOfGods.Running",
        [
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Ты не сможешь бежать вечно!]]"],
            ["[Shaking:[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):В ЧЁМ ДЕЛО?! НОГИ БОЛЬШЕ НЕ СЛУШАЮТСЯ?!]]]"]
        ]);

        SetLines("Mods.CalamityMod.DevourerOfGods.Phases",
        [
            [
                "[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Ты не бог...]]",
                "[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Но я буду пировать твоей сущностью, несмотря ни на что!]]"
            ],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Ты справился лучше большинства, но не зазнавайся!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Это ещё не конец, малец!]]"],
            ["[Colors(2, 0.5, FF00FF, 00FFFF):[Shaking(5):[Scale(2): [Pause(0.33)]БОГ]]][Colors(2, 0.5, 00FFFF, FF00FF):[Shaking:[Scale(1.5): НЕ БОИТСЯ]]][Colors(2, 0.5, FF00FF, 00FFFF):[Shaking(5):[Scale(2): [Pause(0.33)]СМЕРТИ!]]]"]
        ]);

        SetLines("Mods.CalamityMod.DevourerOfGods.Death",
        [
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Безвкусная [Pause(0.25)]бурда.]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Восхитительно... Пир, достойный бога!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):И [Shaking:НЕ СМЕЙ] возвращаться!]]"],
            ["[Shaking:[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):СЛАБАК.]]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):[Shaking:ЖАЛКОЕ ЗРЕЛИЩЕ.] СТОЛЬКО БЕГАТЬ, ЧТОБЫ СДОХНУТЬ ОТ [Shaking:ОДНОГО КАСАНИЯ?!]]]"]
        ]);

        SetLines("Mods.CalamityMod.DevourerOfGods.Head",
        [
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Пади ниц, червь!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Посмотрим, сколько ещё ты протянешь...]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Что, уже выдыхаешься?]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Ты падёшь, как и все остальные!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Сдавайся! Так будет проще для нас обоих!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Да дай мне уже прикончить тебя!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Это начинает выглядеть нелепо!..]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Как тебе это удаётся?!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Ты держишь меня за дурака?!]]"],
            ["[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):Да почему ты не [Shaking:СДОХНЕШЬ?!]]]"],
            ["[Shaking:[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):ПАДИ!]]]"],
            ["[Shaking:[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):ИСЧЕЗНИ!]]]"],
            ["[Shaking:[Scale(1.5):[Colors(2, 0.5, 00FFFF, FF00FF):УМРИ!]]]"]
        ]);

        SetLines("Mods.CalamityMod.EvilSmasher.CrimsonAltar",
        [
            ["Ты, сразивший башню из плоти...[Pause(0.25)] у нас есть предложение, достойное твоих деяний."],
            ["Мы даруем тебе неслыханную мощь...[Pause(0.25)] [Shaking:способную стереть твоих врагов в порошок!]"],
            ["Лишь преподнеси нам святой молот на алтарь."],
            ["Склонись пред нами, и мы наделим тебя силой."]
        ]);

        SetLines("Mods.CalamityMod.EvilSmasher.DemonAltar",
        [
            ["Носитель святого молота...[Pause(0.25)] [Wavy:жаждешь ли ты вкусить истинной власти?]"],
            ["Отверзнутся очи твои...[Pause(0.25)] [Shaking:и станешь ты подобен богам!]"],
            ["Предай нам молот сей на алтарь."],
            ["Покорись, и ты познаешь наше безграничное могущество."]
        ]);
    }
}