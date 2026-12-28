using System;
using System.Globalization;
using CalamityRuTranslate.Common.Utilities;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Chat;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class AddNewMessagePatch : ILoadable
{
    public bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage;
    }

    public void Load(Mod mod)
    {
        On_RemadeChatMonitor.AddNewMessage += On_RemadeChatMonitorOnAddNewMessage;
    }

    public void Unload()
    {
        On_RemadeChatMonitor.AddNewMessage -= On_RemadeChatMonitorOnAddNewMessage;
    }
    
    private void On_RemadeChatMonitorOnAddNewMessage(On_RemadeChatMonitor.orig_AddNewMessage orig, RemadeChatMonitor self, string text, Color color, int widthlimitinpixels)
    {
        // Infernum
        text = text.Replace("was repelled by celestial forces.", "был отброшен неземными силами.");
        text = text.Replace("was violently pricked by roses.", "был жестоко пронзён розами.");
        
        // Fargo
        if (text.Contains("A new item has been unlocked in"))
        {
            text = text.Replace("A new item has been unlocked in", "В магазине НИПа");
            text = text.Replace("Deviantt", "Девиантт");
            text = text.Replace("Abominationn", "Мерзостть");
            text = text.Replace("'s shop!", " появился новый предмет!");
        }
        
        text = text.Replace("Battle Cry activated for", "Боевой клич активирован для игрока");
        text = text.Replace("Battle Cry deactivated for", "Боевой клич деактивирован для игрока");
        text = text.Replace("Calming Cry activated for", "Умиротворяющий клич активирован для игрока");
        text = text.Replace("Calming Cry deactivated for", "Умиротворяющий клич деактивирован для игрока");
        text = text.Replace("War Cry activated for", "Боевой клич активирован для игрока");
        text = text.Replace("War Cry deactivated for", "Боевой клич деактивирован для игрока");
        text = text.Replace("Peace Cry activated for", "Умиротворяющий клич активирован для игрока");
        text = text.Replace("Peace Cry deactivated for", "Умиротворяющий клич деактивирован для игрока");

        // StarsAbove
        text = text.Replace("was obliterated!", "был стёрт с лица земли!");
        text = text.Replace("'s body was broken, along with their limits.", " сломал лимиты вместе с телом.");
        text = text.Replace("died beyond their world.", "погиб за пределами своего мира.");
        text = text.Replace("was lost in space.", "потерялся в космосе.");
        text = text.Replace("drifted away from their home planet.", "отдалился от своей родной планеты.");
        text = text.Replace("was brought to kneel beyond their world.", "был вынужден преклонить колени за пределами своего мира.");
        text = text.Replace("died within another realm.", "погиб в иной реальности.");
        text = text.Replace("crumbled under the weight of Living Dead.", "не выдержал тяжести живого мертвеца.");
        text = text.Replace("burnt to a crisp by continuing to move during Pyretic.", ", продолжая двигаться во время горячки, сгорел дотла.");
        text = text.Replace("froze to death by staying still during Deep Freeze", ", оставаясь неподвижным во время глубокой заморозки, замёрз насмерть.");
        text = text.Replace("couldn't handle the vacuum of space.", "не смог выдержать вакуум космоса.");
        
        text = text switch
        {
            // StarsAbove
            "The expanse around you begins to contract..." => "Окружающее пространство начинает сжиматься...",
            "The Stellar Array reaches new heights!" => "Звёздный ряд достигает новых высот!",
            "no target" => "Цель не найдена",
            
            // Boss Checklist
            "Истинный глаз Ктулху вырвался из головы Лунный лорд!" => "Истинный глаз Ктулху вырвался из головы Лунного лорда!",
            "Истинный глаз Ктулху вырывается из Рука Лунного лорда!" => "Истинный глаз Ктулху вырывается из Руки Лунного лорда!",
            
            // Calamity
            "Supreme Cirrus code attempted to crash the game. Did you do something weird?" => "Код Высшей Циррус попытался вызвать сбой игры. Вы сделали что-то странное?",
            "Spawn point removed!" => "Точка воскрешения удалена!",
            "Spawn point set!" => "Точка воскрешения задана!",
            
            // Fargo
            "Journey mode is now enabled!" => "Включён режим Путешествие!",
            "Normal mode is now enabled!" => "Включён режим Классика!",
            "Expert mode is now enabled!" => "Включён режим Эксперт!",
            "Master mode is now enabled!" => "Включён режим Мастер!",
            "The invaders have left!" => "Вторженцы отступают!",
            "The Pumpkin Moon is lowering..." => "Тыквенная луна заходит за горизонт...",
            "The Frost Moon is lowering..." => "Морозная луна заходит за горизонт...",
            "A solar eclipse is not happening!" => "Солнечное затмение прекращается!",
            "The blood moon is descending..." => "Кровавая луна заходит за горизонт...",
            "The wind has ended!" => "Ветер стих!",
            "The Old One's Army is leaving!" => "Армия Древних отступает!",
            "The sandstorm has ended!" => "Песчаная буря стихла!",
            "Celestial creatures are not invading!" => "Неземные создания отступают!",
            "The rain has ended!" => "Дождь прекратился!",
            "The wind begins howling." => "Поднимается сильный ветер.",
            "A sandstorm has begun." => "Началась песчаная буря.",
            "Lantern Night rate increased!" => "Шанс наступления ночи фонарей увеличен!",
            "Lantern Night rate restored to default." => "Шанс наступления ночи фонарей возвращён к исходному значению.",
            "Rain clouds cover the sky." => "Дождевые тучи затягивают небо.",
            
            // Redemption
            "A sleeping stone appears..." => "Появляется дремлющий валун...",
            "Nebuleus is nowhere to be found..." => "Небулеус нигде нет...",

            // Path Of Terraria
            "Something tells me I shouldn't break this yet." => "Что-то подсказывает мне, что это пока не стоит разрушать.",

            // Универсальный перевод часов для всех модов в 24-часовой формат
            _ when DateTime.TryParseExact(text, "'Time: 'h:mm tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time) => $"Время: {time:H:mm}",
            _ => text
        };

        orig.Invoke(self, text, color, widthlimitinpixels);
    }
}