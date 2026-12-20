using System;
using System.Linq;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Fargowiltas.Content.UI.PotionBag;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.Fargowiltas.MonoMod;

public class PotionBagUIPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.Fargowiltas != null && TRuConfig.Instance.FargowiltasLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(PotionBagUI).FindMethod("RebuildPanel");

    public override Delegate Delegate => (Action<PotionBagUI> orig, PotionBagUI self) =>
    {
        orig(self);

        UIElement addButton = self.GetMemberValue<UIElement>("AddButton");
        UIElement enableButton = self.GetMemberValue<UIElement>("EnableButton");
        UIElement disableButton = self.GetMemberValue<UIElement>("DisableButton");

        addButton.Left = enableButton.Left;
        addButton.Width.Set(92f, 0f);
        if (addButton.Children.FirstOrDefault() is UIText text)
            text.SetText(text.Text, 0.85f, false);

        float margin = enableButton.Left.Pixels;
        enableButton.Width.Set(-2f * margin, 0.5f);
        disableButton.Width = enableButton.Width;
        disableButton.Left.Set(margin, 0.5f);

        addButton.Recalculate();
        enableButton.Recalculate();
        disableButton.Recalculate();
    };
}