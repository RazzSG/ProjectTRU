using System;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.MonoMod;
using Terraria;
using Terraria.Localization;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

[EarlyPatcher]
public class LocalizedTextPatch : OnPatcher
{
    private readonly Regex _replacePatternRegex = new(@"(?:{(\d+)}(?={r\1:))?{r(?<index>\d+):(?<rules>[^\r\n]+?)}", RegexOptions.Compiled);

    public override bool AutoLoad => TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(LocalizedText).FindMethod(nameof(LocalizedText.Format));

    public override Delegate Delegate => Translation;

    private string Translation(Func<LocalizedText, object[], string> orig, LocalizedText self, params object[] args)
    {
        if (self.Key == "Game.Time" && args is [string])
        {
            TimeSpan start = Main.dayTime ? new TimeSpan(4, 30, 0) : new TimeSpan(19, 30, 0);
            TimeSpan time = start + TimeSpan.FromSeconds(Main.time);
            args = [$"{time.Hours}:{time.Minutes:00}"];
        }

        string value = self.Value;
        bool hasReplacements = value.Contains("{r");
        bool hasPlurals = value.Contains("{^");
        object[] pluralArgs = hasPlurals ? NormalizePluralizationArgs(value, args) : args;

        if (!hasReplacements && pluralArgs == args)
            return orig(self, args);

        if (hasPlurals)
            value = LocalizedText.ApplyPluralization(value, pluralArgs);

        if (hasReplacements)
            value = ApplyReplacements(value, args);

        try
        {
            return string.Format(value, args);
        }
        catch (FormatException e)
        {
            throw new Exception($"The localization key:\n  \"{self.Key}\"\nwith a value of:\n  \"{value}\"\nfailed to be formatted with the inputs:\n  [{string.Join(", ", args)}]", e);
        }
    }

    private static object[] NormalizePluralizationArgs(string value, object[] args)
    {
        const NumberStyles decimalStyles = NumberStyles.Integer | NumberStyles.AllowDecimalPoint;
        object[] normalizedArgs = null;
        CultureInfo culture = Language.ActiveCulture.CultureInfo;

        foreach (Match match in LocalizedText.PluralizationPatternRegex.Matches(value))
        {
            if (!int.TryParse(match.Groups[1].Value, out int index) || (uint)index >= (uint)args.Length ||
                args[index] is not string text || int.TryParse(text, NumberStyles.Integer, culture, out _))
                continue;

            if (!decimal.TryParse(text, decimalStyles, culture, out decimal number))
                continue;

            decimal rounded = Math.Round(number, MidpointRounding.ToEven);
            if (rounded is < int.MinValue or > int.MaxValue)
                continue;

            normalizedArgs ??= (object[])args.Clone();
            normalizedArgs[index] = (int)rounded;
        }

        return normalizedArgs ?? args;
    }

    private string ApplyReplacements(string value, object[] args)
    {
        return _replacePatternRegex.Replace(value, match =>
        {
            int index = int.Parse(match.Groups["index"].Value);
            string text = args[index]?.ToString() ?? "";

            foreach (string rule in match.Groups["rules"].Value.Split(';'))
            {
                string[] pair = rule.Split('=', 2);
                if (pair.Length == 2 && pair[0].Length > 0 && text.Contains(pair[0]))
                {
                    text = text.Replace(pair[0], pair[1]);
                    break;
                }
            }
            
            return text.Replace("{", "{{").Replace("}", "}}");
        });
    }
}