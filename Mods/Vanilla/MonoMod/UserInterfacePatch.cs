using System.Linq;
using CalamityRuTranslate.Common;
using CalamityRuTranslate.Common.Utilities;
using CalamityRuTranslate.Core.Config;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace CalamityRuTranslate.Mods.Vanilla.MonoMod;

public class UserInterfacePatch : ILoadable
{
    private static bool InfernumEnabled => ModInstances.Infernum != null && TRuConfig.Instance.InfernumModeLocalization;
    private static bool PathOfTerrariaEnabled => ModInstances.PathOfTerraria != null && TRuConfig.Instance.PathOfTerrariaLocalization;
    private static bool ThoriumEnabled => ModInstances.Thorium != null && TRuConfig.Instance.ThoriumModLocalization;

    public bool IsLoadingEnabled(Mod mod)
    {
        return TranslationHelper.IsRussianLanguage;
    }

    public void Load(Mod mod)
    {
        On_UserInterface.SetState += SetState;
    }

    public void Unload()
    {
        On_UserInterface.SetState -= SetState;
    }

    private static void SetState(On_UserInterface.orig_SetState orig, UserInterface self, UIState state)
    {
        orig(self, state);

        switch (state?.GetType().FullName)
        {
            case "Terraria.GameContent.UI.States.UIWorldCreation":
                if (state.GetMemberValue<UIText>("_descriptionText") is UIText description)
                {
                    description.PaddingTop = 0f;
                    description.IsWrapped = true;
                }

                UIElement root = state.Children.FirstOrDefault();
                if (root is {Width: {Pixels: 500f, Percent: 0f}})
                    root.Width = StyleDimension.FromPixels(620f);

                state.Recalculate();
                break;

            case "InfernumMode.Content.UI.AchievementUIManager":
            case "InfernumMode.Content.UI.WishesUIManager":
                if (!InfernumEnabled)
                    return;

                UIElement container = state.Children.FirstOrDefault();
                if (container?.MaxWidth.Pixels == 900f)
                {
                    container.MaxWidth.Set(1000f, 0f);
                    state.Recalculate();
                }
                break;

            case "PathOfTerraria.Common.Waypoints.UI.UIWaypointMenu" when PathOfTerrariaEnabled:
                state.ExecuteRecursively(element =>
                {
                    if (element is UIText { Text: "Waypoints" } header)
                        header.SetText("Путевые точки");
                    else if (element is UIText { Text: "Travel" } button)
                        button.SetText("Путешествовать");
                });
                state.Recalculate();
                break;

            case "ThoriumMod.UI.TrackerUI" when ThoriumEnabled:
                UIElement panel = state.GetMemberValue<UIElement>("_basePanel");
                UIElement close = panel?.Children.FirstOrDefault(element => element.GetType().FullName == "ThoriumMod.UI.UIHoverImageButton");

                UIElement breadcrumbs = state.GetMemberValue<UIElement>("_breadcrumbs");
                UIElement previous = breadcrumbs?.GetMemberValue<UIElement>("_paginatorLeft");
                UIElement next = breadcrumbs?.GetMemberValue<UIElement>("_paginatorRight");

                if (close?.GetMemberValue<string>("HoverText") == "Close")
                    close.SetMemberValue("HoverText", "Закрыть");
                if (previous?.GetMemberValue<string>("HoverText") == "Previous")
                    previous.SetMemberValue("HoverText", "Предыдущий");
                if (next?.GetMemberValue<string>("HoverText") == "Next")
                    next.SetMemberValue("HoverText", "Следующий");
                break;
        }
    }
}
