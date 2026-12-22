using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using MonoMod.Cil;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Common;

[Autoload(Side = ModSide.Client)]
public class RandomDeathTextPlayer : ModPlayer
{
    private static readonly string[] DeathTexts =
    [
        null,
        "Skill Issue",
        "Потрачено",
        "Ай больно в ноге, бл*",
        "Неудачник, хи-хи-хи",
        "Повезёт в следующий раз (нет)",
        "Удали игру",
        "Геншин тебя уже заждался",
        "Здесь может быть ваша реклама",
        "Запахло горелым",
        "Не забудь ударить монитор",
        "Даже собака играет лучше тебя",
        "Тиктокер обнаружен",
        "Время делать уроки"
    ];

    private string _deathText;

    public override bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage && TRuConfig.Instance.RandomDeathText;
    }

    public override void Load()
    {
        IL_Main.DrawInterface_35_YouDied += DrawDeathText;
    }

    public override void Unload()
    {
        IL_Main.DrawInterface_35_YouDied -= DrawDeathText;
    }

    public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
    {
        if (Player.whoAmI == Main.myPlayer)
            _deathText = Utils.SelectRandom(Main.rand, DeathTexts);
    }

    private void DrawDeathText(ILContext il)
    {
        ILCursor cursor = new(il);
        if (cursor.TryGotoNext(MoveType.After,
            i => i.MatchLdsfld<Lang>(nameof(Lang.inter)),
            i => i.MatchLdcI4(38),
            i => i.MatchLdelemRef(),
            i => i.MatchCallvirt<LocalizedText>("get_Value")))
        {
            cursor.EmitDelegate((string text) => Main.LocalPlayer.GetModPlayer<RandomDeathTextPlayer>()._deathText ?? text);
        }
    }
}