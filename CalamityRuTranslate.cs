using CalamityRuTranslate.Common;
using CalamityRuTranslate.Core;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.ModCalls;
using CalamityRuTranslate.Mods.StarsAbove;
using CalamityRuTranslate.Mods.Vanilla.MonoMod;
using ReLogic.Content.Sources;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityRuTranslate;

public class CalamityRuTranslate : Mod
{
    public static CalamityRuTranslate Instance;

    public CalamityRuTranslate()
    {
        Instance = this;
        PreJITFilter = new DisableJIT();
    }

    public override IContentSource CreateDefaultContentSource()
    {
        StarsAboveSystem.RegisterOgvReader(this);
        return base.CreateDefaultContentSource();
    }

    public override void Unload()
    {
        DrawPatch.ClearTextureCache();
        Instance = null;
        TRuConfig.Instance = null;
    }

    public override void PostSetupContent()
    {
        if (Main.dedServ || !TRuConfig.Instance.WikithisInfo || ModInstances.Wikithis is not Mod wiki || ModInstances.Calamity is not Mod calamity)
            return;

        void RedirectItem(string name, string page)
        {
            if (calamity.TryFind(name, out ModItem item))
                wiki.Call(1, item.Type, page, GameCulture.CultureName.Russian);
        }

        void RedirectNPC(string name, string page)
        {
            if (calamity.TryFind(name, out ModNPC npc))
                wiki.Call(2, npc.Type, page, GameCulture.CultureName.Russian);
        }

        wiki.Call("AddModURL", calamity, "https://calamitymod.wiki.gg/ru/wiki/{}", GameCulture.CultureName.Russian);
        RedirectItem("PineapplePet", "Ананас (calamity)");
        RedirectItem("TrashmanTrashcan", "Урна (питомец)");
        RedirectItem("AtlasMunitionsBeacon", "Маячок установки Атлас");

        string[] loreItems =
        [
            "LoreAstralInfection", "LoreAbyss", "LoreAquaticScourge", "LoreArchmage", "LoreAstrumAureus",
            "LoreAstrumDeus", "LoreAwakening", "LoreAzafure", "LoreBloodMoon", "LoreBrainofCthulhu",
            "LoreBrimstoneElemental", "LoreCalamitas", "LoreCalamitasClone", "LoreCeaselessVoid",
            "LoreCorruption", "LoreCrabulon", "LoreCrimson", "LoreCynosure", "LoreDesertScourge",
            "LoreDestroyer", "LoreDevourerofGods", "LoreDragonfolly", "LoreDukeFishron", "LoreEaterofWorlds",
            "LoreEmpressofLight", "LoreExoMechs", "LoreEyeofCthulhu", "LoreGolem", "LoreHiveMind",
            "LoreKingSlime", "LoreLeviathanAnahita", "LoreMechs", "LoreOldDuke", "LorePerforators",
            "LorePlaguebringerGoliath", "LorePlantera", "LorePolterghast", "LorePrelude", "LoreProfanedGuardians",
            "LoreProvidence", "LoreQueenBee", "LoreQueenSlime", "LoreRavager", "LoreRequiem",
            "LoreSignus", "LoreSkeletron", "LoreSkeletronPrime", "LoreSlimeGod", "LoreStormWeaver",
            "LoreSulphurSea", "LoreTwins", "LoreUnderworld", "LoreWallofFlesh", "LoreYharon"
        ];
        foreach (string name in loreItems)
            RedirectItem(name, "История#Предметы_истории");

        RedirectNPC("KingSlimeJewelRuby", "Драгоценности Короля слизней");
        RedirectNPC("OldDukeToothBall", "Зубастый шар (Старый герцог)");
        RedirectNPC("CalamitasEnchantDemon", "Зачарование");
        RedirectNPC("LeviathanStart", "%3F%3F%3F");
    }

    public override object Call(params object[] args)
    {
        try
        {
            return ModCalls.Call(args);
        }
        catch
        {
            return base.Call(args);
        }
    }
}