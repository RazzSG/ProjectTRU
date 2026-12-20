using System.Collections.Generic;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;

namespace CalamityRuTranslate.Core.ItemGenderPrefixes.Items;

public class RedemptionItems : IItemGender
{
    public List<int> Feminine
    {
        get
        {
            string[] items = {
                "VasaraPendant",
                "OmegaPickaxe",
                "NanoAxe2",
                "GraveSteelPickaxe",
                "PureIronPickaxe",
                "Divinity",
                "Dusksong",
                "Dusksong2",
                "HydrasMaw",
                "Taikasauva",
                "BloodstainedPike",
                "CrystalGlaive",
                "InfectiousGlaive",
                "Midnight",
                "OversizedScrewdriver",
                "TidalWake",
                "BileLauncher",
                "CorruptedDoubleRifle",
                "DoubleRifle",
                "FlakCannon",
                "PrototypeAtomRifle",
                "AndroidHologram",
                "Constellations",
                "EmpyreanBlind",
                "PoemOfIlmatar",
                "TeslaCoil",
                "Hacksaw",
                "PiercingNebulaWeapon",
                "Electronade",
                "SwarmerCannon",
                "Twinklestar",
                "XeniumDrone",
                "CalciteWand",
                "ChickendWand",
                "EaglecrestGlove",
                "ErhanMagnifyingGlass",
                "Halbirdhouse",
                "NoblesHalberd",
                "SilverRapier",
                "EaglecrestSling",
                "HallowedHandGrenade",
                "CruxCardAnglonSkeletons",
                "CruxCardCalavia",
                "CruxCardForestNymph",
                "CruxCardGathicSkeletons",
                "CruxCardGladestone",
                "CruxCardMossyGoliath",
                "CruxCardSkeleton",
                "CruxCardSkeletonAssassin",
                "CruxCardSkullDigger",
                "CruxCardTied",
                "CystlingSummon",
                "HolyBible",
                "RitualistEmblem",
                "BeelzebubConcoction",
                "DevilishResin",
                "DurableBowString",
                "GildedSeaEmblem",
                "SpiderSerum",
                "TrappedSoulBauble",
                "NanoPickaxe",
                "ForestNymphsSickle",
                "GraveSteelSecespita",
                "HolyBible_Spirit",
                "HolyBible_Force",
                "CelestineDreamsong",
                "MaskOfGrief",
                "SongOfTheAbyss",
                "DarkStar",
                "VesselShadescythe",
                "SoADevelopment",
                "BlackholePickaxe",
                "CreationPickaxe",
                "StrungGemstones",
                "CobaltKama",
                "LihzahrdSpade",
                "OrichalcumSpork",
                "XenomiteSecespita",
                "SoulUrn",
                "EmpyreanUrn",
                "RenderCard",
                "UnicornShank",
                "SonicScrewdriver",
                "GlassPrism",
                "ShadowflameMantle",
                "Kapala",
                "GravitationalLens",
                "BoundlessAstrolabe",
                "CruxCardDemons",
                "CruxCardRaveyard",
                "Criticade",
                "SludgeSpoon",
                "MarionetteMetacarpus",
                "CruxCardBloodSkeletons",
                "MortalCoil",
                "ClockworkWhirligig",
                "NozasWhip",
                "CruxCardAlrok",
                "StarryNight",
                "MaskOfSorrows",
                "CruxCardPicket",
                "CruxCardTheCoffin",
                "HookedDaggerfish",
                "CruxCardSunkenCaptain",
                "CruxCardUndeadMages",
                "AnglonicHalberd",
                "SpectralUrn",
                "SafetyPillow",
                "ClockworkSpringbot",
                "CrackedDrillHead",
                "CruxCardBalvath",
                "CruxCardTemplar",
                "JungleTotem",
                "ShadowflameWickerMan",
                "InfectedBoneSaw",
                "ScarletSkewer",
                "BranchOfRauni",
                "OuijaBoard",
                "PureIronParryingDagger",
                "CinderShiv",
                "CorruptedSentryBase",
                "BewitchedFoxglove",
                "ObliteratorCannon",
                "TeslaCannon",
                "CogworkGauche",
                "AkkaRoseSentry",
            };
        
            if (ModInstances.Redemption != null)
            {
                return TranslationHelper.GetItemTypesFromMod(items, "Redemption");
            }
            return new List<int>();
        }
    }

    public List<int> Neuter
    {
        get
        {
            string[] items = {
                "BlindJustice",
                "InfectedTentacle",
                "MythrilsBane",
                "SunInThePalm",
                "UkonRuno",
                "EaglecrestJavelin",
                "XenoXyston",
                "GracesGuidance",
                "MicroshieldCore",
                "HeartOfInfection",
                "WaterfowlEgg",
                "ForestCore",
                "HeartInsignia",
                "NecklaceOfPerception",
                "NecklaceOfSight",
                "ShellNecklace",
                "Wardbreaker",
                "FlintAndSteel",
                "CavalryLance",
                "HeavenlyTouch",
                "ClockworkDrillSpear",
                "AdamantiteChisel",
                "WaterSconce",
                "WeightOfRegrets",
                "EchoOfDismay",
                "EaglecrestEffigy",
                "EmeraldJavelin",
                "BleedingSun",
                "SpiritualRemedy",
                "SmolderingCenser",
                "FeatherOfLight",
                "CreedRing",
                "BurningEyeRing",
                "ScarletRib",
                "DroneDeployer",
            };
        
            if (ModInstances.Redemption != null)
            {
                return TranslationHelper.GetItemTypesFromMod(items, "Redemption");
            }
            return new List<int>();
        }
    }

    public List<int> Plural
    {
        get
        {
            string[] items = {
                "CrystallizedKnowledge",
                "HyperTechRevolvers",
                "CosmosChains",
                "ChompingChains",
                "KeepersClaw",
                "MechanicalSheath",
                "NebWings",
                "LeatherSheath",
                "NebWings2",
                "CriesOfGrief",
                "BlackholeWings",
                "CreationWings",
                "BalancedBlades",
                "VenomousFangs",
                "SpectralBond",
                "GaiaBoots",
                "SpiderBoots",
                "OmegaTechPistols",
                "SunderMaracas",
                "ShadestoneShackle",
                "TranscendentBinds",
            };
    
            if (ModInstances.Redemption != null)
            {
                return TranslationHelper.GetItemTypesFromMod(items, "Redemption");
            }
            return new List<int>();
        }
    }
}