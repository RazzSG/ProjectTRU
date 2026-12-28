using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Mods.Vanilla.MonoMod;
using StarsAbove;
using StarsAbove.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Core;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.StarsAbove;

public partial class StarsAboveSystem : ModSystem
{
    public static ArchivePlayer ArchivePlayer => Main.LocalPlayer.GetModPlayer<ArchivePlayer>();
    public static StarsAbovePlayer StarsAbovePlayer => Main.LocalPlayer.GetModPlayer<StarsAbovePlayer>();

    public static Dictionary<SoundStyle, SoundStyle> SoundMap = new();

    public static void RegisterOgvReader(Mod mod)
    {
        if (Main.dedServ || ModInstances.StarsAbove is not Mod starsAbove)
            return;

        Type ogvReaderType = AssemblyManager.GetLoadableTypes(starsAbove.Code).FirstOrDefault(type => type.Name == "OgvReader" && typeof(ILoadable).IsAssignableFrom(type));

        if (ogvReaderType != null && Activator.CreateInstance(ogvReaderType, nonPublic: true) is ILoadable ogvReader)
            mod.AddContent(ogvReader);
    }
    
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.StarsAbove != null && TRuConfig.Instance.StarsAboveLocalization && TranslationHelper.IsRussianLanguage;
    }
    
    public override void Load()
    {
        Language.GetOrRegister("Mods.StarsAbove.BuffDescription.DarkAuraBuff");
        Language.GetOrRegister("Mods.StarsAbove.BuffDescription.PowerStrikeBuff");
    }

    public override void PostSetupContent()
    {
        if (Main.dedServ)
            return;

        DrawPatch.CacheTextures(ModInstances.StarsAbove, "Assets/Sprites/StarsAbove");
        StarsAboveUI ui = ModContent.GetInstance<StarsAboveUI>();
        if (ui.GetMemberValue<UIState>("StellarNovaUI") is UIState stellarNova)
            SetupStellarNovaUI(stellarNova);

        UIText starfarerText = ui.GetMemberValue<UIState>("StarfarerText")?.GetMemberValue<UIText>("text");
        starfarerText?.SetText(starfarerText.Text, 1.05f, false);

        UIText vnText = ui.GetMemberValue<UIState>("VN")?.GetMemberValue<UIText>("text");
        vnText?.SetText(vnText.Text, 1.05f, false);
        
        UIElement tsukiyomi = ui.GetMemberValue<UIState>("CutsceneUI")?.GetMemberValue<UIElement>("_tsukiCutsceneVideo");
        tsukiyomi?.GetType().FindProperty("StartSound")?.SetValue(tsukiyomi, null);
    }

    private static void SetupStellarNovaUI(UIState ui)
    {
        ui.GetMemberValue<UIElement>("area").Height.Set(730f, 0f);
        ui.GetMemberValue<UIText>("abilityDescription").Top.Set(375f, 0f);
        ui.GetMemberValue<UIText>("baseStats").SetText(string.Empty, 0.625f, false);
        ui.GetMemberValue<UIText>("modStats").SetText(string.Empty, 0.625f, false);
        ui.GetMemberValue<UIText>("setBonusInfo").MarginTop = 3f;
        
        foreach (FieldInfo field in ui.GetType().GetFields(ReflectionHelper.UniversalFlags))
        {
            if (field.FieldType == typeof(UIImageButton) && field.GetValue(ui) is UIImageButton button && button.Left.Pixels == 864f)
                button.Left.Set(908f, 0f);
        }
    }

    public override void PreUpdatePlayers()
    {
        ArchivePlayer archivePlayer = ArchivePlayer;

        if (!archivePlayer.archiveActive || !archivePlayer.archivePopulated)
            return;

        int count = archivePlayer.archiveChosenList switch
        {
            0 => archivePlayer.IdleArchiveList.Count,
            1 => archivePlayer.BossArchiveList.Count,
            2 => archivePlayer.WeaponArchiveList.Count,
            3 => archivePlayer.VNArchiveList.Count,
            _ => 0
        };

        if (count == 0)
        {
            archivePlayer.archiveActive = false;
            return;
        }

        int minIndex = count > 1 ? 1 : 0;
        archivePlayer.archiveListNumber = Math.Clamp(archivePlayer.archiveListNumber, minIndex, count - 1);
    }

    public override void PostAddRecipes()
    {
        SoundMap = CreateSoundMap();
    }

    public override void Unload()
    {
        SoundMap.Clear();
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        StellarNovasStats();
        
        if (ArchivePlayer.archiveActive && ArchivePlayer.archivePopulated)
        {
            foreach (ArchiveListing archiveListing in ArchivePlayer.VNArchiveList)
            {
                archiveListing.Name = archiveListing.Name switch
                {
                    "Intro Dialogue" => "Начальный диалог с Асфоденой",
                    "Eridani's Intro Dialogue" => "Начальный диалог с Эридани",
                    "Vagrant Post-Battle (Asphodene)" => "Скиталец после сражения (Асфодена)",
                    "Vagrant Post-Battle (Eridani)" => "Скиталец после сражения (Эридани)",
                    "The Astrolabe (Asphodene)" => "Астролябия (Асфодена)",
                    "The Astrolabe (Eridani)" => "Астролябия (Эридани)",
                    "The Observatory's Introduction" => "Введение в Обсерваторию",
                    "Yojimbo's Introduction (Asphodene)" => "Знакомство с Йодзимбо (Асфодена)",
                    "Yojimbo's Introduction (Eridani)" => "Знакомство с Йодзимбо (Эридани)",
                    "Yojimbo: About the galaxy..." => "Йодзимбо: О галактике...",
                    "Yojimbo: About the Empire..." => "Йодзимбо: Об империи...",
                    "Yojimbo: About the Ardor..." => "Йодзимбо: Об Ардоре...",
                    "Garridine's Introduction (Asphodene)" => "Знакомство с Гарридиной (Асфодена)",
                    "Garridine's Introduction (Eridani)" => "Знакомство с Гарридиной (Эридани)",
                    _ => archiveListing.Name
                };
            
                archiveListing.ListInformation = archiveListing.ListInformation switch
                {
                    "The Starfarer's introduction dialogue." => "Вступительный диалог Астры.",
                    "Perseus's introduction." => "Знакомство с Персеем.",
                    "Acquisition of the Astrolabe." => "Получение Астролябии.",
                    "Explaining Cosmic Voyages and the Astrolabe." => "Разъяснение о космических путешествиях и Астролябии.",
                    "Yojimbo, the lumenkin bounty hunter, makes his appearance." => "Появление Йодзимбо, охотника за головами из расы люменкинов.",
                    "Yojimbo's comments on the state of the galaxy." => "Комментарии Йодзимбо о положении дел в галактике.",
                    "Garridine, the lupine machinist, makes her appearance." => "Появление Гарридины, механика из волчьей расы.",
                    _ => archiveListing.ListInformation
                };
            
                archiveListing.UnlockConditions = archiveListing.UnlockConditions switch
                {
                    "Asphodene's intro dialogue." => "Вступительный диалог Асфодены.",
                    "Eridani's intro dialogue." => "Вступительный диалог Эридани.",
                    "Defeat the Vagrant of Space and Time. (Asphodene)" => "Одолейте Скитальца между измерениями (Асфодена).",
                    "Defeat the Vagrant of Space and Time. (Eridani)" => "Одолейте Скитальца между измерениями (Эридани).",
                    "Defeat the Eye of Cthulhu." => "Одолейте Глаз Ктулху.",
                    "Visit the Observatory." => "Посетите обсерваторию.",
                    "Meet Yojimbo during a Cosmic Voyage. (Asphodene)" => "Встретьте Йодзимбо во время космического путешествия (Асфодена).",
                    "Meet Yojimbo during a Cosmic Voyage. (Eridani)" => "Встретьте Йодзимбо во время космического путешествия (Эридани).",
                    "Talk to Yojimbo during a Cosmic Voyage. (Random unlock)" => "Поговорите с Йодзимбо во время космического путешествия (Случайная разблокировка).",
                    "Meet Garridine during a Cosmic Voyage. (Asphodene)" => "Встретьте Гарридину во время космического путешествия (Асфодена).",
                    "Meet Garridine during a Cosmic Voyage. (Eridani)" => "Встретьте Гарридину во время космического путешествия (Эридани).",
                    _ => archiveListing.UnlockConditions
                };
            }
        }

        if (StarsAbovePlayer.sceneID != -1 && StarsAbovePlayer.VNDialogueActive)
        {
            StarsAbovePlayer.VNDialogueVisibleName = StarsAbovePlayer.VNDialogueVisibleName switch
            {
                "Asphodene" => "Асфодена",
                "Eridani" => "Эридани",
                "Perseus" => "Персей",
                "Yojimbo" => "Йодзимбо",
                "Garridine" => "Гарридина",
                "Andyer" => "Андир",
                _ => StarsAbovePlayer.VNDialogueVisibleName
            };
        }
    }
    
    private static Dictionary<SoundStyle, SoundStyle> CreateSoundMap()
    {
        Dictionary<SoundStyle, SoundStyle> map = new Dictionary<SoundStyle, SoundStyle>();

        Type source = typeof(StarsAboveAudio);
        Type registry = typeof(StarsAboveSoundRegistry);
        StarsAboveAudio audioInstance = ModContent.GetInstance<StarsAboveAudio>();
        
        FieldInfo[] fields = source.GetFields(ReflectionHelper.UniversalFlags);

        foreach (FieldInfo field in fields)
        {
            if (field.FieldType != typeof(SoundStyle))
                continue;
            
            FieldInfo registryField = registry.GetField(field.Name, BindingFlags.Public | BindingFlags.Static);
        
            if (registryField != null)
            {
                object sourceValue = field.IsStatic ? field.GetValue(null) : field.GetValue(audioInstance);
                object registryValue = registryField.GetValue(null);

                if (sourceValue is SoundStyle original && registryValue is SoundStyle localized)
                {
                    map[original] = localized;
                }
            }
        }

        return map;
    }
}