using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Mono.Cecil;
using MonoMod.Cil;
using MonoMod.Utils;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Core;
using FileEntry = Terraria.ModLoader.Core.TmodFile.FileEntry;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

[EarlyPatcher]
public class LoadTranslationsPatch : ILPatcher
{
    public override bool AutoLoad => true;

    public override MethodInfo ModifiedMethod => typeof(LocalizationLoader).FindMethod("LoadTranslations", [typeof(TmodFile), typeof(GameCulture)]);

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.After, i => i.MatchCall(typeof(Enumerable), nameof(Enumerable.Where)) && i.Operand is GenericInstanceMethod method && method.GenericArguments[0].Is(typeof(FileEntry)));
        cursor.EmitLdarg0();
        cursor.EmitDelegate(FilterFiles);
    };

    private static IEnumerable<FileEntry> FilterFiles(IEnumerable<FileEntry> files, TmodFile mod)
    {
        return mod.Name == CalamityRuTranslate.Instance?.Name && TRuConfig.Instance != null ? files.Where(IsEnabled) : files;
    }

    private static bool IsEnabled(FileEntry file)
    {
        if (file.Name.Split(['/', '\\'], 3) is not ["Localization", string folder, _])
            return true;

        TRuConfig config = TRuConfig.Instance;
        return folder switch
        {
            "Vanilla" => config.VanillaLocalization,
            "Calamity" => config.CalamityModLocalization,
            "CalamityModMusic" => config.CalamityModMusicLocalization,
            "Fargowiltas" => config.FargowiltasLocalization,
            "FargowiltasSouls" => config.FargowiltasSoulsLocalization,
            "InfernumMode" => config.InfernumModeLocalization,
            "Thorium" => config.ThoriumModLocalization,
            "NoxusBoss" => config.NoxusBossLocalization,
            "StarsAbove" => config.StarsAboveLocalization,
            "Redemption" => config.RedemptionLocalization,
            "Catalyst" => config.CatalystLocalization,
            "PathOfTerraria" => config.PathOfTerrariaLocalization,
            _ => true
        };
    }
}

[EarlyPatcher]
public class LoadModTranslationsPatch : ILPatcher
{
    public override bool AutoLoad => true;

    public override MethodInfo ModifiedMethod => typeof(LocalizationLoader).FindMethod(nameof(LocalizationLoader.LoadModTranslations), [typeof(GameCulture)]);

    public override ILContext.Manipulator PatchMethod { get; } = il =>
    {
        ILCursor cursor = new(il);
        cursor.GotoNext(MoveType.After, i => i.MatchCall(typeof(ModLoader), "get_Mods") && i.Operand is MethodReference getter && getter.ReturnType.Is(typeof(Mod[])));
        cursor.EmitLdarg0();
        cursor.EmitDelegate(OrderTranslations);
    };

    private static Mod[] OrderTranslations(Mod[] mods, GameCulture culture)
    {
        // Последнее значение ключа побеждает. Меняем порядок только для этого прохода локализации.
        return culture == GameCulture.FromCultureName(GameCulture.CultureName.Russian)
            ? mods.OrderBy(static mod => mod == CalamityRuTranslate.Instance).ToArray()
            : mods;
    }
}
