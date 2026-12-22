using System.Collections.Generic;
using CalamityMod.UI.DialogueDisplay;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Mods.CalamityMod.Content.Items;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.CalamityMod;

public class CalamityModSystem : ModSystem
{
    private delegate bool TryGetDialogue(string key, out DialogueTextData data);

    private readonly Dictionary<string, LocalizedText[]> _dialogues = new()
    {
        ["DevourerOfGods.Running"] = new LocalizedText[2],
        ["DevourerOfGods.Phases"] = new LocalizedText[4],
        ["DevourerOfGods.Death"] = new LocalizedText[5],
        ["DevourerOfGods.Head"] = new LocalizedText[13],
        ["EvilSmasher.CrimsonAltar"] = new LocalizedText[4],
        ["EvilSmasher.DemonAltar"] = new LocalizedText[4]
    };

    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Calamity != null && TRuConfig.Instance.CalamityModLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void Load()
    {
        foreach ((string name, LocalizedText[] pages) in _dialogues)
        {
            for (int i = 0; i < pages.Length; i++)
                pages[i] = Language.GetOrRegister($"Mods.CalamityMod.Dialogues.{name}.Page{i + 1}");
        }
    }

    public override void PostSetupContent()
    {
        if (ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
        {
            bossChecklist.Call("SubmitEntryCollectibles", Mod, new Dictionary<string, object>
            {
                { "CalamityMod Yharon", ModContent.ItemType<YharonPhase2MusicBox>() }
            });
        }
    }

    public override void OnLocalizationsLoaded()
    {
        TryGetDialogue tryGetDialogue = ModInstances.Calamity.Code.GetType("CalamityMod.Dialogues.DialogueLoader")?.GetMethod(nameof(TryGetDialogue))?.CreateDelegate<TryGetDialogue>();
        if (tryGetDialogue == null)
            return;

        foreach ((string name, LocalizedText[] pages) in _dialogues)
        {
            if (!tryGetDialogue($"Mods.CalamityMod.{name}", out DialogueTextData data) || data.Pages.Length != pages.Length)
                continue;

            for (int i = 0; i < pages.Length; i++)
            {
                LocalizedText page = pages[i];
                if (page.Value != page.Key)
                    data.Pages[i].Lines = page.Value.Split('\n');
            }
        }
    }
}