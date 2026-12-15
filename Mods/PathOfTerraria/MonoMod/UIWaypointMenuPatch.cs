using System;
using System.Reflection;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using CalamityRuTranslate.Core.MonoMod;
using PathOfTerraria.Common.Waypoints.UI;
using Terraria.GameContent.UI.Elements;

namespace CalamityRuTranslate.Mods.PathOfTerraria.MonoMod;

public class UIWaypointMenuPatch : OnPatcher
{
    public override bool AutoLoad => ModInstances.PathOfTerraria != null && TRuConfig.Instance.PathOfTerrariaLocalization && TranslationHelper.IsRussianLanguage;

    public override MethodInfo ModifiedMethod => typeof(UIWaypointMenu).FindMethod(nameof(UIWaypointMenu.OnInitialize), Type.EmptyTypes);

    public override Delegate Delegate => Translation;
    
    private static void Translation(Action<UIWaypointMenu> orig, UIWaypointMenu self)
    {
        orig(self);

        self.ExecuteRecursively(static element =>
        {
            if (element is UIText { Text: "Waypoints" } header)
                header.SetText("Путевые точки");
            else if (element is UIText { Text: "Travel" } button)
                button.SetText("Путешествовать");
        });
    }
}