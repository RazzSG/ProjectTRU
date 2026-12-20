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
    private static Dictionary<int, List<string>> _townNpcNames = new();
    private static ITownNPCProfile _tenvonProfile;
    private static ITownNPCProfile _happinsProfile;

    public override void SetStaticDefaults()
    {
        _townNpcNames = new()
        {
            { ModContent.NPCType<Fallen>(), ["Хэппинс", "Тенвон", "Оковт"] },
            { ModContent.NPCType<ForestNymph_Friendly>(), ["Нисса", "Амми", "Альдерис", "Мэйпл", "Лаванда", "Амброз", "Нелида", "Силлесса"] },
        };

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
        if (_townNpcNames.TryGetValue(npc.type, out List<string> names))
        {
            nameList.Clear();
            nameList.AddRange(names);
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
        _townNpcNames?.Clear();
        _townNpcNames = null;
        _tenvonProfile = null;
        _happinsProfile = null;
    }
}