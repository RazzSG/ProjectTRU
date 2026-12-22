using System;
using System.Reflection;
using System.Text.RegularExpressions;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class GenerationProgressPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(GenerationProgress).FindProperty(nameof(GenerationProgress.Message)).SetMethod;

    public override Delegate Delegate => Translation;

    private static void Translation(Action<GenerationProgress, string> orig, GenerationProgress progress, string message)
    {
        orig(progress, TranslateMessage(message));
    }

    private static string TranslateMessage(string message)
    {
        if (message.StartsWith("Putting spirits to rest..", StringComparison.Ordinal))
            return message
                .Replace("Putting spirits to rest..", "Упокоение духов... ")
                .Replace("Assassin's Tomb", "Гробница убийцы")
                .Replace("Old Man's Tomb", "Гробница старика")
                .Replace("Frozen Tomb", "Замёрзшая гробница")
                .Replace("Knight's Tomb", "Гробница рыцаря")
                .Replace("Jungle Tomb", "Гробница в джунглях")
                .Replace("Attempts to find valid spot: ", "Попыток найти подходящее место: ")
                .Replace("Failsafe: Ignoring other biome tiles", "Запасной вариант — игнорируем блоки других биомов");

        if (message.StartsWith("Ruining buildings...", StringComparison.Ordinal))
            return message
                .Replace("Ruining buildings...", "Превращение построек в руины...")
                .Replace("Chapel", " Часовня")
                .Replace("Finding Flat Ground", " Поиск ровной площадки")
                .Replace("Finding literally anywhere to place this darn chapel", " Куда бы уже впихнуть эту чёртову часовню?")
                .Replace("Finding literally anywhere to place this darn ruin", " Куда бы уже впихнуть эти чёртовы руины?");

        if (message.StartsWith("Thinking with portals...", StringComparison.Ordinal))
            return message
                .Replace("Thinking with portals...", "Мыслим порталами... ")
                .Replace("Surface Portal", "Портал на поверхности")
                .Replace("Underground Portal", "Подземный портал")
                .Replace("Golden Gateway", "Золотые врата")
                .Replace("Attempts: ", "Попыток: ")
                .Replace("Finding Flat Ground", "Поиск ровной площадки")
                .Replace("Finding literally anywhere to place this darn portal", "Куда бы уже впихнуть этот чёртов портал?")
                .Replace("Finding literally anywhere to place this darn gateway", "Куда бы уже впихнуть эти чёртовы врата?");

        string translation = message switch
        {
            "Generating P L A N T" => "Создание Р А С Т Е Н И Я",
            "Hiding Spiders" => "Прячем пауков",
            "Generating dragon fossils" => "Создание окаменелостей драконов",
            "Generating hardened ash" => "Создание затвердевшего пепла",
            "Carving gathic caverns" => "Высекаем гатурамские пещеры",
            "Carving gathic caverns 2: Frozen Edition" => "Высекаем гатурамские пещеры 2: Ледяное издание",
            "Placing the Abandoned Lab in the island which is not\nactually canonically meant to be there but that'll change in 0.9" => "Размещаем на острове заброшенную лабораторию, которой по сюжету\nтам вообще-то быть не должно, но в версии 0.9 это изменится",
            "Building Blazing Bastions" => "Строительство Пылающих бастионов",
            "Placing demonic homes" => "Размещение жилищ демонов",
            "Unearthing Halls" => "Раскопки залов",
            "Crashing Spaceships" => "Крушение космических кораблей",
            "Cursing the forest" => "Проклинаем лес",
            _ => null
        };
        if (translation != null)
            return translation;

        string subworldText = TranslateSubworld(message);
        return subworldText != message && ModLoader.TryGetMod("SubworldLibrary", out Mod library) && library.Call("AnyActive", ModInstances.Redemption) is true ? subworldText : message;
    }

    private static string TranslateSubworld(string message)
    {
        const string prefix = "[c/A7FFFF:              ";
        if (message.StartsWith(prefix, StringComparison.Ordinal) && message.EndsWith(']'))
        {
            string text = Regex.Replace(message[prefix.Length..^1], " +", " ").Replace(" ?", "?").Replace(" .", ".");
            string translation = text switch
            {
                "Why do you come here, friend?" => "Зачем ты здесь, друг?",
                "Why do you come here, challenger?" => "Зачем ты здесь, соперник?",
                "Why do you come here, entity?" => "Зачем ты здесь, существо?",
                "Why do you come here, island dweller?" => "Зачем ты здесь, островитянин?",
                "Why do you come here, visitor?" => "Зачем ты здесь, гость?",
                "Why do you come here, trespasser?" => "Зачем ты здесь, незваный гость?",
                "Why do you come here, fool?" => "Зачем ты здесь, глупец?",
                "Why do you come here, stranger?" => "Зачем ты здесь, незнакомец?",
                "If you fall with reason..." => "Если ты падёшь не без причины...",
                "If you fall with intent..." => "Если ты падёшь по своей воле...",
                "If you fall with regret..." => "Если ты падёшь с сожалением...",
                "If you fall with purpose..." => "Если ты падёшь во имя цели...",
                "Do not find my Oasis." => "Не ищи мой Оазис.",
                "Do not find our Oasis." => "Не ищи наш Оазис.",
                "Do find my Oasis." => "Найди мой Оазис.",
                "Do find our Oasis." => "Найди наш Оазис.",
                _ => text
                    .Replace("You cannot ", "Ты не можешь ")
                    .Replace("You can ", "Ты можешь ")
                    .Replace("kill me", "убить меня")
                    .Replace("kill us", "убить нас")
                    .Replace("help me", "помочь мне")
                    .Replace("help us", "помочь нам")
                    .Replace("save me", "спасти меня")
                    .Replace("save us", "спасти нас")
            };
            return prefix + translation + "]";
        }

        return message switch
        {
            "Loading" => "Загрузка",
            "Falling into the abyss" => "Падение в бездну",
            "Furnishing Caverns" => "Обустройство пещер",
            "Building Ruins" => "Строительство руин",
            "Generating Gemstones" => "Создание самоцветов",
            "Sprinkling Spooky Pots" => "Расставляем жуткие горшки",
            "Growing Cysts" => "Выращивание кист",
            "Sprinkling Spooky Objects" => "Расставляем жуткие предметы",
            "Crumbling Ruins" => "Руины осыпаются",
            "Have a Fungus" => "Угощайтесь грибочком",
            "Asteroid Bases" => "Базы на астероидах",
            "Asteroid Materials" => "Материалы астероидов",
            "Smoothing Tiles" => "Сглаживание блоков",
            _ => message
        };
    }
}
