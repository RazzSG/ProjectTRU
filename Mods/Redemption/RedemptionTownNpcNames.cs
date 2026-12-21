using System.Collections.Generic;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Redemption.NPCs.Friendly.TownNPCs;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption;

public class RedemptionTownNpcNames : GlobalNPC
{
    private static ITownNPCProfile _tenvonProfile;
    private static ITownNPCProfile _happinsProfile;

    public override void SetStaticDefaults()
    {
        string texture = ModContent.GetInstance<Fallen>().Texture;
        _tenvonProfile = new Profiles.DefaultNPCProfile(texture + "2", Fallen.HeadIndex2);
        _happinsProfile = new Profiles.DefaultNPCProfile(texture + "3", Fallen.HeadIndex3);
    }
    
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void ModifyNPCNameList(NPC npc, List<string> nameList)
    {
        if (npc.ModNPC is not (Fallen or ForestNymph_Friendly))
            return;

        for (int i = 0; i < nameList.Count; i++)
        {
            nameList[i] = nameList[i] switch
            {
                "Happins" => "Хэппинс",
                "Tenvon" => "Тенвон",
                "Okvot" => "Оквот",
                "Nyssa" => "Нисса",
                "Ammi" => "Амми",
                "Alderis" => "Альдерис",
                "Maple" => "Мэйпл",
                "Lavender" => "Лаванда",
                "Ambrose" => "Амброз",
                "Nelida" => "Нелида",
                "Syllessa" => "Силлесса",
                _ => nameList[i]
            };
        }
    }

    public override ITownNPCProfile ModifyTownNPCProfile(NPC npc)
    {
        if (npc.ModNPC is not Fallen)
            return null;

        return npc.GivenName switch
        {
            "Тенвон" => _tenvonProfile,
            "Хэппинс" => _happinsProfile,
            _ => null
        };
    }

    public override void Unload()
    {
        _tenvonProfile = null;
        _happinsProfile = null;
    }
}