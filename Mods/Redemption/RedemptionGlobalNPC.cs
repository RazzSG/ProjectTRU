using System;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Redemption.Items.Armor.PostML.FlockKeeper;
using Redemption.NPCs.Kingdom;
using Redemption.NPCs.PreHM;
using Terraria;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption;

public class RedemptionGlobalNPC : GlobalNPC
{
    public override bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage && TRuConfig.Instance.RedemptionLocalization && ModInstances.Redemption != null;
    }

    public override void ModifyTypeName(NPC npc, ref string typeName)
    {
        if (npc.ModNPC == null || npc.ModNPC.Mod != ModInstances.Redemption)
            return;

        if (npc.type == ModContent.NPCType<Blobble>() && typeName == "Serbble")
            typeName = "Сербень";

        if (npc.ModNPC is BloodskullGhost && npc.ai[0] >= 0 && npc.ai[0] < Main.maxPlayers)
            typeName = $"{npc.ModNPC.DisplayName.Value} игрока {Main.player[(int)npc.ai[0]].name}";

        if ((npc.ModNPC is SpiritSheep || npc.ModNPC.Name.EndsWith("_SS", StringComparison.Ordinal)) && npc.ai[3] >= 0 && npc.ai[3] < Main.maxPlayers)
        {
            string owner = Main.player[(int)npc.ai[3]].name;
            string prefix = owner + "'s ";
            if (typeName.StartsWith(prefix, StringComparison.Ordinal))
                typeName = $"{typeName[prefix.Length..]} игрока {owner}";
        }
    }
}
