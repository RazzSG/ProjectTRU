using System;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Microsoft.Xna.Framework;
using Redemption.UI;
using Terraria;
using Terraria.Localization;

namespace CalamityRuTranslate.Mods.Redemption.MonoMod;

public class DisplayYesNoButtonsPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.Redemption != null && TRuConfig.Instance.RedemptionLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(YesNoUI).FindMethod(nameof(YesNoUI.DisplayYesNoButtons));

    public override Delegate Delegate => Translation;
    
    private void Translation(Action<Player, string, string, Vector2?, Vector2?, float, float> orig, Player player, string yesText, string noText, Vector2? textOffset, Vector2? textOffset2, float textScale, float textScale2)
    {
        textScale = textScale is 0.6f or 0.75f ? 0.4f : textScale;
        textScale2 = textScale2 is 0.6f or 0.75f ? 0.4f : textScale2;

        if (textOffset is Vector2 yes && yes.Y is 15f or 28f)
        {
            bool callDraw = yes.Y == 28f && yesText == Language.GetTextValue("Mods.Redemption.GenericTerms.Choice.CallDraw");
            textOffset = yes with { Y = callDraw ? 23f : 45f };
        }

        if (textOffset2 is Vector2 no && no.Y is 15f or 28f)
            textOffset2 = no with { Y = 45f };

        orig.Invoke(player, yesText, noText, textOffset, textOffset2, textScale, textScale2);
    }
}