using System.Collections.Generic;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.ItemGenderPrefixes.Items;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Core.ItemGenderPrefixes;

public class PrefixOverhaulModSystem : ModSystem
{
    public override bool IsLoadingEnabled(Mod mod) => TranslationHelper.IsRussianLanguage;

    public override void Load()
    {
        PrefixOverhaul.Instance = new PrefixOverhaul();

        AddFeminineItems(VanillaItems.Feminine);
        AddNeuterItems(VanillaItems.Neuter);
        AddPluralItems(VanillaItems.Plural);
    }

    public override void PostSetupContent()
    {
        if (ModInstances.Calamity is Mod calamity)
        {
            AddFeminineItems(calamity, CalamityItems.Feminine);
            AddNeuterItems(calamity, CalamityItems.Neuter);
            AddPluralItems(calamity, CalamityItems.Plural);
        }

        if (ModInstances.Catalyst is Mod catalyst)
        {
            AddFeminineItems(catalyst, CatalystItems.Feminine);
            AddNeuterItems(catalyst, CatalystItems.Neuter);
        }

        if (ModInstances.FargowiltasSouls is Mod souls)
        {
            AddFeminineItems(souls, FargoSoulsItems.Feminine);
            AddNeuterItems(souls, FargoSoulsItems.Neuter);
            AddPluralItems(souls, FargoSoulsItems.Plural);
        }

        if (ModInstances.Infernum is Mod infernum)
        {
            AddFeminineItems(infernum, InfernumModeItems.Feminine);
            AddNeuterItems(infernum, InfernumModeItems.Neuter);
        }

        if (ModInstances.NoxusBoss is Mod noxusBoss)
        {
            AddNeuterItems(noxusBoss, NoxusBossItems.Neuter);
            AddPluralItems(noxusBoss, NoxusBossItems.Plural);
        }

        if (ModInstances.PathOfTerraria is Mod pathOfTerraria)
        {
            AddFeminineItems(pathOfTerraria, PathOfTerrariaItems.Feminine);
            AddNeuterItems(pathOfTerraria, PathOfTerrariaItems.Neuter);
            AddPluralItems(pathOfTerraria, PathOfTerrariaItems.Plural);
        }

        if (ModInstances.Redemption is Mod redemption)
        {
            AddFeminineItems(redemption, RedemptionItems.Feminine);
            AddNeuterItems(redemption, RedemptionItems.Neuter);
            AddPluralItems(redemption, RedemptionItems.Plural);
        }

        if (ModInstances.StarsAbove is Mod starsAbove)
        {
            AddFeminineItems(starsAbove, StarsAboveItems.Feminine);
            AddNeuterItems(starsAbove, StarsAboveItems.Neuter);
            AddPluralItems(starsAbove, StarsAboveItems.Plural);
        }

        if (ModInstances.Thorium is Mod thorium)
        {
            AddFeminineItems(thorium, ThoriumModItems.Feminine);
            AddNeuterItems(thorium, ThoriumModItems.Neuter);
            AddPluralItems(thorium, ThoriumModItems.Plural);
        }
    }

    public override void Unload()
    {
        PrefixOverhaul.Instance = null;
    }

    internal static void RegisterPrefixes(List<string[]> variations) => PrefixOverhaul.Instance?.AddCustomPrefixes(variations);

    internal static void AddFeminineItems(Mod mod, string[] items) => AddItems(mod, items, ItemGenderType.Feminine);
    internal static void AddNeuterItems(Mod mod, string[] items) => AddItems(mod, items, ItemGenderType.Neuter);
    internal static void AddPluralItems(Mod mod, string[] items) => AddItems(mod, items, ItemGenderType.Plural);

    internal static void AddFeminineItems(int[] items) => AddItems(items, ItemGenderType.Feminine);
    internal static void AddNeuterItems(int[] items) => AddItems(items, ItemGenderType.Neuter);
    internal static void AddPluralItems(int[] items) => AddItems(items, ItemGenderType.Plural);

    private static void AddItems(Mod mod, string[] names, ItemGenderType gender)
    {
        foreach (string name in names)
            if (!string.IsNullOrEmpty(name) && mod.TryFind(name, out ModItem item))
                PrefixOverhaul.Instance?.AddItem(item.Type, gender);
    }

    private static void AddItems(int[] items, ItemGenderType gender)
    {
        foreach (int itemType in items)
            PrefixOverhaul.Instance?.AddItem(itemType, gender);
    }
}