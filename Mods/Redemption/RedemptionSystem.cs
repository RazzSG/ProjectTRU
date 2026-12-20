using System.Collections.Generic;
using System.Linq;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Microsoft.Xna.Framework.Graphics;
using Redemption;
using Redemption.Globals.UI;
using Redemption.UI;
using Redemption.UI.CookingMinigame;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;

namespace CalamityRuTranslate.Mods.Redemption;

public class RedemptionSystem : ModSystem
{
    public static Dictionary<SoundStyle, SoundStyle> SoundMap = new();
    
    public override bool IsLoadingEnabled(Mod mod)
    {
        return ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;
    }

    public override void PostAddRecipes()
    {
        SoundMap = new()
        {
            { CustomSounds.Pixie1, RedemptionSoundRegistry.Pixie1 },
            { CustomSounds.Pixie2, RedemptionSoundRegistry.Pixie2 },
            { CustomSounds.Pixie3, RedemptionSoundRegistry.Pixie3 },
        };

        if (Main.dedServ)
            return;

        HashSet<AutoUIState> states = typeof(UISystem).GetMemberValue<HashSet<AutoUIState>>("UIStates");
        UIImage panel = states.OfType<ElementPanelUI>().Single().BgSprite;
        panel.SetImage(ModContent.Request<Texture2D>("CalamityRuTranslate/Assets/Sprites/Redemption/ElementPanelUI", AssetRequestMode.ImmediateLoad));
        panel.Children.OfType<UIImageButton>().Single().Left.Set(152f, 0.5f);

        UIImage nukePanel = states.OfType<NukeDetonationUI>().Single().GetMemberValue<UIImage>("BgSprite");
        nukePanel.SetImage(ModContent.Request<Texture2D>("CalamityRuTranslate/Assets/Sprites/Redemption/NukeDetonationUI_BG", AssetRequestMode.ImmediateLoad));

        UIImage foodOrder = states.OfType<CookingMinigameUI>().Single().GetMemberValue<UIImage>("FoodOrder");
        foodOrder.SetImage(ModContent.Request<Texture2D>("CalamityRuTranslate/Assets/Sprites/Redemption/CookingPaper", AssetRequestMode.ImmediateLoad));

        UIImage blackjackInfo = RedeSystem.Instance.BlackjackUIElement.GetMemberValue<UIImage>("Info");
        blackjackInfo.SetImage(ModContent.Request<Texture2D>("CalamityRuTranslate/Assets/Sprites/Redemption/BlackjackUI_Info", AssetRequestMode.ImmediateLoad));
    }

    public override void Unload()
    {
        SoundMap.Clear();
    }
}
