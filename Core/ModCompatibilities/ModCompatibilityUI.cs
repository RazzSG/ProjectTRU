using System;
using CalamityRuTranslate.Common.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace CalamityRuTranslate.Core.ModCompatibilities;

public class ModCompatibilityUI(UserInterface userInterface, string modName, Version expectedVersion) : UIState
{
    public override void OnInitialize()
    {
        UIPanel panel = new()
        {
            Width = { Pixels = 700f },
            Height = { Pixels = 180f },
            HAlign = 0.5f,
            VAlign = 0.5f,
            BackgroundColor = UICommon.MainPanelBackground
        };
        panel.SetPadding(17f);

        string displayName = modName.Replace(' ', '\u00A0'); // Неразрывные пробелы
        string message = $"У вас установлена устаревшая версия [c/FFF783:{displayName}]. Для корректной работы русификатора рекомендуется обновить мод до версии [c/00FF09:{expectedVersion}]";

        UIText warning = new(message)
        {
            Width = { Percent = 1f },
            IsWrapped = true,
            WrappedTextBottomPadding = 0f,
            TextOriginX = 0f
        };

        panel.Append(warning);
        panel.Append(CreateButton("Закрыть и продолжить", 0f, CloseAndContinue));
        panel.Append(CreateButton("Перейти в браузер модов", 1f, OpenModBrowser));
        Append(panel);
    }

    private UIButton<string> CreateButton(string text, float alignment, MouseEvent clickAction)
    {
        UIButton<string> button = new(text)
        {
            Width = { Pixels = 180f },
            Height = { Pixels = 40f },
            HAlign = alignment,
            VAlign = 1f
        };
        button.OnLeftClick += clickAction;
        button.OnMouseOver += (_, _) => SoundEngine.PlaySound(SoundID.MenuTick);
        return button;
    }

    private void CloseAndContinue(UIMouseEvent evt, UIElement listeningElement)
    {
        SoundEngine.PlaySound(SoundID.MenuClose);
        userInterface.SetState(null);
    }

    private void OpenModBrowser(UIMouseEvent evt, UIElement listeningElement)
    {
        CloseAndContinue(evt, listeningElement);

        Main.QueueMainThreadAction(() =>
        {
            Main.menuMode = 10;
            Main.gameMenu = true;
            WorldGen.SaveAndQuit(() => Main.QueueMainThreadAction(ShowModInBrowser));
        });
    }

    private void ShowModInBrowser()
    {
        Main.menuMode = 10007;

        Type menu = typeof(ModLoader).Assembly.GetType("Terraria.ModLoader.UI.Interface");
        UIState browser = menu?.GetMemberValue<UIState>("modBrowser");
        if (browser == null)
            return;

        Main.MenuUI.SetState(browser);
        object filter = browser.GetMemberValue<object>("FilterTextBox");
        filter?.SetMemberValue("Text", "");
        filter?.SetMemberValue("Text", modName);
    }
}