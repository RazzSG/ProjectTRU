using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Microsoft.Xna.Framework;
using NoxusBoss.Core.Graphics.UI.SolynDialogue;
using ReLogic.Utilities;
using Terraria.Audio;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.NoxusBoss;

public class SolynVoiceSystem : ModSystem
{
    private SlotId _currentVoiceSlot = SlotId.Invalid;
    private string _lastTextKey;

    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.NoxusBoss != null && TRuConfig.Instance.NoxusBossLocalization && TRuConfig.Instance.SolynVoices && TranslationHelper.IsRussianLanguage;
    }

    public override void UpdateUI(GameTime gameTime)
    {
        string textKey = SolynDialogSystem.Visible
            ? ModContent.GetInstance<SolynDialogSystem>().DialogUI.CurrentDialogueNode?.TextKey
            : null;

        SetVoice(textKey);
    }

    public override void OnWorldUnload()
    {
        SetVoice(null);
    }

    public override void Unload()
    {
        SetVoice(null);
    }

    private void SetVoice(string textKey)
    {
        if (textKey == _lastTextKey)
            return;

        StopCurrentSound();
        _lastTextKey = textKey;

        if (textKey?.Split('.') is not ["Mods", "NoxusBoss", "Solyn", string dialogue, string line])
            return;

        if (dialogue is "SolynWindyDayTalk" or "SolynPartyTalk" or "FrostblessedSeedlingDiscussion" or "AntiseedDiscussion" or "AvatarFightLeadUp")
            return;
        
        if (dialogue == "PostNamelessDiscussion" && line == "TreeQuestion")
            return;

        string path = $"Assets/Sounds/NoxusBoss/SolynVoiceLine/{dialogue}/{line}";
        if (Mod.FileExists(path + ".ogg"))
            _currentVoiceSlot = SoundEngine.PlaySound(new SoundStyle($"{Mod.Name}/{path}"));
    }

    private void StopCurrentSound()
    {
        if (_currentVoiceSlot.IsValid && SoundEngine.TryGetActiveSound(_currentVoiceSlot, out ActiveSound currentSound))
            currentSound.Stop();

        _currentVoiceSlot = SlotId.Invalid;
    }
}
