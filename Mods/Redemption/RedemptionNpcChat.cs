using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Redemption.NPCs.Friendly;
using Redemption.NPCs.Space;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption;

public class RedemptionNpcChat : GlobalNPC
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void GetChat(NPC npc, ref string chat)
    {
        if (npc.ModNPC is TreebarkDryad)
            chat = chat.Replace("Hmmmm...", "Хм-м-м...");

        if (npc.ModNPC is AndroidSitting)
        {
            chat = chat switch
            {
                "(They appear very focused)" => "(Они очень сосредоточены.)",
                "(It appears to be stressed)" => "(Похоже, он нервничает.)",
                "(It appears to be confident)" => "(Похоже, он уверен в себе.)",
                "(It appears to be winning)" => "(Похоже, он выигрывает.)",
                "(It appears to be losing)" => "(Похоже, он проигрывает.)",
                "(They appear to be annoyed)" => "(Похоже, они раздражены.)",
                "Checkmate. Proceeding to next round." => "Мат. Приступаем к следующей партии.",
                "King Slayer imposter detected. Alerting King Slayer... Message failed to send." => "Обнаружен самозванец, выдающий себя за Короля-охотника. Оповещаю Короля-охотника... Не удалось отправить сообщение.",
                "I request our 4D chess table back, robot." => "Робот, прошу вернуть нам 4D-шахматный стол.",
                "I request our 4D chess table back, chicken." => "Курица, прошу вернуть нам 4D-шахматный стол.",
                "I request our 4D chess table back, human." => "Человек, прошу вернуть нам 4D-шахматный стол.",
                _ => chat
                    .Replace("Paladin to ", "Паладин на ")
                    .Replace("Soldier to ", "Солдат на ")
                    .Replace("Slayer to ", "Охотник на ")
                    .Replace("Ship to ", "Корабль на ")
                    .Replace(" to ", " на ")
            };
        }
    }
}
