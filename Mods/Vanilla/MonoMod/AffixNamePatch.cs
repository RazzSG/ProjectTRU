using System;
using System.Runtime.CompilerServices;
using CalamityMod.Items;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.ItemGenderPrefixes;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class AffixNamePatch : ILoadable
{
    private bool _useCalamityEnchantments;

    public bool IsLoadingEnabled(Mod mod) => TranslationHelper.IsRussianLanguage;

    public void Load(Mod mod)
    {
        _useCalamityEnchantments = ModInstances.Calamity != null && TRuConfig.Instance.CalamityModLocalization;
        On_Item.AffixName += ItemOnAffixName;
    }

    public void Unload()
    {
        On_Item.AffixName -= ItemOnAffixName;
    }

    private string ItemOnAffixName(On_Item.orig_AffixName orig, Item self)
    {
        string result = orig(self);
        PrefixOverhaul prefixes = PrefixOverhaul.Instance;
        if (prefixes == null || self.IsAir || self.prefix < 0 || self.prefix >= Lang.prefix.Length)
            return result;

        string goblinPrefix = Lang.prefix[self.prefix].Value;
        string calamityEnchantment = _useCalamityEnchantments ? GetCalamityEnchantment(self) : null;
        bool hasEnchantment = prefixes.TryGetGenderedPrefix(calamityEnchantment, self.type, out string enchantment);
        bool hasPrefix = prefixes.TryGetGenderedPrefix(goblinPrefix, self.type, out string prefix);

        if (hasEnchantment)
            result = result.Replace(calamityEnchantment, enchantment);

        if (hasPrefix)
            result = result.Replace(goblinPrefix, hasEnchantment ? prefix.ToLowerInvariant() : prefix);

        bool hasModifier = _useCalamityEnchantments ? hasEnchantment || hasPrefix : !string.IsNullOrEmpty(goblinPrefix);
        if (hasModifier && !self.Name.Contains('.'))
            result = result.Replace(self.Name, self.Name.ToLowerInvariant());

        return result;
    }
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string GetCalamityEnchantment(Item item)
    {
        ReadOnlySpan<GlobalItem> globals = item.EntityGlobals;
        int index = ModContent.GetInstance<CalamityGlobalItem>()?.PerEntityIndex ?? -1;
        if (index < 0 || index >= globals.Length)
            return null;

        return (globals[index] as CalamityGlobalItem)?.AppliedEnchantment?.Name.Value;
    }
}