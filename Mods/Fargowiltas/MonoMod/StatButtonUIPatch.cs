using System;
using System.Linq;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using Fargowiltas.Content.UI.StatSheet;

namespace CalamityRuTranslate.Mods.Fargowiltas.MonoMod;

public class AddStatOnPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.Fargowiltas != null && TRuConfig.Instance.FargowiltasLocalization && TranslationHelper.IsRussianLanguage;
    
    public override MethodInfo ModifiedMethod => typeof(StatSheetUI).FindMethod(nameof(StatSheetUI.AddStat), [typeof(string), typeof(string), typeof(string)]);

    public override Delegate Delegate => (Action<StatSheetUI, string, string, string> orig, StatSheetUI self, string text, string key, string modName = "Fargowiltas") =>
    {
        text = text
            .Replace("Rogue Damage:", "Разбойный урон:")
            .Replace("Rogue Critical:", "Разбойный шанс крит. удара:")
            .Replace("False", "Нет")
            .Replace("True", "Да");

        orig.Invoke(self, text, key, modName);

        if (self.InnerPanel.Children.LastOrDefault() is StatLine line)
        {
            line.SetText(line.Text, 0.855f, false);
            line.Recalculate();
        }
    };
}