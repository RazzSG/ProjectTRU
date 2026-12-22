using System;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Common.Utilities;

internal static class TranslationHelper
{
    internal static bool IsRussianLanguage => LanguageManager.Instance.ActiveCulture == GameCulture.FromCultureName(GameCulture.CultureName.Russian);

    internal static void ModifyIL(ILContext il, string orig, string replace, int occurrence = 1)
    {
        ILCursor cursor = BeginReplacement(il, orig, replace, occurrence, i => i.MatchLdstr(orig));
        cursor.Emit(OpCodes.Ldstr, replace);
    }

    internal static void ModifyIL(ILContext il, int orig, int replace, int occurrence = 1)
    {
        ILCursor cursor = BeginReplacement(il, orig, replace, occurrence, i => i.MatchLdcI4(orig));
        cursor.Emit(OpCodes.Ldc_I4, replace);
    }

    internal static void ModifyIL(ILContext il, float orig, float replace, int occurrence = 1)
    {
        ILCursor cursor = BeginReplacement(il, orig, replace, occurrence, i => i.MatchLdcR4(orig));
        cursor.Emit(OpCodes.Ldc_R4, replace);
    }

    internal static void ModifyIL(ILContext il, double orig, double replace, int occurrence = 1)
    {
        ILCursor cursor = BeginReplacement(il, orig, replace, occurrence, i => i.MatchLdcR8(orig));
        cursor.Emit(OpCodes.Ldc_R8, replace);
    }

    private static ILCursor BeginReplacement(ILContext il, object orig, object replace, int occurrence, Func<Instruction, bool> match)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(occurrence, 1);
        ILCursor cursor = new(il);

        for (int i = 0; i < occurrence; i++)
        {
            if (!cursor.TryGotoNext(MoveType.After, match))
                throw new InvalidOperationException($"[IL] Не удалось заменить '{orig}' на '{replace}' (вхождение {occurrence}) в методе {il.Method.FullName}");
        }

        cursor.Emit(OpCodes.Pop);
        return cursor;
    }

    internal static string GetTextValue(string name, string suffix)
    {
        return GetTextFromModItem(name, suffix).Value;
    }

    internal static string GetTextValue(string name, string suffix, params object[] args)
    {
        return GetTextFromModItem(name, suffix).Format(args);
    }

    private static LocalizedText GetTextFromModItem(string name, string suffix)
    {
        return ModContent.TryFind(name, out ModItem item) ? item.GetLocalization(suffix) : LocalizedText.Empty;
    }

    internal static int GetItemID(string fullName)
    {
        return ModContent.TryFind(fullName, out ModItem item) ? item.Type : ItemID.None;
    }
}