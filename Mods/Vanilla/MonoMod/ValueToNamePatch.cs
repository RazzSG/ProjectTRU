using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class ValueToNamePatch : ILoadable
{
    private static readonly string[] CurrencyKeys =
    [
        "Mods.CalamityRuTranslate.Currency.Copper",
        "Mods.CalamityRuTranslate.Currency.Silver",
        "Mods.CalamityRuTranslate.Currency.Gold",
        "Mods.CalamityRuTranslate.Currency.Platinum"
    ];

    public bool IsLoadingEnabled(Mod mod) => TranslationHelper.IsRussianLanguage && TRuConfig.Instance.VanillaLocalization;

    public void Load(Mod mod)
    {
        On_PopupText.ValueToName += SetCoinText;
        On_PopupText.ValueToName_long += UpdateCoinText;
        On_Main.ValueToCoins += GetLostCoinText;
    }

    public void Unload()
    {
        On_PopupText.ValueToName -= SetCoinText;
        On_PopupText.ValueToName_long -= UpdateCoinText;
        On_Main.ValueToCoins -= GetLostCoinText;
    }

    private static void SetCoinText(On_PopupText.orig_ValueToName orig, PopupText self) => self.name = FormatCoins(self.coinValue);

    private static string UpdateCoinText(On_PopupText.orig_ValueToName_long orig, long value) => FormatCoins(value);

    private static string GetLostCoinText(On_Main.orig_ValueToCoins orig, long value) => FormatCoins(value);

    private static string FormatCoins(long value)
    {
        if (value <= 0)
            return string.Empty;

        int[] coins = Utils.CoinsSplit(value);
        int lastValue = 0;
        string text = string.Empty;

        for (int i = coins.Length - 1; i >= 0; i--)
        {
            if (coins[i] == 0)
                continue;

            lastValue = coins[i];
            text += Language.GetTextValue(CurrencyKeys[i], lastValue) + " ";
        }

        return text + Language.GetTextValue("Mods.CalamityRuTranslate.Currency.Coin", lastValue);
    }
}